using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public List<ShopItem> ownedItems = new List<ShopItem>();
    public PlayerStats playerStats;
    public GameObject errorPanel;
    public TextMeshProUGUI errorText;
    public float errorDisplayDuration = 2f;

    private void Start()
    {
    }

    public bool HasItem(ShopItem item)
    {
        return ownedItems.Contains(item);
    }

    public bool HasEnoughMoney(int totalPrice)
    {
        return playerStats.gold >= totalPrice;
    }

    public bool HasItemByName(string itemName)
    {
        return ownedItems.Exists(item => item.itemName == itemName) || Inventory.instance.inventory.Exists(item => item.name == itemName);
    }

    public int GetResourceQuantity(ShopItem item)
    {
        Item inventoryItem = Inventory.instance.inventory.Find(i => i.name == item.itemName);
        return inventoryItem != null ? inventoryItem.quantity : 0;
    }

    public void ShowErrorMessage(string message)
    {
        if (errorPanel != null && errorText != null)
        {
            errorText.text = message;
            errorPanel.SetActive(true);

            // errorPanel.transform.SetAsLastSibling();

            StopAllCoroutines();
            StartCoroutine(HideErrorMessageAfterDelay());
        }
    }


    IEnumerator HideErrorMessageAfterDelay()
    {
        yield return new WaitForSeconds(errorDisplayDuration);
        errorPanel.SetActive(false);
    }

    public bool BuyItem(ShopItem item, int quantity)
    {
        int totalPrice = item.price * quantity;

        if (!HasEnoughMoney(totalPrice))
        {
            ShowErrorMessage("Your money is not enough!");
            return false;
        }

        playerStats.SpendGold(totalPrice);

        if (item.itemType == ItemType.Resource)
        {
            Item inventoryItem = Inventory.instance.inventory.Find(i => i.name == item.itemName);

            if (inventoryItem != null)
            {
                inventoryItem.quantity += quantity;
            }
            else
            {
                inventoryItem = Inventory.instance.allItems.Find(i => i.name == item.itemName);
                if (inventoryItem != null)
                {
                    inventoryItem.quantity = quantity;
                    Inventory.instance.inventory.Add(inventoryItem);
                }
            }

            Inventory.instance.UpdateItemQuantity(inventoryItem.name, inventoryItem.quantity);
        }
        else
        {
            if (!ownedItems.Contains(item))
            {
                ownedItems.Add(item);
            }
        }

        Inventory.instance.SyncItemQuantityWithDatabase();
        InventoryUI.instance.UpdateUI();

        return true;
    }

    public bool SellResource(ShopItem item, int quantity)
    {
        if (!item.canBeSold)
        {
            ShowErrorMessage("This item cannot be sold!");
            return false;
        }

        Item inventoryItem = Inventory.instance.inventory.Find(i => i.name == item.itemName);

        if (inventoryItem == null || inventoryItem.quantity < quantity)
        {
            ShowErrorMessage("Not enough resources to sell!");
            return false;
        }

        inventoryItem.quantity -= quantity;
        playerStats.AddMoney(item.price * quantity);

        if (inventoryItem.quantity <= 0)
        {
            Inventory.instance.RemoveResource(inventoryItem);
        }

        // Debug.Log($"Sold {quantity}x {item.itemName}");
        return true;
    }
}
