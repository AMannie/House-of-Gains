using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
namespace HouseOfGains.ShopAndInventory{
public class ShopSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    public ItemSO itemSO;
    public TMP_Text itemPrice;
    public Image itemImage;

    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopInfo shopInfo;
    public int price;

    public void Initialise(ItemSO newItemSO, int price)
    {
        itemSO = newItemSO;
        itemImage.sprite = itemSO.itemIcon;
        //itemNameText.text = itemSO.name;
        this.price = price;
        itemPrice.text = "$" + price.ToString();
    }

    public void OnBuyButtonClicked()
    {
        shopManager.TryBuyItem(itemSO, price);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
        shopInfo.ShowItemInfo(itemSO);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
        shopInfo.HideItemInfo();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
        if (itemSO != null)
        {
            shopInfo.FollowMouse();
        }
    }

    /*public void InjectDependencies(ShopManager manager, ShopInfo info)
{
    shopManager = manager;
    shopInfo = info;
}*/
}
}
