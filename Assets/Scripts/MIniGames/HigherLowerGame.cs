using UnityEngine;
using HouseOfGains.MiniGames.Cards;

namespace HouseOfGains.MiniGames
{
    public class HigherLowerGame : BaseMiniGame
    {
        public enum GameState { WaitingForBet, Playing, Transitioning, RoundOver }
        public enum RoundResult { None, PlayerWin, PlayerLose }

        public GameState State { get; private set; }
        public RoundResult LastResult { get; private set; }

        private Deck deck;
        private Card currentCard;
        private Card nextCard;
        private int winStreak;
        private int refundAmount;

        public event System.Action OnStateChanged;
        public event System.Action<Card> OnCurrentCardRevealed;
        public event System.Action<Card> OnNextCardRevealed;
        public event System.Action<bool> OnRoundResolved;
        public event System.Action<int> OnPayoutCalculated;

        protected override void OnInitialise()
        {
            deck = new Deck(dealerModifier);
            currentCard = null;
            nextCard = null;
            winStreak = 0;
            refundAmount = 0;

            IsCashingOut = false;
            State = GameState.WaitingForBet;
            LastResult = RoundResult.None;
            OnStateChanged?.Invoke();
        }

        protected override void OnBetPlaced(int amount)
        {
            currentCard = deck.Draw();
            OnCurrentCardRevealed?.Invoke(currentCard);

            State = GameState.Playing;
            OnStateChanged?.Invoke();
        }

        protected override void OnExecuteRound() { }
        protected override void OnResolveOutcome() { }
        protected override void OnEnd() { }

        public void Higher()
        {
            if (State != GameState.Playing) return;
            nextCard = deck.Draw();
            OnNextCardRevealed?.Invoke(nextCard);
            State = GameState.Transitioning;
            OnStateChanged?.Invoke();
            ResolveGuess(isHigherGuess: true);
        }

        public void Lower()
        {
            if (State != GameState.Playing) return;
            nextCard = deck.Draw();
            OnNextCardRevealed?.Invoke(nextCard);
            State = GameState.Transitioning;
            OnStateChanged?.Invoke();
            ResolveGuess(isHigherGuess: false);
        }

        private void ResolveGuess(bool isHigherGuess)
        {
            int current = currentCard.rank;
            int next = nextCard.rank;
            bool playerCorrect = (next == current) || (isHigherGuess ? next > current : next < current);
            ResolveRound(playerCorrect);
        }

        private void ResolveRound(bool playerCorrect)
        {
            State = GameState.Transitioning;
            OnStateChanged?.Invoke();

            if (playerCorrect)
            {
                winStreak++;
                LastResult = RoundResult.PlayerWin;

                int payout = GetPayout();

                
                OnPayoutCalculated?.Invoke(payout);
                OnRoundResolved?.Invoke(true);
            }
            else
            {
                Debug.Log("HigherLower - player Incorrect");
                winStreak = 0;
                LastResult = RoundResult.PlayerLose;

                int refund = 0;

                if (dealerModifier != null)
                {
                    
                    int netLoss = dealerModifier.ModifyLoss(currentBet, isWin: playerCorrect);
                    refund = currentBet - netLoss;

                    if (dealerModifier.RollTokenRefund()) economyManager.AddToken();
                }

                
                OnPayoutCalculated?.Invoke(refund);
                OnRoundResolved?.Invoke(false);

                NotifyPayout(refund, refund > 0);

                State = GameState.RoundOver;
                OnStateChanged?.Invoke();
            }
        }

        public bool IsCashingOut { get; private set; }

        public void Cashout()
        {
            IsCashingOut = true;
            LastResult = RoundResult.PlayerWin;

            int finalPayout = GetPayout();

            if (dealerModifier != null && dealerModifier.RollTokenRefund())
            {
                Debug.Log("[Dealer] Risky Robin refunded a Token!");
                economyManager.AddToken();
            }

            NotifyPayout(finalPayout, true);

            State = GameState.RoundOver;
            OnStateChanged?.Invoke();

            OnPayoutCalculated?.Invoke(finalPayout);
            OnRoundResolved?.Invoke(true);
        }

        public void AdvanceCard()
        {
            if (LastResult != RoundResult.PlayerWin) return;
            currentCard = nextCard;
            nextCard = null;
            OnCurrentCardRevealed?.Invoke(currentCard);
            State = GameState.Playing;
            OnStateChanged?.Invoke();
        }

        public int GetWinStreak() => winStreak;
        public Card GetCurrentCard() => currentCard;
        public Card GetNextCard() => nextCard;

        public int GetPayout()
        {
            if (LastResult == RoundResult.PlayerLose) {
            return dealerModifier.ModifyPayout(refundAmount, currentBet, isWin: true);;}

            int multiplier = 1 + winStreak;
            int payout = currentBet * multiplier;

            if (dealerModifier != null)
                payout = dealerModifier.ModifyPayout(payout, currentBet, isWin: true);

            return payout;
        }
    }
}