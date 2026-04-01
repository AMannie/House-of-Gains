using UnityEngine;

[CreateAssetMenu(fileName = "New Item")]
public class ItemSO : ScriptableObject
{
    public string itemName;
    [TextArea] public string itemDescription;
    public Sprite itemIcon;

    [Header("Shop")]
    public int price;

    [Header("Drink Effect")]
    [Range(0f, 2f)] public float winMultiplier = 1f;
    [Range(0f, 2f)] public float lossMultiplier = 1f;
}