using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI instance;
    public Transform equipmentParent;
    public Transform resourceParent;
    public GameObject equipmentTab;
    public GameObject resourceTab;
    public Button equipButton, equipButton2;
    public Button recButton, recButton2;

    public GameObject inventorySlotPrefab;
    public GameObject resourceSlotPrefab;

    Inventory inventory;
    List<GameObject> activeEquipmentSlots = new List<GameObject>();
    List<GameObject> activeResourceSlots = new List<GameObject>();

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        inventory = Inventory.instance;

        if (inventory != null)
        {
            inventory.onItemChangedCallback += UpdateUI;
        }

        UpdateUI();
    }


    public void UpdateUI()
    {
        ClearInventoryUI();

        List<Item> equipmentItems = inventory.GetEquipmentItems();
        List<Item> resourceItems = inventory.GetResourceItems();

        PlayerInventory playerInventory = FindObjectOfType<PlayerInventory>();
        if (playerInventory != null)
        {
            foreach (ShopItem shopItem in playerInventory.ownedItems) // ini buat yg equipment tp beli dri shop jdi di add dulu ke list 
            {
                Item existingItem = Inventory.instance.allItems.Find(i => i.name == shopItem.itemName);

                if (existingItem != null && !equipmentItems.Contains(existingItem))
                {
                    equipmentItems.Add(existingItem);
                    Debug.Log($"Added {existingItem.name} from ownedItems to Equipment Tab");
                }
                else if (existingItem == null)
                {
                    Debug.LogWarning($"Item {shopItem.itemName} not found in allItems!");
                }
            }
        }

        foreach (var item in equipmentItems)
        {
            GameObject newSlot = Instantiate(inventorySlotPrefab, equipmentParent);
            InventorySlot slot = newSlot.GetComponent<InventorySlot>();
            slot.AddItem(item);

            slot.equippedIndicator.SetActive(inventory.equippedWeapon == item);
            activeEquipmentSlots.Add(newSlot);
        }

        foreach (var item in resourceItems)
        {
            GameObject newSlot = Instantiate(resourceSlotPrefab, resourceParent);
            ResourceSlot slot = newSlot.GetComponent<ResourceSlot>();
            slot.AddResource(item, item.quantity);
            activeResourceSlots.Add(newSlot);
        }
    }

    private void ClearInventoryUI()
    {
        foreach (var slot in activeEquipmentSlots)
        {
            Destroy(slot);
        }
        activeEquipmentSlots.Clear();

        foreach (var slot in activeResourceSlots)
        {
            Destroy(slot);
        }
        activeResourceSlots.Clear();
    }

    public void ShowEquipmentTab()
    {
        equipmentTab.SetActive(true);
        resourceTab.SetActive(false);
        SetButtonState(equipButton, true);
        SetButtonState(recButton, false);
    }

    public void ShowResourceTab()
    {
        equipmentTab.SetActive(false);
        resourceTab.SetActive(true);
        SetButtonState(recButton2, true);
        SetButtonState(equipButton2, false);
    }

    private void SetButtonState(Button button, bool isActive)
    {
        if (button != null)
        {
            button.image.color = isActive ? Color.white : Color.gray;
        }
    }
}
