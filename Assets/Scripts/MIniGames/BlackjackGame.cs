using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using HouseOfGains.MiniGames.Cards;
using System.Runtime.InteropServices;
//using System.Diagnostics;
//using System.ComponentModel.DataAnnotations;
//using System.Diagnostics;

namespace HouseOfGains.MiniGames
{

    public class BlackjackGame : BaseMiniGame
    {

        public enum BlackjackState
        {
            WaitingForBet,
            PlayerTurn,
            DealerTurn,
            RoundOver
        }

        public BlackjackState State { get; private set; }


        private Deck          deck;
        public  List<Card>    PlayerHand  { get; private set; } = new();
        public  List<Card>    DealerHand  { get; private set; } = new();


        public  List<Card>    SplitHand       { get; private set; } = new();
        public  bool          IsSplitActive   { get; private set; }
        public  bool          PlayingSplitHand { get; private set; }
        private int           splitBet;


        public enum RoundResult { None, PlayerWin, DealerWin, Push, PlayerBust,
                                  DealerBust, Blackjack, Surrender }
        public RoundResult    LastResult       { get; private set; }
        public RoundResult    SplitLastResult  { get; private set; }


        public event System.Action                        OnStateChanged;
        public event System.Action<List<Card>, bool>      OnPlayerHandUpdated; 
        public event System.Action<List<Card>>            OnDealerHandUpdated;
        public event System.Action<RoundResult, int>      OnRoundComplete;      
        public event System.Action<bool>                  OnCanSplit;

        protected override void OnInitialise()
        {
            deck           = new Deck();
            PlayerHand     = new List<Card>();
            DealerHand     = new List<Card>();
            SplitHand      = new List<Card>();
            IsSplitActive  = false;
            PlayingSplitHand = false;
            LastResult     = RoundResult.None;
            State          = BlackjackState.WaitingForBet;
            OnStateChanged?.Invoke();
        }

        protected override void OnBetPlaced(int amount)
        {
            DealInitialCards();
        }

        protected override void OnExecuteRound()
        {
            
        }

        protected override void OnResolveOutcome()
        {
            LastResult = DetermineResult();
            int payout = CalculatePayout(LastResult, currentBet);

             bool playerWon = LastResult == RoundResult.PlayerWin
              || LastResult == RoundResult.Blackjack
              || LastResult == RoundResult.DealerBust;

            if (payout > currentBet && dealerModifier != null)
            {
                payout = dealerModifier.ModifyPayout(payout, currentBet, isWin: playerWon);
            }

            
            if (payout == 0 && LastResult != RoundResult.Surrender && LastResult != RoundResult.Push)
            {
                if (dealerModifier != null)
                {
                    
                    int netLoss = dealerModifier.ModifyLoss(currentBet);
                    payout = currentBet - netLoss;

                    
                    if (dealerModifier.RollTokenRefund())
                    {
                        economyManager.AddToken();
                    }
                }
            }

            
            if (payout > 0 && LastResult == RoundResult.PlayerWin)
            {
                if (dealerModifier != null && dealerModifier.RollTokenRefund())
                {
                    economyManager.AddToken();
                }
            }

           

            if (payout > currentBet && dealerModifier != null)
                payout = dealerModifier.ModifyPayout(payout, currentBet, isWin: playerWon);
            NotifyPayout(payout, LastResult == RoundResult.PlayerWin
                              || LastResult == RoundResult.Blackjack
                              || LastResult == RoundResult.DealerBust
                              || payout > 0);

            State = BlackjackState.RoundOver;
            OnStateChanged?.Invoke();
            OnRoundComplete?.Invoke(LastResult, payout);
        }

        

        protected override void OnEnd()
        {
            
        }

       
        private void DealInitialCards()
        {
            PlayerHand.Clear();
            DealerHand.Clear();

            PlayerHand.Add(deck.Draw());
            DealerHand.Add(deck.Draw());
            PlayerHand.Add(deck.Draw());
            
            Card hole = deck.Draw();
            hole.faceDown = true;
            DealerHand.Add(hole);

            State = BlackjackState.PlayerTurn;
            OnStateChanged?.Invoke();
            OnPlayerHandUpdated?.Invoke(PlayerHand, false);
            OnDealerHandUpdated?.Invoke(DealerHand);

            
            bool canSplit = PlayerHand.Count == 2 &&
                            PlayerHand[0].BlackjackValue() == PlayerHand[1].BlackjackValue();
            OnCanSplit?.Invoke(canSplit);

            
            if (HandValue(PlayerHand) == 21)
            {
                RevealHoleCard();
                OnResolveOutcome();
            }
        }

        

      
        public void Hit()
        {
            if (State != BlackjackState.PlayerTurn) return;
            List<Card> activeHand = PlayingSplitHand ? SplitHand : PlayerHand;

            activeHand.Add(deck.Draw());
            OnPlayerHandUpdated?.Invoke(activeHand, PlayingSplitHand);

            int val = HandValue(activeHand);
            if (val > 21) HandleBust();
            else if (val == 21) Stand(); 
        }

       
        public void Stand()
        {
            if (State != BlackjackState.PlayerTurn) return;

            if (IsSplitActive && !PlayingSplitHand)
            {
                PlayingSplitHand = true;
                OnPlayerHandUpdated?.Invoke(SplitHand, true);
                return;
            }

            PlayDealerHand();
        }

       
        public void DoubleDown()
        {
            if (State != BlackjackState.PlayerTurn) return;
            if (PlayerHand.Count != 2) return;
            if (!economyManager.ValidateBet(currentBet)) return;

            economyManager.DeductBet(currentBet);
            currentBet *= 2;

            List<Card> activeHand = PlayingSplitHand ? SplitHand : PlayerHand;
            activeHand.Add(deck.Draw());
            OnPlayerHandUpdated?.Invoke(activeHand, PlayingSplitHand);

            if (HandValue(activeHand) > 21) HandleBust();
            else Stand();
        }

      
        public void Split()
        {
            if (State != BlackjackState.PlayerTurn) return;
            if (PlayerHand.Count != 2) return;
            if (PlayerHand[0].BlackjackValue() != PlayerHand[1].BlackjackValue()) return;
            if (!economyManager.ValidateBet(currentBet)) return;

            
            splitBet = currentBet;
            economyManager.DeductBet(splitBet);

            
            SplitHand.Clear();
            SplitHand.Add(PlayerHand[1]);
            PlayerHand.RemoveAt(1);

            PlayerHand.Add(deck.Draw());
            SplitHand.Add(deck.Draw());

            IsSplitActive = true;
            OnPlayerHandUpdated?.Invoke(PlayerHand, false);
            OnPlayerHandUpdated?.Invoke(SplitHand, true);
            OnCanSplit?.Invoke(false); 
        }

        
        public void Surrender()
        {
            if (State != BlackjackState.PlayerTurn) return;
            if (PlayerHand.Count != 2) return; 

            int refund = currentBet / 2;
            LastResult = RoundResult.Surrender;

            NotifyPayout(refund, false);
            State = BlackjackState.RoundOver;
            OnStateChanged?.Invoke();
            OnRoundComplete?.Invoke(RoundResult.Surrender, refund);
            EndGame();
        }

       
        private void PlayDealerHand()
        {
            State = BlackjackState.DealerTurn;
            OnStateChanged?.Invoke();

            RevealHoleCard();


            while (HandValue(DealerHand) < 17)
            {
                DealerHand.Add(deck.Draw());
                OnDealerHandUpdated?.Invoke(DealerHand);
            }

            OnResolveOutcome();
        }

        private void RevealHoleCard()
        {
            if (DealerHand.Count > 1)
                DealerHand[1].faceDown = false;
            OnDealerHandUpdated?.Invoke(DealerHand);
        }

        private void HandleBust()
        {
            RevealHoleCard();

            if (IsSplitActive && !PlayingSplitHand)
            {
       
                PlayingSplitHand = true;
                OnPlayerHandUpdated?.Invoke(SplitHand, true);
                return;
            }

            OnResolveOutcome();
        }

       

  
        public static int HandValue(List<Card> hand)
        {
            int total  = 0;
            int aces   = 0;

            foreach (Card c in hand)
            {
                if (c.faceDown) continue;
                int v = c.BlackjackValue();
                if (v == 11) aces++;
                total += v;
            }

            while (total > 21 && aces > 0)
            {
                total -= 10; 
                aces--;
            }

            return total;
        }
        private RoundResult DetermineResult()
        {
            int playerVal = HandValue(PlayerHand);
            int dealerVal = HandValue(DealerHand);


            if (playerVal > 21)                                    return RoundResult.PlayerBust;
            if (dealerVal > 21)                                    return RoundResult.DealerBust;
            if (playerVal > dealerVal)                             return RoundResult.PlayerWin;
            if (playerVal < dealerVal)                             return RoundResult.DealerWin;

            if (playerVal == dealerVal)
            {
                if (PlayerHand.Count == DealerHand.Count){
                    int maxPCardRank = -1;
                    int maxDCardRank = -1;
                    foreach (Card c in PlayerHand)
                    {
                        if (c.rank > maxPCardRank)   maxPCardRank = c.rank;
                    }
                    foreach (Card c in DealerHand)
                    {
                        if (c.rank > maxDCardRank)   maxDCardRank = c.rank;
                    }
                    Debug.Log("Hands eqaul - Finding Highest Rank Card - Player: "+ maxPCardRank + " Dealer: " + maxDCardRank);
                    if (maxPCardRank > maxDCardRank)    return RoundResult.PlayerWin;
                    else
                    {
                        if (maxPCardRank == maxDCardRank)   return RoundResult.Push;
                        return RoundResult.DealerWin;
                    }
                }
                if (PlayerHand.Count > DealerHand.Count)           return RoundResult.DealerWin;
                else                                               return RoundResult.PlayerWin;       
                
            }

            if (playerVal == 21 && PlayerHand.Count == 2)    return RoundResult.Blackjack;
            return RoundResult.Push;
        }


        private int CalculatePayout(RoundResult result, int bet)
        {
            return result switch
            {
                RoundResult.Blackjack   => bet + Mathf.RoundToInt(bet * 1.5f),
                RoundResult.PlayerWin   => bet * 2,
                RoundResult.DealerBust  => bet * 2,
                RoundResult.Push        => bet,
                RoundResult.Surrender   => bet / 2,
                _                       => 0
            };
        }
    }
}
