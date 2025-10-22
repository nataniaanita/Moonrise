using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public PlayerStats playerStats;

    void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = playerStats.maxHealth;
        healthSlider.value = playerStats.currentHealth;
    }

    public void UpdateHealthBar()
    {

        healthSlider.value = playerStats.currentHealth;

    }

    public void UpdateMaxHealth()
    {

        healthSlider.maxValue = playerStats.maxHealth;
        healthSlider.value = playerStats.currentHealth;

    }
}