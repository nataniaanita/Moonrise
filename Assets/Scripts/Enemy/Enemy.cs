using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Enemy : MonoBehaviour
{
    public int HP = 100;
    public int level = 1;
    public Slider healthBar;
    public TextMeshProUGUI levelText;
    public Animator animator;

    private Transform mainCamera;
    private PlayerStats playerStats;

    public DropItemData experienceDrop;

    void Start()
    {
        mainCamera = Camera.main.transform;
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();

        AssignZombieLevel();
        UpdateLevelUI();
    }

    void Update()
    {
        healthBar.value = HP;

        if (healthBar != null)
        {
            healthBar.transform.LookAt(healthBar.transform.position + mainCamera.forward);
        }
        if (levelText != null)
        {
            levelText.transform.LookAt(levelText.transform.position + mainCamera.forward);
        }
    }

    void AssignZombieLevel()
    {
        int worldLevel = WorldManager.Instance.GetWorldLevel();

        switch (worldLevel)
        {
            case 1:
                level = Random.Range(1, 21);
                break;
            case 2:
                level = Random.Range(21, 46);
                break;
            case 3:
                level = Random.Range(46, 71);
                break;
            case 4:
                level = Random.Range(71, 91);
                break;
            default:
                level = 1;
                break;
        }
    }

    void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = "LVL. " + level;
        }

        if (playerStats != null)
        {
            if (level <= playerStats.playerLevel)
            {
                levelText.color = Color.green;
            }
            else if (level > playerStats.playerLevel && level <= playerStats.playerLevel + 5)
            {
                levelText.color = new Color(1f, 0.5f, 0f);
            }
            else
            {
                levelText.color = Color.red;
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        HP -= damageAmount;
        if (HP <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Damage");
        }
    }

    void Die()
    {
        animator.SetTrigger("Die");
        GetComponent<Collider>().enabled = false;

        if (DropManager.Instance != null && experienceDrop != null)
        {
            DropManager.Instance.SpawnDrop(experienceDrop, transform.position);
        }

        Destroy(gameObject, 2f);
    }
}
