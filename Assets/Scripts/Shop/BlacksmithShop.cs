using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class BlacksmithShop : MonoBehaviour, IShop
{
    public List<ShopItem> itemsForSale;
    public Transform itemListParent;
    public GameObject shopItemPrefab;

    public Image selectedItemIcon;
    public TextMeshProUGUI selectedItemName;
    public TextMeshProUGUI selectedItemDescription;
    public TextMeshProUGUI selectedItemPrice;
    public Button buyButton;

    private ShopItem selectedItem;
    private PlayerInventory playerInventory;

    private void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        PopulateShopUI();
    }

    public void SelectItem(ShopItem item)
    {
        selectedItem = item;
        selectedItemIcon.sprite = item.icon;
        selectedItemName.text = item.itemName;
        selectedItemDescription.text = item.description;
        selectedItemPrice.text = item.price.ToString();

        if (playerInventory.HasEnoughMoney(item.price))
        {
            selectedItemPrice.color = Color.yellow;
        }
        else
        {
            selectedItemPrice.color = Color.red;
        }

        UpdateBuyButton();
    }


    void UpdateBuyButton()
    {
        if (playerInventory.HasItem(selectedItem) && selectedItem.isOneTimePurchase)
        {
            buyButton.interactable = false;
            buyButton.image.color = Color.gray;
            buyButton.GetComponentInChildren<TextMeshProUGUI>().text = "OWNED";
        }
        else
        {
            buyButton.interactable = true;
            buyButton.image.color = Color.green;
            buyButton.GetComponentInChildren<TextMeshProUGUI>().text = "BUY";

            if (playerInventory.HasEnoughMoney(selectedItem.price))
            {
                selectedItemPrice.color = Color.yellow;
            }
            else
            {
                selectedItemPrice.color = Color.red;
            }
        }
    }

    public void RefreshShopUI()
    {
        foreach (Transform child in itemListParent)
        {
            Destroy(child.gameObject);
        }
        PopulateShopUI();
    }

    void PopulateShopUI()
    {
        foreach (ShopItem item in itemsForSale)
        {
            GameObject newItem = Instantiate(shopItemPrefab, itemListParent);
            ShopItemUI itemUI = newItem.GetComponent<ShopItemUI>();
            itemUI.Setup(item, this);
            UpdateItemBuyButton(item, buyButton);
        }
    }

    void UpdateItemBuyButton(ShopItem item, Button itemButton)
    {
        if (playerInventory.HasItem(item))
        {
            TextMeshProUGUI buttonText = itemButton.GetComponentInChildren<TextMeshProUGUI>();
            itemButton.interactable = false;
            itemButton.image.color = Color.gray;
            buttonText.text = "OWNED";
        }
        else
        {
            itemButton.interactable = true;
            itemButton.image.color = Color.green;
            itemButton.GetComponentInChildren<TextMeshProUGUI>().text = "BUY";
        }
    }

    public void BuySelectedItem()
    {
        if (selectedItem != null && playerInventory.BuyItem(selectedItem, 1))
        {
            UpdateBuyButton();

            foreach (Transform child in itemListParent)
            {
                ShopItemUI itemUI = child.GetComponent<ShopItemUI>();
                if (itemUI != null && itemUI.shopItem == selectedItem)
                {
                    Button buyButton = child.GetComponentInChildren<Button>();
                    UpdateItemBuyButton(selectedItem, buyButton);
                }
            }
        }
    }


}
