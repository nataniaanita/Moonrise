using UnityEngine;
using System.Text;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;

    public GameObject dropPrefab;
    public Transform playerTransform;
    public PlayerStats playerStats;
    public Enemy enemy;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void SpawnDrop(DropItemData dropData, Vector3 dropPosition, bool isCheatDrop = false)
    {
        if (dropData == null)
        {
            Debug.LogError("Drop data is null!");
            return;
        }

        if (dropData.isExperience)
        {
            int expGained = (150 * enemy.level / 2);
            playerStats.GainExperience(expGained);
            Debug.Log($"Player gained {expGained} XP!");
            return;
        }

        int dropCount;
        if (isCheatDrop)
        {
            dropCount = 20;
        }
        else
        {
            dropCount = Random.Range(0, 4);
        }

        for (int i = 0; i < dropCount; i++)
        {
            Vector3 spawnOffset = new Vector3(Random.Range(1.5f, 2.5f), 1f, Random.Range(1.5f, 2.5f));
            GameObject drop = Instantiate(dropPrefab, dropPosition + spawnOffset, Quaternion.identity);

            DropItem dropItem = drop.GetComponent<DropItem>();
            if (dropItem != null)
            {
                dropItem.Initialize(playerTransform, dropData, playerStats);
            }
        }

        Debug.Log($"Spawned {dropCount} drops at {dropPosition}, Cheat Mode: {isCheatDrop}");
    }
}
