using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform[] spawnPoints;
    public float spawnInterval = 10f;
    public float spawnChance = 0.14f;

    private void Start()
    {
        StartCoroutine(SpawnZombies());
    }

    private IEnumerator SpawnZombies()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (TimeChanger.Instance != null && TimeChanger.Instance.IsNight)
            {
                float roll = Random.value;
                if (roll < spawnChance)
                {
                    SpawnZombie();
                }
            }
        }
    }

    private void SpawnZombie()
    {
        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points assigned for zombies!");
            return;
        }

        Transform spawnLocation = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject newZombie = Instantiate(zombiePrefab, spawnLocation.position, Quaternion.identity);

        if (newZombie.TryGetComponent(out NavMeshAgent agent))
        {
            agent.enabled = true;
        }

        // Debug.Log(" Zombie spawned at " + spawnLocation.position);
    }
}
