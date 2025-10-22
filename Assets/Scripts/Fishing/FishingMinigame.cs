using UnityEngine;
using UnityEngine.UI;

public class FishingMinigame : MonoBehaviour
{
    public RectTransform greenBG;
    public RectTransform hookImage;
    public float fishSpeed = 10f;
    public float hookSpeed = 300f;      // kecepatan naik kail saat tombol ditekan
    public float hookFallSpeed = 100f;  // kecepatan turun kail saat tombol dilepas
    public float progressDecreaseRate = 0.5f;
    public Slider progressBar;

    private bool isPlaying = false;
    private float progress = 0f;

    private float fishTargetY;
    private float fishMinY;
    private float fishMaxY;

    void Start()
    {
        fishMinY = greenBG.anchoredPosition.y - 50f;  // batas bawah gerak bg ijo
        fishMaxY = greenBG.anchoredPosition.y + 50f;  // batas atas gerak bg ijo
        ResetMiniGame();
    }

    public void StartMiniGame()
    {
        isPlaying = true;
        SetNewFishTarget();
    }

    void Update()
    {
        if (!isPlaying) return;

        // Gerakkan si bg ijo-nya naik turun secara random
        greenBG.anchoredPosition = Vector2.Lerp(
            greenBG.anchoredPosition,
            new Vector2(greenBG.anchoredPosition.x, fishTargetY),
            Time.deltaTime * fishSpeed
        );

        if (Mathf.Abs(greenBG.anchoredPosition.y - fishTargetY) < 2f)
        {
            SetNewFishTarget();
        }

        float input = 0f;
        if (Input.GetMouseButton(0))
        {
            input = hookSpeed;
        }
        else
        {
            input = -hookFallSpeed * Time.deltaTime;
        }

        // Gerakkan kail
        hookImage.anchoredPosition += new Vector2(0, input);
        hookImage.anchoredPosition = new Vector2(
            hookImage.anchoredPosition.x,
            Mathf.Clamp(hookImage.anchoredPosition.y, fishMinY, fishMaxY)
        );

        // Cek apakah kail sejajar dengan bg ijo
        if (Mathf.Abs(hookImage.anchoredPosition.y - greenBG.anchoredPosition.y) < 15f)
        {
            progress += Time.deltaTime;
        }
        else
        {
            progress -= progressDecreaseRate * Time.deltaTime;
        }

        progress = Mathf.Clamp(progress, 0f, 1f);
        progressBar.value = progress;

        if (progress >= 1f)
        {
            Debug.Log("Fish Caught!");
            FinishMiniGame(true);
        }
    }

    void SetNewFishTarget()
    {
        fishTargetY = Random.Range(fishMinY, fishMaxY);
    }

    void FinishMiniGame(bool success)
    {
        isPlaying = false;

        if (success)
        {
            Debug.Log("You caught a fish!");
            FindObjectOfType<Inventory>().Add(Inventory.instance.allItems.Find(i => i.name == "FISH"), 1);
        }
        else
        {
            Debug.Log("The fish got away...");
        }

        FindObjectOfType<FishingInteraction>().StopFishing();
        FindObjectOfType<FishingSystem>().EndFishing();
        ResetMiniGame();
    }

    void ResetMiniGame()
    {
        progressBar.value = 0;
        progress = 0f;
        greenBG.anchoredPosition = new Vector2(greenBG.anchoredPosition.x, (fishMinY + fishMaxY) / 2);
        hookImage.anchoredPosition = new Vector2(hookImage.anchoredPosition.x, (fishMinY + fishMaxY) / 2);
    }
}
