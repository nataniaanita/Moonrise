using UnityEngine;

public class PlantManager : MonoBehaviour
{
    public GameObject[] plantPrefabs;
    public Transform[] plantSpots;

    public void PlantSeed(int plantIndex, Transform spot)
    {
        if (spot.childCount == 0)
        {
            Instantiate(plantPrefabs[plantIndex], spot.position, Quaternion.identity, spot);
        }
        else
        {
            Debug.Log("Spot sudah terisi!");
        }
    }
}
