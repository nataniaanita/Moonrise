using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    private bool isInsideRoom = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hallway") || other.CompareTag("Room"))
        {
            isInsideRoom = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hallway") || other.CompareTag("Room"))
        {
            isInsideRoom = false;
        }
    }

    public bool IsInsideRoom()
    {
        return isInsideRoom;
    }
}
