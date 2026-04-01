using System.Collections.Generic;
using UnityEngine;
using HouseOfGains.Dealers;

namespace HouseOfGains.MiniGames.Cards
{
    public enum Suit  { Hearts, Diamonds, Clubs, Spades }

    [System.Serializable]
    public class Card
    {
        public Suit   suit;
        public int    rank;
        public string displayName;
        public bool   faceDown;

        public int BlackjackValue()
        {
            if (rank >= 10 && rank <= 13) return 10;
            if (rank == 14)               return 11;
            return rank;
        }

        public override string ToString() => faceDown ? "??" : displayName;

         public string SpriteName()
        {
            string suitStr = suit.ToString().ToLower();
            string rankStr = "";
            if (rank < 11)
            {
                rankStr = rank.ToString();
            }
            else
            {
                switch (rank)
                {
                    case 11:    //jack
                        rankStr = "jack";
                        break;
                    case 12:    //queen
                        rankStr = "queen";
                        break;
                    case 13:    //king
                        rankStr = "king";
                        break;
                    case 14:    //ace
                        rankStr = "ace";
                        break;
                }
            }


            return $"Cards/card_{suitStr}_{rankStr}";
        }
    }

    public class Deck
    {
        private List<Card> cards = new List<Card>();
        private DealerModifier dealer;

        private static readonly string[] suitSymbols = { "♥", "♦", "♣", "♠" };
        private static readonly string[] rankNames =
            { "", "", "2","3","4","5","6","7","8","9","10","J","Q","K","A" };

        public Deck(DealerModifier activeDealer = null, bool shuffle = true)
        {
            dealer = activeDealer;
            Build();
            if (shuffle) Shuffle();
        }

        private void Build()
        {
            cards.Clear();
            foreach (Suit s in System.Enum.GetValues(typeof(Suit)))
            {
                for (int r = 2; r <= 14; r++)
                {
                    cards.Add(new Card
                    {
                        suit = s,
                        rank = r,
                        displayName = rankNames[r] + suitSymbols[(int)s],
                        faceDown = false
                    });
                }
            }
        }

        public void Shuffle()
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }

        public Card Draw()
        {
            if (cards.Count == 0) { Build(); Shuffle(); } 

           
            if (dealer != null && dealer.Config.highCardBias > 0f)
            {
               
                int biasedRank = dealer.GetBiasedRank();

                
                int riggedIndex = cards.FindIndex(c => c.rank == biasedRank);

                
                if (riggedIndex != -1)
                {
                    Card riggedCard = cards[riggedIndex];
                    cards.RemoveAt(riggedIndex);
                    return riggedCard;
                }
            }
            

            
            Card c = cards[0];
            cards.RemoveAt(0);
            return c;
        }

        public int Count => cards.Count;
    }
}

