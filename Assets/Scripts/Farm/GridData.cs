using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GridData : MonoBehaviour
{
    Dictionary<Vector3Int, PlacementData> placedObjects = new();
    private List<Vector3Int> fencePositions = new();

    public void AddObjectAt(Vector3Int gridPosition, Vector2Int objectSize, int id, int placedObjectIndex)
    {
        List<Vector3Int> positionToOccupy = CalculatePositions(gridPosition, objectSize);
        PlacementData data = new PlacementData(positionToOccupy, id, placedObjectIndex);

        foreach (var pos in positionToOccupy)
        {
            if (placedObjects.ContainsKey(pos))
            {
                throw new System.Exception($"Dictionary already contains this cell pos {pos}");
            }
            placedObjects[pos] = data;
        }
    }

    public void AddFenceAt(Vector3Int gridPosition, Vector2Int objectSize)
    {
        List<Vector3Int> positions = CalculatePositions(gridPosition, objectSize);

        foreach (var pos in positions)
        {
            // Only add to fencePositions if it's part of the outer border
            if (IsFenceBorder(pos, gridPosition, objectSize))
            {
                fencePositions.Add(pos);
                Debug.Log($"Added fence position: {pos}");
            }
        }
    }

    private bool IsFenceBorder(Vector3Int pos, Vector3Int startPos, Vector2Int size)
    {
        return (pos.x == startPos.x || pos.x == startPos.x + size.x - 1 || pos.z == startPos.z || pos.z == startPos.z + size.y - 1);
    }

    public List<Vector3Int> CalculatePositions(Vector3Int gridPosition, Vector2Int objectSize)
    {
        List<Vector3Int> returnVal = new();

        gridPosition.y = 0;

        for (int x = 0; x < objectSize.x; x++)
        {
            for (int y = 0; y < objectSize.y; y++)
            {
                returnVal.Add(gridPosition + new Vector3Int(x, 0, y));
            }
        }
        return returnVal;
    }

    public bool CanPlaceObjectAt(Vector3Int gridPosition, Vector2Int objectSize, bool isDirt)
    {
        List<Vector3Int> positionToOccupy = CalculatePositions(gridPosition, objectSize);

        // if (isDirt) {
        //     List<Vector3Int> dirtPossiblePosition;
        //    foreach(var fencePos in fencePositions){
        //         dirtPossiblePosition.Add(CalculatePositions(fencePos, objectSize));
        //         if(dirtPossiblePosition.Contains(gridPosition)){
        //             return true;
        //         }
        //    }
        // }

        foreach (var pos in positionToOccupy)
        {
            if (placedObjects.ContainsKey(pos))
            {
                return false;
            }
        }

        return true;
    }

}

public class PlacementData
{
    public List<Vector3Int> occupiedPositions;
    private int _id;
    public int id
    {
        get { return _id; }
        private set { _id = value; }
    }

    public int _placedObjectIndex;
    public int placedObjectIndex
    {
        get { return _id; }
        private set { _id = value; }
    }

    public PlacementData(List<Vector3Int> occupiedPositions, int id, int placedObjectIndex)
    {
        this.occupiedPositions = occupiedPositions;
        this.id = id;
        this.placedObjectIndex = placedObjectIndex;
    }
}