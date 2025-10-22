using UnityEngine;

public class PlantInteraction : MonoBehaviour
{
    private Plant plant;

    void Start()
    {
        plant = GetComponent<Plant>();
    }

    public void Interact()
    {
        if (plant.IsMature())
        {
            CollectPlant();
        }
        else
        {
            DestroyPlant();
        }
    }

    void CollectPlant()
    {
        Debug.Log($"Collected {plant.plantName}!");
        Destroy(plant.gameObject);
    }

    void DestroyPlant()
    {
        Debug.Log("Plant destroyed.");
        plant.DestroyPlant();
    }
}
