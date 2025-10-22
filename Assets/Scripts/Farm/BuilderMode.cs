using Cinemachine;
using UnityEngine;
using System.Collections;

public class BuilderMode : MonoBehaviour
{
    public static BuilderMode instance;

    public CinemachineVirtualCamera builderCamera;
    public GameObject builderUI;
    public GameObject player;
    public MonoBehaviour playerScript;

    private Vector3 savedPlayerPosition;
    private Vector3 savedCameraPosition;
    private bool isBuildingMode = false;

    public float cameraHeight = 15f;
    [SerializeField] private float moveSpeed = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleBuildingMode();
        }

        if (isBuildingMode)
        {
            MoveBuildingCamera();
            HandleZoom();
        }
    }

    void ToggleBuildingMode()
    {
        isBuildingMode = !isBuildingMode;

        if (isBuildingMode)
        {
            player.SetActive(false);
            builderCamera.Priority = 30;
            builderUI.SetActive(true);

            Vector3 playerPosition = player.transform.position;
            builderCamera.transform.position = new Vector3(playerPosition.x, cameraHeight, playerPosition.z);
        }
        else
        {
            player.SetActive(true);
            builderCamera.Priority = 0;
            builderUI.SetActive(false);
        }
    }

    void MoveBuildingCamera()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(horizontal, 0, vertical) * moveSpeed * Time.deltaTime;
        Vector3 newPos = builderCamera.transform.position + move;

        RaycastHit hit;
        if (!Physics.Raycast(builderCamera.transform.position, move.normalized, out hit, move.magnitude + 0.5f))
        {
            builderCamera.transform.position = newPos;
        }
        else
        {
            Debug.Log("Building Camera mencapai batas: " + hit.collider.gameObject.name);
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            float newHeight = builderCamera.transform.position.y - (scroll * 10f);
            newHeight = Mathf.Clamp(newHeight, 5f, 50f);

            builderCamera.transform.position = new Vector3(
                builderCamera.transform.position.x,
                newHeight,
                builderCamera.transform.position.z
            );
        }
    }

}
