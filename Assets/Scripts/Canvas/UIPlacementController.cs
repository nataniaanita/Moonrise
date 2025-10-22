using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class UIPlacementController : MonoBehaviour
{
    public PlacementSystem placementSystem;
    public FenceDatabase fenceDatabase;
    public Transform contentPanel;
    public GameObject itemButtonPrefab;
    public Transform buttonParent;
    // public Image selectedIcon;

    public TextMeshProUGUI playerWoodText;
    public GameObject selectedItemPanel;
    public TextMeshProUGUI selectedItemName;
    public Image selectedItemIcon;
    public Button cancelButton;

    private Inventory inventory;
    private Dictionary<int, int> itemCosts = new Dictionary<int, int>()
    {
        { 1, 50 },  // SmallFarm
        { 2, 100 }, // MediumFarm
        { 3, 200 }  // LargeFarm
    };

    void Start()
    {
        inventory = Inventory.instance;
        PopulateUI();
        UpdatePlayerWoodUI();
        ClearSelectedItemDisplay();
        selectedItemPanel.SetActive(false);

        cancelButton.onClick.AddListener(CancelSelection);
    }

    void PopulateUI()
    {
        foreach (FenceData data in fenceDatabase.fenceData)
        {
            if (data.id == 4 || itemCosts.ContainsKey(data.id))
            {
                GameObject buttonObj = Instantiate(itemButtonPrefab, buttonParent);

                Button button = buttonObj.GetComponent<Button>();
                // TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
                Image buttonIcon = buttonObj.transform.Find("ObjectIcon").GetComponent<Image>();

                // buttonText.text = data.name;
                buttonIcon.sprite = data.icon;

                button.onClick.AddListener(() => TrySelectItem(data));
            }
        }
    }

    void TrySelectItem(FenceData data)
    {
        if (itemCosts.ContainsKey(data.id) && inventory.HasEnoughResource("Wood", itemCosts[data.id]))
        {
            inventory.SpendResource("WOOD", itemCosts[data.id]);
            placementSystem.StartPlacement(data.id);
            UpdatePlayerWoodUI();
            Debug.Log($"Placed {data.name}");
        }
        else if (data.id == 4)
        {
            placementSystem.StartPlacement(data.id);
            Debug.Log($"Selected {data.name}");
        }
        else
        {
            Debug.Log("Not enough wood!");
            return;
        }

        UpdateSelectedItemDisplay(data);
    }

    void UpdatePlayerWoodUI()
    {
        playerWoodText.text = $"WOOD: {inventory.GetUpdatedQuantity("WOOD")}";
    }

    void UpdateSelectedItemDisplay(FenceData data)
    {
        selectedItemPanel.SetActive(true);
        selectedItemName.text = data.name;
        selectedItemIcon.sprite = data.icon;
        selectedItemIcon.gameObject.SetActive(true);
    }

    void ClearSelectedItemDisplay()
    {
        selectedItemPanel.SetActive(false);
        selectedItemName.text = "None";
        selectedItemIcon.gameObject.SetActive(false);
    }

    void CancelSelection()
    {
        ClearSelectedItemDisplay();
        placementSystem.StopPlacement();
        Debug.Log("Placement dibatalkan!");
    }
}
