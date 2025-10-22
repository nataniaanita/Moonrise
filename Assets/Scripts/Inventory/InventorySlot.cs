using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image icon;
    public Button button;
    public GameObject equippedIndicator;
    private Item item;
    public TextMeshProUGUI weaponNameText;

    private void Start()
    {
        button.onClick.AddListener(OnSlotClicked);
    }

    public void AddItem(Item newItem)
    {
        item = newItem;
        icon.sprite = item.icon;
        weaponNameText.text = item.name;
        icon.enabled = true;
        gameObject.SetActive(true);
    }

    public void ClearSlot()
    {
        item = null;
        icon.sprite = null;
        weaponNameText.text = "";
        icon.enabled = false;
        gameObject.SetActive(false);
        equippedIndicator.SetActive(false);
    }

    private void OnSlotClicked()
    {
        if (item != null && item.itemType == ItemType.Weapon)
        {
            Inventory.instance.EquipWeapon(item);
        }
    }
}
