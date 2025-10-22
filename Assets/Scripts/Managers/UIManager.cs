using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject inventoryUI;
    public GameObject characterStatsUI;
    public InventoryUI inventoryUIManager;

    public static bool isUIOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            ToggleUI(inventoryUI);
            inventoryUIManager.ShowEquipmentTab();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            ToggleUI(characterStatsUI);
        }
    }

    void ToggleUI(GameObject uiElement)
    {
        bool isActive = uiElement.activeSelf;
        uiElement.SetActive(!isActive);

        isUIOpen = inventoryUI.activeSelf || characterStatsUI.activeSelf;

        if (!isActive && uiElement == characterStatsUI)
        {
            PlayerStats playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.UpdateUI();
            }
        }
    }
}
