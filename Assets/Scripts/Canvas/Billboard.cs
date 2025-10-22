using UnityEngine;
using Cinemachine; // Import Cinemachine namespace

public class Billboard : MonoBehaviour
{
    private Transform cam;

    private void Start()
    {
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
        }
        else
        {
            CinemachineFreeLook freeLookCam = FindObjectOfType<CinemachineFreeLook>();
            if (freeLookCam != null)
            {
                cam = freeLookCam.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (cam != null)
        {
            transform.LookAt(transform.position + cam.forward);
        }
    }
}
