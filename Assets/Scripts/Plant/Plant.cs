using UnityEngine;
using System.Collections;

public class Plant : MonoBehaviour
{
    public string plantName;
    public int totalPhases;
    public float growthTime;
    public GameObject[] phasePrefabs;

    private int currentPhase = 0;
    private float phaseDuration;
    public bool isMature = false;
    public bool isPlanted = false;
    private GameObject currentPlantModel;

    public GameObject seedPrefab;
    private GameObject currentSeed;

    public void PlantSeed()
    {
        if (isPlanted) return;

        isPlanted = true;
        phaseDuration = growthTime / totalPhases;

        if (seedPrefab != null)
        {
            currentSeed = Instantiate(seedPrefab, transform.position, Quaternion.identity, transform);
        }

        StartCoroutine(GrowPlant());
    }

    IEnumerator GrowPlant()
    {
        yield return new WaitForSeconds(2f);
        if (currentSeed != null)
        {
            Destroy(currentSeed);
        }

        for (int i = 0; i < totalPhases; i++)
        {
            yield return new WaitForSeconds(phaseDuration);
            UpdatePlantPhase();
        }
        isMature = true;
    }

    void UpdatePlantPhase()
    {
        if (currentPlantModel != null)
        {
            Destroy(currentPlantModel);
        }
        if (currentPhase < phasePrefabs.Length)
        {
            currentPlantModel = Instantiate(phasePrefabs[currentPhase], transform.position, Quaternion.identity, transform);
        }
        currentPhase++;
    }

    public void DestroyPlant()
    {
        Destroy(gameObject);
    }

    public void CollectPlant()
    {
        if (!isMature) return;

        Debug.Log($"Player collected {plantName}");
        Destroy(gameObject);
    }

    public bool IsMature()
    {
        return isMature;
    }

    public bool IsPlanted()
    {
        return isPlanted;
    }
}
