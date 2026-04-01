using UnityEngine;

/*public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;
    public static InventoryManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void Start()
    {
        foreach (var slot in itemSlots)
        {
            slot.UpdateUI();
        }
    }

    private void OnEnable()
    {
        Drink.OnDrinkPurchased += AddDrink;
    }

    private void OnDisable()
    {
        Drink.OnDrinkPurchased -= AddDrink;
    }

    public void AddDrink(ItemSO itemSO)
    {
        // foreach (var slot in itemSlots)
        // {
        //     var slot = itemSlots[i];
        //     if (slot.itemSO == null)
        //     {
        //         slot.itemSO = itemSO;
        //         slot.UpdateUI();
        //         return;
        //     }
        //     // MAKE ITEMS SHIFT DOWN AS NEW ONES ARE GAINED
        // }

        for (int i = itemSlots.Length - 1; i > 0; i--)
        {
            itemSlots[i].itemSO = itemSlots[i-1].itemSO;
            itemSlots[i].UpdateUI();
        }
        itemSlots[0].itemSO = itemSO;
        itemSlots[0].UpdateUI();
    }
}*/
public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;
    public static InventoryManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Start()
    {
        foreach (var slot in itemSlots)
            slot.UpdateUI();
    }

    private void OnEnable() { Drink.OnDrinkPurchased += AddDrink; }
    private void OnDisable() { Drink.OnDrinkPurchased -= AddDrink; }

    public void AddDrink(ItemSO itemSO)
    {
        // Shift drinks down, newest goes to slot 0
        for (int i = itemSlots.Length - 1; i > 0; i--)
        {
            itemSlots[i].itemSO = itemSlots[i - 1].itemSO;
            itemSlots[i].UpdateUI();
        }
        itemSlots[0].itemSO = itemSO;
        itemSlots[0].UpdateUI();
    }

    public ItemSO[] GetAllDrinks()
    {
        var drinks = new System.Collections.Generic.List<ItemSO>();
        foreach (var slot in itemSlots)
        {
            if (slot.itemSO != null)
                drinks.Add(slot.itemSO);
        }
        return drinks.ToArray();
    }
}
