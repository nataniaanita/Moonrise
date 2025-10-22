using UnityEngine;

public class FishingUIManager : MonoBehaviour
{
    public GameObject fishingPanel;
    public GameObject interactionPanel;

    void Start()
    {
        // fishingPanel.SetActive(false);
        // interactionPanel.SetActive(false);
    }

    public void ShowFishingPanel()
    {
        fishingPanel.SetActive(true);
        interactionPanel.SetActive(false);
    }

    public void HideFishingPanel()
    {
        fishingPanel.SetActive(false);
        interactionPanel.SetActive(true);
    }
}
