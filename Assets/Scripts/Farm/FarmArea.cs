using UnityEngine;
using System.Collections.Generic;

public class FarmArea : MonoBehaviour
{
    private List<Collider> farmColliders = new List<Collider>();

    void OnTriggerEnter(Collider other)
    {
        if (!farmColliders.Contains(other))
        {
            farmColliders.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (farmColliders.Contains(other))
        {
            farmColliders.Remove(other);
        }
    }

    public bool IsInsideFarmArea(Vector3 position)
    {
        foreach (Collider col in farmColliders)
        {
            if (col.bounds.Contains(position))
            {
                return true;
            }
        }
        return false;
    }
}
