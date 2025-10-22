using UnityEngine;

[CreateAssetMenu(fileName = "New Shop Item", menuName = "Shop/Item")]
public class ShopItem : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public string description;
    public int price;
    public ItemType itemType;
    public bool isOneTimePurchase;
    public int quantity = 1;
    public bool canBeSold = false;
}
