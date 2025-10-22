using UnityEngine;
using System.Collections;

public class FishingSystem : MonoBehaviour
{
    public Camera playerCamera;
    public Camera fishingCamera;
    private Player playerMovement;
    private bool isFishing = false;

    void Start()
    {
        playerMovement = FindObjectOfType<Player>();
        playerCamera = Camera.main;
        playerCamera.enabled = true;
        fishingCamera.enabled = false;
    }

    public void StartFishing()
    {
        if (isFishing) return;

        isFishing = true;
        playerMovement.enabled = false;

        playerCamera.enabled = false;
        fishingCamera.enabled = true;

        FindObjectOfType<FishingMinigame>().StartMiniGame();
    }

    public void EndFishing()
    {
        isFishing = false;
        playerMovement.enabled = true;

        playerCamera.enabled = true;
        fishingCamera.enabled = false;
    }
}
