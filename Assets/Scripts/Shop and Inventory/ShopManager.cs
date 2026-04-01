
using System.Collections.Generic;
using UnityEngine;
using HouseOfGains.Economy;

namespace HouseOfGains.ShopAndInventory
{
    public class ShopManager : MonoBehaviour
    {
        [SerializeField] private List<ShopItems> shopItems;

        [SerializeField] private ShopSlot[] shopSlots;
        [SerializeField] static InventoryManager inventoryManager;
        [SerializeField] private List<ItemSO> drinkPool; // All possible drinks
        //private List<ItemSO> purchasedItems = new List<ItemSO>();
        //[SerializeField] private ShopInfo shopInfo;

        //private EconomyManager economy;
        private void Start()
        {
            PopulateShopItems();

        }

        public void PopulateShopItems()
        {
            //if (shopItems == null || shopSlots == null) return;
            if (drinkPool == null || drinkPool.Count == 0)
            {
                Debug.LogWarning("ShopManager: drinkPool is empty!");
                return;
            }

            // Shuffle the pool and pick as many as there are slots
            List<ItemSO> selected = GetRandomDrinks(shopSlots.Length);

            for (int i = 0; i < shopItems.Count && i < shopSlots.Length; i++)
            {
                ShopItems shopItem = shopItems[i];
                shopSlots[i].Initialise(shopItem.itemSO, shopItem.itemSO.price);
            }

            for (int i = shopItems.Count; i < shopSlots.Length; i++)
            {
                shopSlots[i].gameObject.SetActive(false);
            }
        }

        public void TryBuyItem(ItemSO itemSO, int price)
        {

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("ShopManager: InventoryManager Instance is missing! Did you forget to put it in the first scene?");
                return;
            }

            if (itemSO == null)
            {
                Debug.LogError("ShopManager: The item you're trying to buy is null!");
                return;
            }

            if (EconomyManager.Instance == null)
            {
                Debug.LogError("ShopManager: EconomyManager Instance is missing!");
                return;
            }

            if (price <= EconomyManager.Instance.Chips)
            {
                InventoryManager.Instance.AddDrink(itemSO);
                EconomyManager.Instance.RemoveChips(price);
                Debug.Log($"Purchased {itemSO.itemName} for ${price}");

                //Add check if player can continue
                EconomyManager.Instance.CheckWinLossCondition();
            }
            else
            {
                Debug.Log($"Not enough chips to buy {itemSO.itemName}. Need {price}, have {EconomyManager.Instance.Chips}.");
            }
        }

        private List<ItemSO> GetRandomDrinks(int count)
        {
            // Copy the pool so we don't modify the original
            List<ItemSO> shuffled = new List<ItemSO>(drinkPool);

            // Fisher-Yates shuffle
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }

            // Return however many we need (or all if pool is smaller than slot count)
            return shuffled.GetRange(0, Mathf.Min(count, shuffled.Count));
        }
    }

}

[System.Serializable]
public class ShopItems
{
    public ItemSO itemSO;
    //public int price;
}

