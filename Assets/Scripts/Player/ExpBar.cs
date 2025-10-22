using UnityEngine;
using UnityEngine.UI;

public class ExpBar : MonoBehaviour
{
    public Slider expSlider;
    private PlayerStats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
    }

    public void UpdateExpBar()
    {
        if (playerStats != null)
        {
            expSlider.maxValue = playerStats.maxExperience;
            expSlider.value = playerStats.experience; // awalnya 0
        }
    }
}
