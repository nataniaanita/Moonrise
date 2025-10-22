using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemUI : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI quantityText;
    public Button button;

    public ShopItem shopItem;
    private IShop shop;

    public void Setup(ShopItem item, IShop shopReference)
    {
        shopItem = item;
        shop = shopReference;

        icon.sprite = item.icon;
        itemName.text = item.itemName;

        if (quantityText != null)
        {
            if (item.itemType == ItemType.Resource)
            {
                int updatedQuantity = Inventory.instance.GetUpdatedQuantity(item.itemName);
                shopItem.quantity = updatedQuantity;
                quantityText.text = updatedQuantity.ToString();
                quantityText.gameObject.SetActive(true);
            }
            else
            {
                quantityText.gameObject.SetActive(false);
            }
        }

        button.onClick.AddListener(SelectItem);
    }

    void SelectItem()
    {
        // Debug.Log($"Clicked on {shopItem.itemName}");
        shop.SelectItem(shopItem);
    }
}
