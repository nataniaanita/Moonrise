using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRadius = 3f;
    public GameObject interactionPanel;
    public TextMeshProUGUI interactionText;
    private GameObject currentInteractable;

    public Animator playerAnimator;
    public Player player;
    [HideInInspector] public bool isStoreOpen = false;

    private void Start()
    {
        CanvasGroup canvasGroup = interactionPanel.GetComponent<CanvasGroup>();
    }

    void Update()
    {
        DetectAndShowInteractable();

        if (isStoreOpen)
        {
            HideInteractUI();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F) && currentInteractable != null)
        {
            Interactable interactable = currentInteractable.GetComponent<Interactable>();
            interactable?.Interact();

            if (currentInteractable.TryGetComponent<TreeCutting>(out TreeCutting tree))
            {
                StartChoppingAnimation();
            }

            if (currentInteractable.TryGetComponent<Plant>(out Plant plant))
            {
                HandlePlantInteraction(plant);
            }
        }

        if (player.IsMoving() && currentInteractable != null && currentInteractable.TryGetComponent<TreeCutting>(out TreeCutting treeCutting))
        {
            treeCutting.InterruptChop();
        }
    }

    void DetectAndShowInteractable()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactionRadius);
        bool anyInteractable = false;

        foreach (Collider col in hitColliders)
        {
            if (col.GetComponent<TreeCutting>())
            {
                ShowInteractUI("CUT TREE");
                currentInteractable = col.gameObject;
                anyInteractable = true;
            }
            else if (col.TryGetComponent<Plant>(out Plant plant))
            {
                if (!plant.isPlanted)
                {
                    // ShowInteractUI("PLANT SEED");
                }
                else if (plant.isMature)
                {
                    ShowInteractUI("COLLECT PLANT");
                }
                else
                {
                    ShowInteractUI("DESTROY PLANT");
                }

                currentInteractable = col.gameObject;
                anyInteractable = true;
            }
            else if (col.TryGetComponent<NPCInteractable>(out NPCInteractable npc))
            {
                ShowInteractUI(npc.interactionMessage);
                currentInteractable = col.gameObject;
                anyInteractable = true;
            }
        }

        if (!anyInteractable)
        {
            HideInteractUI();
            currentInteractable = null;
        }
    }

    public void ShowInteractUI(string text)
    {
        if (interactionPanel == null) return;
        interactionPanel.SetActive(true);
        interactionText.text = text;
    }

    public void HideInteractUI()
    {
        interactionPanel.SetActive(false);
    }

    public bool IsInteractingWith(GameObject obj)
    {
        return currentInteractable == obj;
    }

    public void StartChoppingAnimation()
    {
        if (Inventory.instance != null && Inventory.instance.IsWeaponEquipped("AXE"))
        {
            playerAnimator.ResetTrigger("Idle");
            playerAnimator.SetTrigger("Chopping");
        }
    }

    public void ResetToIdleAnimation()
    {
        playerAnimator.ResetTrigger("Chopping");
        playerAnimator.SetTrigger("Idle");
    }

    void HandlePlantInteraction(Plant plant)
    {
        if (!plant.isPlanted)
        {
            plant.PlantSeed();
            ShowInteractUI("DESTROY PLANT");
        }
        else if (plant.isMature)
        {
            plant.CollectPlant();
            HideInteractUI();
        }
        else
        {
            plant.DestroyPlant();
            // ShowInteractUI("PLANT SEED");
        }
    }
}
