using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory instance;
    public int wood = 0;

    void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Inventory found!");
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        ResetItemQuantities();
    }

    public delegate void OnItemChanged();
    public OnItemChanged onItemChangedCallback;

    public int space = 20;
    public List<Item> inventory = new List<Item>();
    public List<Item> allItems;
    public GameObject quiver;

    [HideInInspector] public Item equippedWeapon;
    public Transform weaponHolder, weaponHolderLeft;
    private GameObject currentWeaponInstance;

    public GameObject smokeEffectPrefab;
    public Transform effectSpawnPoint;

    private void Start()
    {
        ResetItemQuantities();

        foreach (Item item in allItems)
        {
            if (item.isDefaultItem)
            {
                Add(item, 1);
            }
        }
    }

    private void ResetItemQuantities()
    {
        foreach (Item item in allItems)
        {
            item.quantity = 0;
        }
        Debug.Log("All item quantities have been reset to 0.");
    }

    public bool Add(Item item, int quantity)
    {
        Item existingItem = inventory.Find(i => i.name == item.name);

        if (existingItem != null)
        {
            existingItem.quantity += quantity;
        }
        else
        {
            Item newItem = Instantiate(item);
            newItem.quantity = quantity;
            inventory.Add(newItem);
        }

        onItemChangedCallback?.Invoke();
        return true;
    }
    public void UpdateItemQuantity(string itemName, int newQuantity)
    {
        Item inventoryItem = inventory.Find(i => i.name == itemName);
        if (inventoryItem != null)
        {
            inventoryItem.quantity = newQuantity;
        }
        else
        {
            Debug.LogWarning($"⚠️ Item {itemName} not found in Inventory!");
        }
    }

    public int GetUpdatedQuantity(string itemName)
    {
        Item inventoryItem = inventory.Find(i => i.name == itemName);
        return inventoryItem != null ? inventoryItem.quantity : 0;
    }

    public void EquipWeapon(Item weapon)
    {
        if (equippedWeapon == weapon) return;
        equippedWeapon = weapon;

        if (currentWeaponInstance != null)
        {
            Destroy(currentWeaponInstance);
        }

        if (weaponHolder != null && weapon != null && weapon.prefab != null)
        {
            if (weapon.name == "BOW")
            {
                currentWeaponInstance = Instantiate(weapon.prefab, weaponHolderLeft);
                currentWeaponInstance.tag = "Bow";
                quiver.SetActive(true);
            }
            else if (weapon.name == "FISHING ROD")
            {
                currentWeaponInstance = Instantiate(weapon.prefab, weaponHolder);
                currentWeaponInstance.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
            else
            {
                currentWeaponInstance = Instantiate(weapon.prefab, weaponHolder);
                quiver.SetActive(false);
            }

            currentWeaponInstance.transform.localPosition = Vector3.zero;

            if (smokeEffectPrefab != null && effectSpawnPoint != null)
            {
                GameObject smoke = Instantiate(smokeEffectPrefab, effectSpawnPoint.position, Quaternion.identity);
                Destroy(smoke, 2f);
            }
        }

        onItemChangedCallback?.Invoke();
    }


    public void RemoveResource(Item resource)
    {
        Item inventoryItem = inventory.Find(i => i.name == resource.name);
        if (inventoryItem != null)
        {
            inventoryItem.quantity--;
            if (inventoryItem.quantity <= 0)
            {
                inventory.Remove(inventoryItem);
            }
        }

        onItemChangedCallback?.Invoke();
    }

    public void SpendResource(string resourceName, int amount)
    {
        Item resource = inventory.Find(i => i.name == resourceName);
        if (resource != null && resource.quantity >= amount)
        {
            resource.quantity -= amount;
            if (resource.quantity <= 0)
            {
                inventory.Remove(resource);
            }
            onItemChangedCallback?.Invoke();
        }
    }

    public bool IsWeaponEquipped(string weaponName)
    {
        return equippedWeapon != null && equippedWeapon.name == weaponName;
    }

    public List<Item> GetEquipmentItems()
    {
        return inventory.Where(item => item.itemType == ItemType.Weapon).ToList();
    }

    public List<Item> GetResourceItems()
    {
        return inventory.Where(item => item.itemType == ItemType.Resource).ToList();
    }
    public void SyncItemQuantityWithDatabase()
    {
        foreach (Item inventoryItem in inventory)
        {
            Item databaseItem = allItems.Find(i => i.name == inventoryItem.name);
            if (databaseItem != null)
            {
                databaseItem.quantity = inventoryItem.quantity;
            }
        }
    }
    public bool HasEnoughResource(string resourceName, int amount)
    {
        Item resource = inventory.Find(i => i.name == resourceName);
        return resource != null && resource.quantity >= amount;
    }


}
