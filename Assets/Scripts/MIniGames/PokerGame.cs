using System.Collections.Generic;
using UnityEngine;
using HouseOfGains.MiniGames.Cards;

namespace HouseOfGains.MiniGames
{
    public class PokerGame : BaseMiniGame
    {
        public enum PokerState
        {
            WaitingToStart,
            PreFlop,
            Flop,
            Turn,
            River,
            Showdown,
            RoundOver
        }

        public enum RoundResult { None, PlayerWin, AIWin, Split }

        public PokerState  State              { get; private set; }
        public RoundResult LastResult         { get; private set; }
        public List<Card>  PlayerHand         { get; private set; } = new();
        public List<Card>  AIHand             { get; private set; } = new();
        public List<Card>  CommunityCards     { get; private set; } = new();
        public int         Pot                { get; private set; }
        public int         ToCall             { get; private set; }
        public bool        PlayerMustAct      { get; private set; }
        public int         RoundNumber        { get; private set; }
        public int         AnteAmount         => anteAmount;
        public int         PlayerRoundContrib { get; private set; }
        public int         MinBet             => economyManager.MinimumBuyIn;

        public event System.Action                   OnStateChanged;
        public event System.Action<List<Card>>       OnPlayerHandUpdated;
        public event System.Action<List<Card>, bool> OnAIHandUpdated;
        public event System.Action<List<Card>>       OnCommunityUpdated;
        public event System.Action<RoundResult, int> OnRoundComplete;
        public event System.Action<string>           OnAIMessage;

        [SerializeField] private int anteAmount   = 200;
        [SerializeField] private int aiStartStack = 2000; //not used


        private Deck deck;
        private int  playerStreetContrib;
        private int  aiStreetContrib;
        public int  aiStack;
        private bool aiActedThisStreet;
        private bool roundEnded;


        private static readonly string[] checkLines = { "I'll check.", "We'll see.", "Check." };
        private static readonly string[] betLines   = { "Let's make this interesting.", "I'll bet.", "Raising the stakes." };
        private static readonly string[] callLines  = { "I'll call.", "Fine.", "You're on." };
        private static readonly string[] foldLines  = { "I'll live to fight another day.", "Fold.", "This one's yours." };
        private static readonly string[] winLines   = { "The boss always wins.", "Better luck next time.", "Not even close." };
        private static readonly string[] loseLines  = { "Beginner's luck.", "Don't get used to it.", "One round means nothing." };
        private static readonly string[] splitLines = { "We'll call it even... for now.", "A draw. Interesting." };

        protected override void OnInitialise()
        {
            deck               = new Deck();
            PlayerHand         = new List<Card>();
            AIHand             = new List<Card>();
            CommunityCards     = new List<Card>();
            Pot                = 0;
            ToCall             = 0;
            LastResult         = RoundResult.None;
            State              = PokerState.WaitingToStart;
            RoundNumber        = 0;
            PlayerRoundContrib = 0;
            aiStack            = economyManager.Chips;
            OnStateChanged?.Invoke();
        }

        protected override void OnBetPlaced(int amount) { }
        protected override void OnExecuteRound()        { }
        protected override void OnEnd()                 { }

        public override void EndGame()
        {
            gameActive = false;
            FireGameEnded();
            OnEnd();
        }

        protected override void OnResolveOutcome()
        {
            if (roundEnded) return;
            roundEnded = true;

            RevealAIHand();
            LastResult = DetermineWinner();
            int payout = CalculatePayout(LastResult);

            if (LastResult == RoundResult.PlayerWin || LastResult == RoundResult.Split)
                economyManager.AddChips(payout);

            if (LastResult == RoundResult.AIWin || LastResult == RoundResult.Split)
                aiStack += payout;

            economyManager.CheckWinLossCondition();

            State = PokerState.RoundOver;
            OnStateChanged?.Invoke();
            OnRoundComplete?.Invoke(LastResult, payout);

            string resultLine = LastResult switch
            {
                RoundResult.PlayerWin => loseLines[Random.Range(0, loseLines.Length)],
                RoundResult.AIWin     => winLines[Random.Range(0, winLines.Length)],
                _                     => splitLines[Random.Range(0, splitLines.Length)]
            };
            OnAIMessage?.Invoke(resultLine);
        }

        public void StartRound()
        {
            if (economyManager.Chips < anteAmount)
            {
                OnAIMessage?.Invoke("Out of chips. Game over.");
                EndGame();
                return;
            }

            if (aiStack < anteAmount)
            {
                OnAIMessage?.Invoke("I'm tapped out. Good game.");
                if (GameController.Instance != null)
                {
                    GameController.Instance.TriggerGameWin("Boss defeated!");
                }
                EndGame();
                return;
            }

            RoundNumber++;
            roundEnded         = false;
            deck               = new Deck();
            PlayerRoundContrib = 0;

            PlayerHand.Clear();
            AIHand.Clear();
            CommunityCards.Clear();

            Pot                 = 0;
            ToCall              = 0;
            playerStreetContrib = 0;
            aiStreetContrib     = 0;
            aiActedThisStreet   = false;

            CollectFromPlayer(anteAmount);
            CollectFromAI(anteAmount);

            PlayerHand.Add(deck.Draw());
            PlayerHand.Add(deck.Draw());
            AIHand.Add(deck.Draw());
            AIHand.Add(deck.Draw());

            foreach (var c in AIHand) c.faceDown = true;

            State = PokerState.PreFlop;
            OnStateChanged?.Invoke();
            OnPlayerHandUpdated?.Invoke(PlayerHand);
            OnAIHandUpdated?.Invoke(AIHand, false);
            OnCommunityUpdated?.Invoke(CommunityCards);

            BeginStreet();
        }

        public void PlayerCheck()
        {
            if (!PlayerMustAct || ToCall != 0) return;
            PlayerMustAct = false;
            OnStateChanged?.Invoke();
            RunAI();
        }

        public bool PlayerBet(int amount)
        {
            if (!PlayerMustAct || ToCall != 0) return false;

            amount = Mathf.Clamp(amount, MinBet, economyManager.Chips);
            if (amount <= 0) return false;

            CollectFromPlayer(amount);
            ToCall = playerStreetContrib;
            PlayerMustAct = false;
            OnStateChanged?.Invoke();
            RunAI();
            return true;
        }

        public bool PlayerRaise(int raiseAmount)
        {
            if (!PlayerMustAct || ToCall == 0) return false;

            raiseAmount = Mathf.Max(raiseAmount, MinBet);
            int callGap     = Mathf.Max(0, ToCall - playerStreetContrib);
            int totalNeeded = Mathf.Min(callGap + raiseAmount, economyManager.Chips);
            if (totalNeeded <= 0) return false;

            CollectFromPlayer(totalNeeded);
            ToCall = playerStreetContrib;
            PlayerMustAct = false;
            OnStateChanged?.Invoke();
            RunAI();
            return true;
        }

        public void PlayerCall()
        {
            if (!PlayerMustAct || ToCall == 0) return;

            int needed = Mathf.Clamp(ToCall - playerStreetContrib, 0, economyManager.Chips);
            if (needed > 0) CollectFromPlayer(needed);

            if (economyManager.Chips <= 0)
                ToCall = 0;
            else
                ToCall = playerStreetContrib;
            
            PlayerMustAct = false;
            OnStateChanged?.Invoke();
            RunAI();
        }

        public void PlayerFold()
        {
            if (!PlayerMustAct || roundEnded) return;
            roundEnded = true;

            LastResult = RoundResult.AIWin;
            OnAIMessage?.Invoke(winLines[Random.Range(0, winLines.Length)]);
            economyManager.CheckWinLossCondition();
            aiStack+=Pot;

            State = PokerState.RoundOver;
            OnStateChanged?.Invoke();
            OnRoundComplete?.Invoke(RoundResult.AIWin, 0);
        }

        private void BeginStreet()
        {
            playerStreetContrib = 0;
            aiStreetContrib     = 0;
            aiActedThisStreet   = false;
            ToCall              = 0;
            PlayerMustAct       = true;
            OnStateChanged?.Invoke();
        }

        private void AdvanceStreet()
        {
            switch (State)
            {
                case PokerState.PreFlop: DealFlop();  break;
                case PokerState.Flop:    DealTurn();  break;
                case PokerState.Turn:    DealRiver(); break;
                case PokerState.River:
                    State = PokerState.Showdown;
                    OnStateChanged?.Invoke();
                    OnResolveOutcome();
                    break;
            }
        }

        private void DealFlop()
        {
            State = PokerState.Flop;
            deck.Draw();
            CommunityCards.Add(deck.Draw());
            CommunityCards.Add(deck.Draw());
            CommunityCards.Add(deck.Draw());
            OnStateChanged?.Invoke();
            OnCommunityUpdated?.Invoke(CommunityCards);
            BeginStreet();
        }

        private void DealTurn()
        {
            State = PokerState.Turn;
            deck.Draw();
            CommunityCards.Add(deck.Draw());
            OnStateChanged?.Invoke();
            OnCommunityUpdated?.Invoke(CommunityCards);
            BeginStreet();
        }

        private void DealRiver()
        {
            State = PokerState.River;
            deck.Draw();
            CommunityCards.Add(deck.Draw());
            OnStateChanged?.Invoke();
            OnCommunityUpdated?.Invoke(CommunityCards);
            BeginStreet();
        }

        private void RunAI()
        {
            if (roundEnded) return;

            if (aiActedThisStreet)
            {
                AdvanceStreet();
                return;
            }

            aiActedThisStreet = true;

            var aiCards = new List<Card>(AIHand);
            aiCards.AddRange(CommunityCards);
            int   score    = BestHandScore(aiCards);
            float strength = score / (8f * 10_000_000f);
            bool  bluff    = Random.value < 0.18f;

            int aiOwed = Mathf.Min(ToCall - aiStreetContrib, aiStack);
            aiOwed = Mathf.Max(aiOwed, 0);

            if (aiOwed > 0)
            {
                if (strength >= 0.55f || bluff)
                {
                    if (strength >= 0.75f && Random.value < 0.45f)
                    {
                        int raiseExtra = Mathf.Min(MinBet, aiStack - aiOwed);
                        if (raiseExtra > 0)
                        {
                            CollectFromAI(aiOwed + raiseExtra);
                            ToCall = aiStreetContrib;
                            SendAILine(betLines);
                            PlayerMustAct = true;
                            OnStateChanged?.Invoke();
                            return;
                        }
                    }
                    CollectFromAI(aiOwed);
                    SendAILine(callLines);
                    AdvanceStreet();
                }
                else
                {
                    if (roundEnded) return;
                    roundEnded = true;
                    SendAILine(foldLines);
                    LastResult = RoundResult.PlayerWin;
                    int payout = Pot;
                    economyManager.AddChips(payout);
                    economyManager.CheckWinLossCondition();
                    State = PokerState.RoundOver;
                    OnStateChanged?.Invoke();
                    OnRoundComplete?.Invoke(RoundResult.PlayerWin, payout);
                }
            }
            else
            {
                if (strength >= 0.45f || bluff)
                {
                    int amount = Mathf.Min(MinBet, aiStack);
                    if (amount > 0 && economyManager.Chips > 0)
                    {
                        CollectFromAI(amount);
                        ToCall = aiStreetContrib;
                        SendAILine(betLines);
                        PlayerMustAct = true;
                        OnStateChanged?.Invoke();
                        return;
                    }
                }
                SendAILine(checkLines);
                AdvanceStreet();
            }
        }

        private RoundResult DetermineWinner()
        {
            var allPlayer = new List<Card>(PlayerHand);
            allPlayer.AddRange(CommunityCards);
            var allAI = new List<Card>(AIHand);
            allAI.AddRange(CommunityCards);

            int playerScore = BestHandScore(allPlayer);
            int aiScore     = BestHandScore(allAI);

            if (playerScore > aiScore) return RoundResult.PlayerWin;
            if (aiScore > playerScore) return RoundResult.AIWin;
            return RoundResult.Split;
        }

        private int CalculatePayout(RoundResult result) => result switch
        {
            RoundResult.PlayerWin => Pot,
            RoundResult.Split     => Pot / 2,
            _                     => 0
        };

        public static int BestHandScore(List<Card> cards)
        {
            int best = 0;
            int n    = cards.Count;
            for (int a = 0; a < n - 4; a++)
            for (int b = a + 1; b < n - 3; b++)
            for (int c = b + 1; c < n - 2; c++)
            for (int d = c + 1; d < n - 1; d++)
            for (int e = d + 1; e < n;     e++)
            {
                int s = ScoreFiveCard(new List<Card>
                    { cards[a], cards[b], cards[c], cards[d], cards[e] });
                if (s > best) best = s;
            }
            return best;
        }

        private static int ScoreFiveCard(List<Card> h)
        {
            h.Sort((a, b) => b.rank.CompareTo(a.rank));

            bool flush = h[0].suit == h[1].suit && h[1].suit == h[2].suit &&
                         h[2].suit == h[3].suit && h[3].suit == h[4].suit;

            bool allDistinct = h[0].rank != h[1].rank && h[1].rank != h[2].rank &&
                               h[2].rank != h[3].rank && h[3].rank != h[4].rank;
            bool straight = allDistinct && (h[0].rank - h[4].rank == 4);

            bool wheel = h[0].rank == 14 && h[1].rank == 5 && h[2].rank == 4 &&
                         h[3].rank == 3  && h[4].rank == 2;
            if (wheel) straight = true;

            var groups = new Dictionary<int, int>();
            foreach (var c in h)
            {
                if (!groups.ContainsKey(c.rank)) groups[c.rank] = 0;
                groups[c.rank]++;
            }

            int maxGroup  = 0;
            int pairCount = 0;
            foreach (var v in groups.Values)
            {
                if (v > maxGroup) maxGroup = v;
                if (v == 2) pairCount++;
            }

            bool hasFour   = maxGroup == 4;
            bool hasThree  = maxGroup == 3;
            bool hasTwoPair = pairCount == 2;
            bool fullHouse = hasThree && pairCount == 1;

            int category;
            if      (straight && flush) category = 8;
            else if (hasFour)           category = 7;
            else if (fullHouse)         category = 6;
            else if (flush)             category = 5;
            else if (straight)          category = 4;
            else if (hasThree)          category = 3;
            else if (hasTwoPair)        category = 2;
            else if (maxGroup >= 2)     category = 1;
            else                        category = 0;

            var sortedGroups = new List<KeyValuePair<int,int>>(groups);
            sortedGroups.Sort((a, b) =>
            {
                if (b.Value != a.Value) return b.Value.CompareTo(a.Value);
                return b.Key.CompareTo(a.Key);
            });

            var primary   = new List<int>();
            var secondary = new List<int>();
            foreach (var kvp in sortedGroups)
            {
                if (kvp.Value > 1)
                    for (int i = 0; i < kvp.Value; i++) primary.Add(kvp.Key);
                else
                    secondary.Add(kvp.Key);
            }
            secondary.Sort((a, b) => b.CompareTo(a));

            List<int> tieRanks;
            if (straight || flush)
            {
                tieRanks = new List<int>();
                foreach (var c in h) tieRanks.Add(c.rank);
                if (wheel) { tieRanks.Remove(14); tieRanks.Add(1); tieRanks.Sort((a, b) => b.CompareTo(a)); }
            }
            else
            {
                tieRanks = new List<int>(primary);
                tieRanks.AddRange(secondary);
            }

            int tiebreaker = 0;
            foreach (int r in tieRanks) tiebreaker = tiebreaker * 15 + r;

            return category * 10_000_000 + tiebreaker;
        }

        private void CollectFromPlayer(int amount)
        {
            amount = Mathf.Min(amount, economyManager.Chips);
            if (amount <= 0) return;
            economyManager.DeductBet(amount);
            Pot                 += amount;
            playerStreetContrib += amount;
            PlayerRoundContrib  += amount;
        }

        private void CollectFromAI(int amount)
        {
            amount = Mathf.Min(amount, aiStack);
            if (amount <= 0) return;
            aiStack         -= amount;
            Pot             += amount;
            aiStreetContrib += amount;
        }

        private void RevealAIHand()
        {
            foreach (var c in AIHand) c.faceDown = false;
            OnAIHandUpdated?.Invoke(AIHand, true);
        }

        private void SendAILine(string[] pool) =>
            OnAIMessage?.Invoke(pool[Random.Range(0, pool.Length)]);
    }
}