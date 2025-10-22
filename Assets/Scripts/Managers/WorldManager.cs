using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance;
    public int worldLevel = 1;
    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public int GetWorldLevel()
    {
        return worldLevel;
    }
}
