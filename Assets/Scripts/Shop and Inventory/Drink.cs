using System;
using UnityEngine;

public class Drink : MonoBehaviour
{
    public ItemSO itemSO;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    public static event Action<ItemSO> OnDrinkPurchased;


    private void OnValidate()
    {
        if (itemSO == null)
        {
            return;
        }

        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null)
            {
                return;
            }
            spriteRenderer.sprite = itemSO.itemIcon;
            this.name = itemSO.itemName;
        };
    }

    // when purchased
    /**private void OnPurchase()
    {
        animator.Play("DrinkPurchase");
        OnDrinkPurchased?.Invoke(itemSO);
        Destroy(gameObject, .5f);
    }**/
}
