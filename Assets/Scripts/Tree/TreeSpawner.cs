using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeSpawner : MonoBehaviour
{
    public Terrain terrain;
    public GameObject treePrefab;
    public int treeCount = 20;
    public int greeneryTextureIndex = 0;

    public PlayerInventory playerInventory;
    public PlayerInteraction playerInteraction;
    public Player player;

    void Start()
    {
        //     playerInventory = FindObjectOfType<PlayerInventory>();
        //     playerInteraction = FindObjectOfType<PlayerInteraction>();
        //     player = FindObjectOfType<Player>();

        SpawnTrees();
    }

    void SpawnTrees()
    {
        TerrainData terrainData = terrain.terrainData;

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 randomPosition = GetRandomPosition(terrainData);

            if (randomPosition != Vector3.zero)
            {
                GameObject newTree = Instantiate(treePrefab, randomPosition, Quaternion.Euler(-90, 0, 0));

                TreeCutting treeCutting = newTree.GetComponent<TreeCutting>();
                if (treeCutting != null)
                {
                    treeCutting.Initialize(playerInventory, playerInteraction, player);
                }
            }
        }
    }

    Vector3 GetRandomPosition(TerrainData terrainData)
    {
        int maxAttempts = 10;
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            float x = Random.Range(0f, 1f);
            float z = Random.Range(0f, 1f);
            int terrainX = Mathf.FloorToInt(x * terrainData.alphamapWidth);
            int terrainZ = Mathf.FloorToInt(z * terrainData.alphamapHeight);

            if (IsGreenery(terrainX, terrainZ, terrainData))
            {
                float worldX = x * terrainData.size.x + terrain.transform.position.x;
                float worldZ = z * terrainData.size.z + terrain.transform.position.z;
                float worldY = terrain.SampleHeight(new Vector3(worldX, 0, worldZ)) + terrain.transform.position.y;

                return new Vector3(worldX, worldY, worldZ);
            }
        }

        return Vector3.zero;
    }

    bool IsGreenery(int x, int z, TerrainData terrainData)
    {
        float[,,] alphaMap = terrainData.GetAlphamaps(x, z, 1, 1);
        return alphaMap[0, 0, greeneryTextureIndex] > 0.5f;
    }
}
