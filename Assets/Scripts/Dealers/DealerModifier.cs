//using System.Diagnostics;
using UnityEngine;

namespace HouseOfGains.Dealers
{

    public class DealerModifier
    {
        public DealerConfig Config { get; private set; }

        public DealerModifier(DealerConfig config) => Config = config;

        public int ModifyPayout(int rawPayout, int originalBet, bool isWin)
        {
            float payout = rawPayout;
            payout *= Config.payoutMultiplier;

            if (Config.stealFraction > 0f && rawPayout > originalBet)
            {
                float winnings = rawPayout - originalBet;
                payout -= winnings * Config.stealFraction;
            }

            // Apply drink effects
            if (InventoryManager.Instance != null)
            {
                Debug.Log("Inventory Checker is not null");
                foreach (ItemSO drink in InventoryManager.Instance.GetAllDrinks())
                {
                    Debug.Log("Inventory Checker: "+ drink.itemName);
                    payout *= isWin ? drink.winMultiplier : drink.lossMultiplier;
                }
            }

            return Mathf.Max(0, Mathf.RoundToInt(payout));
        }

        public int ModifyLoss(int originalLoss, bool isWin = false)
        {
            float netLoss = originalLoss * (1f - Config.lossReduction);

            // Apply drink effects to the loss amount
            if (InventoryManager.Instance != null)
            {
                foreach (ItemSO drink in InventoryManager.Instance.GetAllDrinks())
                {
                    netLoss *= isWin ? drink.winMultiplier : drink.lossMultiplier;
                }
            }

            return Mathf.RoundToInt(netLoss);
        }

        public bool RollTokenRefund()
        {
            return Config.tokenRefundChance > 0f &&
                   Random.value < Config.tokenRefundChance;
        }

        public int GetBiasedRank()
        {
            if (Config.highCardBias <= 0f)
                return Random.Range(2, 15);

            if (Random.value < Config.highCardBias)
                return Random.Range(10, 15);
            return Random.Range(2, 15);
        }
    }
}
