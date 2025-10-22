using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Random = UnityEngine.Random;

public class CheatCodeManager : MonoBehaviour
{
    public static CheatCodeManager instance;

    private StringBuilder currentInput = new StringBuilder();

    private float cheatResetTime = 2f;
    private float lastInputTime;

    public GameObject cheatNotification;
    public TextMeshProUGUI cheatText;
    public PlayerInventory playerInventory;
    public BlacksmithShop shop;
    public DropItemData woodDrop;

    private Dictionary<string, Action> cheatCodes = new Dictionary<string, Action>();

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        // wajib ada
        cheatCodes.Add("casemakernangis", () => ActivateCheat("CasemakerNangis", GrowPlantsFaster));
        cheatCodes.Add("duaempatsatu", () => ActivateCheat("DuaEmpatSatuuu", UnlockAllEquipment));

        // random 3
        cheatCodes.Add("makemixyuey", () => ActivateCheat("MakeMiXYuey", AddLargeMoney));
        cheatCodes.Add("subcoandsbadut", () => ActivateCheat("SubcoANDsBadut", GainLargeExperience));
        cheatCodes.Add("dropwood", () => ActivateCheat("DropWood", DropWood));

        cheatNotification.SetActive(false);
    }

    private void Update()
    {
        foreach (char c in Input.inputString)
        {
            if (char.IsLetterOrDigit(c))
            {
                currentInput.Append(c);
                lastInputTime = Time.time;
                Debug.Log($"Current Input: {currentInput.ToString()}");  // Debugging
            }
        }

        if (cheatCodes.ContainsKey(currentInput.ToString().ToLower()))
        {
            Debug.Log($"Cheat Activated: {currentInput.ToString().ToLower()}");
            cheatCodes[currentInput.ToString().ToLower()]?.Invoke();
            currentInput.Clear(); // Reset setelah cheat aktif
        }

        if (Time.time - lastInputTime > cheatResetTime)
        {
            Debug.Log("Cheat input expired!");
            currentInput.Clear();
        }
    }


    void ActivateCheat(string cheatName, Action cheatAction)
    {
        cheatAction?.Invoke();
        ShowCheatNotification(cheatName);
    }

    public void ShowCheatNotification(string cheatName)
    {
        cheatText.text = $"{cheatName}";
        cheatNotification.SetActive(true);
        StartCoroutine(HideCheatNotification());
    }

    IEnumerator HideCheatNotification()
    {
        yield return new WaitForSeconds(3f);
        cheatNotification.SetActive(false);
    }

    private void AddLargeMoney()
    {
        if (PlayerStats.instance != null)
        {
            PlayerStats.instance.gold = 230000;
            PlayerStats.instance.UpdateUI();
        }
    }

    private void GainLargeExperience()
    {
        if (PlayerStats.instance != null)
        {
            PlayerStats.instance.GainExperience(50000);
        }
    }

    private void DropWood()
    {
        if (woodDrop == null)
        {
            Debug.LogError("WoodDropData is not assigned in CheatCodeManager!");
            return;
        }
        float minDistance = 2.5f;
        float maxDistance = 5f;

        Vector2 randomOffset = Random.insideUnitCircle.normalized * Random.Range(minDistance, maxDistance);
        Vector3 dropPosition = playerInventory.transform.position + new Vector3(randomOffset.x, 3, randomOffset.y);

        DropManager.Instance.SpawnDrop(woodDrop, dropPosition, true);
    }

    private void GrowPlantsFaster()
    {
        Debug.Log("Cheat activated: plants grow in 10s!");
    }

    private void UnlockAllEquipment()
    {
        if (playerInventory != null && shop != null)
        {
            List<string> equipmentList = new List<string> { "BOW", "SWORD", "FISHING ROD" };

            foreach (string equipName in equipmentList)
            {
                ShopItem shopItem = shop.itemsForSale.Find(item => item.itemName == equipName);
                if (shopItem != null && !playerInventory.HasItem(shopItem))
                {
                    playerInventory.ownedItems.Add(shopItem);

                    Item itemToAdd = Inventory.instance.allItems.Find(i => i.name == equipName);
                    if (itemToAdd != null && !Inventory.instance.inventory.Contains(itemToAdd))
                    {
                        Inventory.instance.inventory.Add(itemToAdd);
                    }
                }
            }

            if (InventoryUI.instance != null)
            {
                InventoryUI.instance.UpdateUI();
            }

            shop.RefreshShopUI();
        }
    }
}