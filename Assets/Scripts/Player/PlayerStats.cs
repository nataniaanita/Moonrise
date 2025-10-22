using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats instance;

    public int playerLevel = 1;
    public int gold = 100;
    public float experience = 0;
    public float maxExperience;
    public float maxHealth, currentHealth;
    public int worldLevel = 1;
    public Slider healthBar, expBar;
    public Animator anim;
    private bool isDead = false;
    public GameObject gameOverPanel;

    public TextMeshProUGUI experienceText, maxHealthText;
    public TextMeshProUGUI[] moneyTexts;
    public TextMeshProUGUI[] levelTexts;

    private HealthBar healthBarScript;
    private ExpBar expBarScript;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        healthBarScript = FindObjectOfType<HealthBar>();
        expBarScript = FindObjectOfType<ExpBar>();

        UpdateMaxValues();
        currentHealth = maxHealth;

        if (healthBar)
        {
            healthBar.minValue = 0;
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (gameOverPanel)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateUI();
    }

    public void GainExperience(float amount)
    {
        experience += amount;

        while (experience >= maxExperience)
        {
            experience -= maxExperience;
            LevelUp();
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        playerLevel++;
        UpdateMaxValues();
        currentHealth = maxHealth;

        UpdateUI();
    }

    private void UpdateMaxValues()
    {
        maxExperience = 1000 + (playerLevel * 200);
        maxHealth = Mathf.Floor(150 * Mathf.Pow(playerLevel, 1.5f) * worldLevel);

        if (healthBarScript)
        {
            healthBarScript.UpdateMaxHealth();
        }
    }

    public void AddMoney(int amount)
    {
        gold += amount;
        UpdateUI();
    }

    public void SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            UpdateUI();
        }
        else
        {
            CheatCodeManager.instance.ShowCheatNotification("Not enough gold!");
        }
    }

    private string FormatNumber(float value)
    {
        if (value >= 1_000_000_000) return (value / 1_000_000_000f).ToString("0.##") + "B";
        if (value >= 1_000_000) return (value / 1_000_000f).ToString("0.##") + "M";
        if (value >= 1_000) return (value / 1_000f).ToString("0.##") + "K";
        return value.ToString("0");
    }

    public void UpdateUI()
    {
        foreach (var moneyText in moneyTexts)
        {
            if (moneyText) moneyText.text = FormatNumber(gold);
        }

        foreach (var levelText in levelTexts)
        {
            if (levelText) levelText.text = "" + playerLevel;
        }

        if (experienceText)
            experienceText.text = FormatNumber(experience);
        if (maxHealthText)
            maxHealthText.text = FormatNumber(maxHealth);

        if (healthBarScript)
        {
            healthBarScript.UpdateHealthBar();
        }

        if (expBarScript)
        {
            expBarScript.UpdateExpBar();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        // Debug.Log($"💔 Player took {damage} damage! HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }

        UpdateUI();
    }


    void Die()
    {
        isDead = true;
        anim.SetTrigger("Die");
        GetComponent<Player>().enabled = false;

        StartCoroutine(ShowGameOverPanel());
    }

    IEnumerator ShowGameOverPanel()
    {
        yield return new WaitForSeconds(2f);

        if (gameOverPanel)
            gameOverPanel.SetActive(true);

        yield return new WaitForSeconds(3f);
        ResetGame();
    }

    void ResetGame()
    {
        playerLevel = 1;
        gold = 100;
        experience = 0;
        worldLevel = 1;
        UpdateMaxValues();
        currentHealth = maxHealth;
        isDead = false;

        SceneManager.LoadScene("MainMenu");
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateUI();
    }


}
