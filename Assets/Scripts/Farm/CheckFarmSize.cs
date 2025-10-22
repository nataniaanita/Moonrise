using UnityEngine;

public class CheckFarmSize : MonoBehaviour
{
    void Start()
    {
        MeshRenderer renderer = GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            Vector3 size = renderer.bounds.size;
            Debug.Log($"Farm Size (X,Z): {Mathf.RoundToInt(size.x)}, {Mathf.RoundToInt(size.z)}");
        }
        else
        {
            Debug.LogWarning("MeshRenderer not found! Trying BoxCollider...");
            BoxCollider collider = GetComponent<BoxCollider>();
            if (collider != null)
            {
                Vector3 size = collider.bounds.size;
                Debug.Log($"Farm Size (X,Z): {Mathf.RoundToInt(size.x)}, {Mathf.RoundToInt(size.z)}");
            }
            else
            {
                Debug.LogError("No valid MeshRenderer or BoxCollider found on this farm prefab!");
            }
        }
    }
}
