using UnityEngine;
using TMPro;

namespace HouseOfGains.ShopAndInventory
{
    public class ShopInfo : MonoBehaviour
    {
        public CanvasGroup itemInfo;
        public TMP_Text itemNameText;
        public TMP_Text itemDescriptionText;

        private RectTransform infoPanelRect;

        private void Awake()
        {
            infoPanelRect = GetComponent<RectTransform>();
        }

        public void ShowItemInfo(ItemSO itemSO)
        {
            if (itemInfo == null || itemNameText == null || itemDescriptionText == null)
            {
                Debug.LogError("ShopInfo: One or more UI references are not assigned in the Inspector!");
                return;
            }

            itemInfo.alpha = 1;

            itemNameText.text = itemSO.itemName;
            itemDescriptionText.text = itemSO.itemDescription;
        }

        public void HideItemInfo()
        {
            itemInfo.alpha = 0;

            itemNameText.text = "";
            itemDescriptionText.text = "";
        }

        public void FollowMouse()
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 offset = new Vector3(10, -10, 0);

            infoPanelRect.position = mousePosition + offset;
        }
    }
}
