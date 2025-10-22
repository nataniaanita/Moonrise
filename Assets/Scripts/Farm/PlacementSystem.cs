using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    [SerializeField] private FarmArea farmArea;
    [SerializeField] private GameObject mouseIndicator;
    [SerializeField] private GridInputManager inputManager;
    [SerializeField] private Grid grid;
    [SerializeField] private FenceDatabase database;
    [SerializeField] private LayerMask placementLayermask;
    private int selectedObjectIndex = -1;

    private GridData floorData, furnitureData;
    private List<GameObject> placedGameObjects = new();
    private GameObject currentIndicator;

    void Start()
    {
        StopPlacement();
        floorData = new GridData();
        furnitureData = new();
    }

    void Update()
    {
        if (selectedObjectIndex < 0) return;

        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
        if (!placementValidity)
        {
            Debug.Log("Placement is not valid!");
        }

        Debug.Log($"Mouse Position: {mousePosition}, Grid Position: {gridPosition}");
        if (currentIndicator != null)
        {
            Destroy(currentIndicator);
        }
        currentIndicator = Instantiate(database.fenceData[selectedObjectIndex].prefab);
        currentIndicator.transform.position = mouseIndicator.transform.position;

        mouseIndicator.transform.position = mousePosition;
    }

    public void StopPlacement()
    {
        selectedObjectIndex = -1;

        if (currentIndicator != null)
        {
            Destroy(currentIndicator);
            currentIndicator = null;
        }

        inputManager.OnClicked -= PlaceStructure;
        inputManager.OnExit -= StopPlacement;
    }

    public void StartPlacement(int id)
    {
        Debug.Log($"Start placement with id: {id}");
        StopPlacement();

        selectedObjectIndex = FindIndex(id);

        if (selectedObjectIndex < 0)
        {
            Debug.LogError($"No id found {id}");
            return;
        }

        inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    private int FindIndex(int searchedId)
    {
        for (int i = 0; i < database.fenceData.Count; i++)
        {
            if (database.fenceData[i].id == searchedId)
            {
                return i;
            }
        }
        return -1;
    }

    private void PlaceStructure()
    {
        if (inputManager.IsPointerOverUI())
        {
            return;
        }

        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);
        if (!placementValidity)
        {
            Debug.Log("Placement failed: Not in farm area");
            return;
        }

        Ray ray = new Ray(mousePosition + Vector3.up * 10f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 20f, placementLayermask))
        {
            mousePosition.y = hit.point.y;
        }

        Vector3 finalPosition = grid.CellToWorld(gridPosition);
        finalPosition.y = mousePosition.y;

        GameObject newObject = Instantiate(database.fenceData[selectedObjectIndex].prefab);
        newObject.transform.position = grid.CellToWorld(gridPosition);
        placedGameObjects.Add(newObject);

        GridData selectedData;
        if (database.fenceData[selectedObjectIndex].id == 0)
        {
            selectedData = floorData;
        }
        else
        {
            selectedData = furnitureData;
        }

        selectedData.AddObjectAt(gridPosition, database.fenceData[selectedObjectIndex].size,
        database.fenceData[selectedObjectIndex].id,
        placedGameObjects.Count - 1);

        Debug.Log($"Grid placed at {gridPosition}");
    }

    private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    {
        GridData selectedData = furnitureData;
        bool isDirt = selectedObjectIndex == 4;

        bool canPlace = selectedData.CanPlaceObjectAt(gridPosition, database.fenceData[selectedObjectIndex].size, isDirt);

        if (!isDirt)
        {
            List<Vector3Int> occupiedPositions = selectedData.CalculatePositions(gridPosition, database.fenceData[selectedObjectIndex].size);

            foreach (Vector3Int pos in occupiedPositions)
            {
                if (!selectedData.CanPlaceObjectAt(pos, database.fenceData[selectedObjectIndex].size, false))
                {
                    Debug.Log("Cannot place farm here, space is occupied.");
                    return false;
                }
            }
        }

        return canPlace;
    }


}
