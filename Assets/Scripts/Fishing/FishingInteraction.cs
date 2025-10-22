using UnityEngine;
using TMPro;
using System.Collections;

public class FishingInteraction : MonoBehaviour
{
    public GameObject fishingPanel;
    public GameObject interactionPanel;
    public TextMeshProUGUI interactionText;
    public Animator playerAnimator;
    private PlayerInventory playerInventory;
    private FishingSystem fishingSystem;
    private bool isFishing = false; // Gunakan Boolean
    private bool isPlayerInDock = false;

    private Transform fishingRod;

    void Start()
    {
        playerInventory = FindObjectOfType<PlayerInventory>();
        fishingSystem = FindObjectOfType<FishingSystem>();

        fishingPanel.SetActive(false);
        interactionPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInDock = true;
            ShowInteractionUI("FISHING");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInDock = false;
            HideInteractionUI();
        }
    }

    private void Update()
    {
        if (isPlayerInDock && Input.GetKeyDown(KeyCode.F) && !isFishing)
        {
            if (Inventory.instance.IsWeaponEquipped("FISHING ROD"))
            {
                StartFishing();
            }
            else
            {
                playerInventory.ShowErrorMessage("You need a Fishing Rod!");
            }
        }
    }

    void ShowInteractionUI(string text)
    {
        interactionPanel.SetActive(true);
        interactionText.text = text;
    }

    void HideInteractionUI()
    {
        interactionPanel.SetActive(false);
    }

    void StartFishing()
    {
        isFishing = true;
        playerAnimator.SetBool("IsFishing", true);

        HideInteractionUI();
        fishingPanel.SetActive(true);
        fishingSystem.StartFishing();

        StartCoroutine(SetFishingRodRotation());
    }

    IEnumerator SetFishingRodRotation()
    {
        yield return new WaitForSeconds(0.1f);
        fishingRod = GameObject.FindWithTag("FishingRod")?.transform;

        if (fishingRod != null)
        {
            fishingRod.localRotation = Quaternion.Euler(90, 0, 0);
        }
    }

    public void StopFishing()
    {
        isFishing = false;
        fishingPanel.SetActive(false);
        ShowInteractionUI("FISHING");

        StartCoroutine(ResetToIdleAfterDelay(1f));
    }

    private IEnumerator ResetToIdleAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        playerAnimator.SetBool("IsFishing", false);

        if (fishingRod != null)
        {
            fishingRod.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }
}
