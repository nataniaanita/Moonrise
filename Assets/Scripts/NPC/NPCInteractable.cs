using UnityEngine;

public class NPCInteractable : Interactable
{
    public GameObject storePanel;
    public PlayerInteraction playerInteraction;
    public ResourceMarket resourceMarket;

    public override void Interact()
    {
        base.Interact();
        Debug.Log($"{transform.name} Interact() called");
        OpenStore();
    }

    void OpenStore()
    {
        if (storePanel != null)
        {
            Debug.Log("Opening store panel...");
            playerInteraction.HideInteractUI();
            playerInteraction.isStoreOpen = true;
            storePanel.SetActive(true);
            Time.timeScale = 0f;

            if (resourceMarket != null)
            {
                resourceMarket.OpenShop();
            }
            else
            {
                Debug.LogWarning("ResourceMarket script is not assigned!");
            }
        }
        else
        {
            Debug.LogWarning("Store panel is not assigned!");
        }
    }

    public void CloseStore()
    {
        if (storePanel != null)
        {
            playerInteraction.isStoreOpen = false;
            storePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
