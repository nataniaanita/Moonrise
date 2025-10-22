using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceSlot : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI quantityText;
    public Button button;
    public Image icon;
    private Item resource;

    private void Start()
    {
        button.onClick.AddListener(UseResource);
    }

    public void AddResource(Item newResource, int quantity)
    {
        resource = newResource;
        nameText.text = resource.name;
        quantityText.text = quantity.ToString();
        icon.sprite = resource.icon;
        icon.enabled = true;
        gameObject.SetActive(true);
    }

    public void ClearSlot()
    {
        resource = null;
        nameText.text = "";
        quantityText.text = "";
        icon.enabled = false;
        gameObject.SetActive(false);
    }

    public void UseResource()
    {
        if (resource != null)
        {
            ConsumeResource();
        }
    }

    private void ConsumeResource()
    {
        if (resource != null)
        {
            PlayerStats player = FindObjectOfType<PlayerStats>();

            if (player != null)
            {
                float healPercentage = GetHealPercentage(resource.name);
                float healAmount = player.maxHealth * healPercentage;

                if (healAmount > 0)
                {
                    player.Heal(healAmount);
                    Debug.Log($"🍎 Healed for {healAmount} HP ({healPercentage * 100}% of Max HP)!");
                }
            }

            Inventory.instance.RemoveResource(resource);
            InventoryUI.instance.UpdateUI();
        }
    }

    private float GetHealPercentage(string resourceName)
    {
        switch (resourceName.ToLower())
        {
            case "tomato": return 0.05f;
            case "berries": return 0.10f;
            case "bamboo": return 0.15f;
            case "fish": return 0.07f;
            default: return 0f;
        }
    }

}
