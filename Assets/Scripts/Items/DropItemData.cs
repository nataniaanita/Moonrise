using UnityEngine;

[CreateAssetMenu(fileName = "New Drop Item", menuName = "Drop System/Drop Item")]
public class DropItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;
    public int minDropAmount;
    public int maxDropAmount;
    public bool isExperience;
}
