using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Terrain terrain;
    [SerializeField] private CinemachineFreeLook cinemachineCamera;

    private GameObject spawnedPlayer;

    void Start()
    {
        SpawnAtCenter();
    }

    void SpawnAtCenter()
    {
        GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null)
        {
            Destroy(existingPlayer);
        }

        TerrainData terrainData = terrain.terrainData;
        float terrainCenterX = terrain.transform.position.x + terrainData.size.x / 2;
        float terrainCenterZ = terrain.transform.position.z + terrainData.size.z / 2;

        float terrainHeight = terrain.SampleHeight(new Vector3(terrainCenterX, 0, terrainCenterZ)) + terrain.transform.position.y;

        Vector3 spawnPosition = new Vector3(terrainCenterX, terrainHeight + 1f, terrainCenterZ);
        if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, 10f))
        {
            spawnPosition.y = hit.point.y;
        }
        spawnedPlayer = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);

        Transform lookAtTarget = spawnedPlayer.transform.Find("LookAt");
        if (lookAtTarget == null)
        {
            Debug.LogError("LookAt object not found inside Player!");
            return;
        }

        cinemachineCamera.Follow = spawnedPlayer.transform;
        cinemachineCamera.LookAt = lookAtTarget;

        Rigidbody rb = spawnedPlayer.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
        }
    }
}