using UnityEngine;
using Cinemachine;

public class CameraController : MonoBehaviour
{
    public CinemachineFreeLook freeLookCam;
    public CinemachineVirtualCamera frontCam;

    void Update()
    {
        if (UIManager.isUIOpen)
        {
            freeLookCam.Priority = 5;
            frontCam.Priority = 20;
        }
        else
        {
            freeLookCam.Priority = 20;
            frontCam.Priority = 5;
        }
    }
}
