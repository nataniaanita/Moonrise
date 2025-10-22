using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class ResourceMarket : MonoBehaviour, IShop
{
    public List<ShopItem> resourcesForSale;
    public Transform resourceListParent;
    public GameObject shopItemPrefab;

    public Image selectedItemIcon;
    public TextMeshProUGUI selectedItemName;
    public TextMeshProUGUI quantityOwned;
    public TextMeshProUGUI totalPriceText;
    public TextMeshProUGUI quantityUserBuy;
    public Button buyButton, sellButton;

    private ShopItem selectedItem;
    private PlayerInventory playerInventory;
    private int selectedQuantity = 1;
    private int itemPrice;

    private void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        PopulateMarketUI();
    }

    void PopulateMarketUI()
    {
        foreach (Transform child in resourceListParent)
        {
            Destroy(child.gameObject);
        }

        foreach (ShopItem item in resourcesForSale)
        {
            GameObject newItem = Instantiate(shopItemPrefab, resourceListParent);
            ShopItemUI itemUI = newItem.GetComponent<ShopItemUI>();
            int updatedQuantity = Inventory.instance.GetUpdatedQuantity(item.itemName);
            item.quantity = updatedQuantity;

            itemUI.Setup(item, this);
        }
    }


    public void SelectItem(ShopItem item)
    {
        Debug.Log($"Selected {item.itemName}");
        selectedItem = item;
        selectedItemIcon.sprite = item.icon;
        selectedItemName.text = item.itemName;
        itemPrice = item.price;
        selectedQuantity = 1;
        quantityUserBuy.text = selectedQuantity.ToString();
        int totalPrice = itemPrice * selectedQuantity;
        totalPriceText.text = totalPrice.ToString();

        int ownedQuantity = playerInventory.GetResourceQuantity(item);
        quantityOwned.text = ownedQuantity + " OWNED";

        UpdateTotalPrice();
    }

    public void IncreaseQuantity()
    {
        selectedQuantity++;
        quantityUserBuy.text = selectedQuantity.ToString();
        UpdateTotalPrice();
    }

    public void DecreaseQuantity()
    {
        if (selectedQuantity > 1)
        {
            selectedQuantity--;
            quantityUserBuy.text = selectedQuantity.ToString();
            UpdateTotalPrice();
        }
    }

    void UpdateTotalPrice()
    {
        int totalPrice = itemPrice * selectedQuantity;
        totalPriceText.text = totalPrice.ToString();
        quantityUserBuy.text = selectedQuantity.ToString();
    }

    public void BuyResource()
    {
        if (selectedItem != null && playerInventory.BuyItem(selectedItem, selectedQuantity))
        {
            Debug.Log($" Refreshing UI after buying {selectedItem.itemName}");
            Inventory.instance.SyncItemQuantityWithDatabase();
            PopulateMarketUI();
            SelectItem(selectedItem);
        }
    }

    public void SellResource()
    {
        if (selectedItem != null && playerInventory.SellResource(selectedItem, selectedQuantity))
        {
            Debug.Log($"Refreshing UI after selling {selectedItem.itemName}");
            Inventory.instance.SyncItemQuantityWithDatabase();
            PopulateMarketUI();
            SelectItem(selectedItem);
        }
    }


    public void OpenShop()
    {
        Inventory.instance.SyncItemQuantityWithDatabase();
        PopulateMarketUI();
    }

}
