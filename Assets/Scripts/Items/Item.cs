using UnityEngine;

public enum ItemType
{
    Weapon,
    Resource
}

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    new public string name = "New Item";
    public Sprite icon = null;
    public bool isDefaultItem = false;
    public ItemType itemType;
    public int quantity = 0;
    public GameObject prefab;
    public virtual void Use()
    {
        Debug.Log("Using " + name);
    }


}
