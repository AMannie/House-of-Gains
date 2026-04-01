using UnityEngine;

namespace HouseOfGains.Dealers
{
    
    [CreateAssetMenu(fileName = "NewDealer",
                     menuName  = "HouseOfGains/Dealer Config")]
    public class DealerConfig : ScriptableObject
    {
        [Header("Identity")]
        public string dealerName = "Dealer";
        public string description;
        public Sprite portrait;

        [Header("Payout Modifiers")]
        [Tooltip("Multiply final payout by this value (1 = no change).")]
        [Range(0f, 3f)]
        public float payoutMultiplier = 1f;

        [Tooltip("Fraction of winnings Crooked Chris steals each round.")]
        [Range(0f, 1f)]
        public float stealFraction = 0f;

        [Tooltip("Fraction loss is reduced by (0 = no reduction, 0.5 = 50% reduction).")]
        [Range(0f, 1f)]
        public float lossReduction = 0f;

        [Header("Probability Modifiers")]
        [Tooltip("Bias added to high-card probability (Lucky Lucy).")]
        [Range(0f, 1f)]
        public float highCardBias = 0f;

        [Header("Round Token Cost")]
        [Tooltip("Extra round tokens required to play at this table (Risky Robin).")]
        public int extraTokenCost = 0;

        [Tooltip("Chance to refund extra token cost after round.")]
        [Range(0f, 1f)]
        public float tokenRefundChance = 0f;
    }
}
