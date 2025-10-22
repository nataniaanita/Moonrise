using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PortalTrigger : MonoBehaviour
{
    public GameObject confirmationPanel;
    public TextMeshProUGUI portalTitleText;
    public string portalTitle;
    public string targetScene = "Dungeon";

    private bool isPlayerInPortal = false;

    void Start()
    {
        confirmationPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInPortal = true;
            confirmationPanel.SetActive(true);
            portalTitleText.text = portalTitle;
            Time.timeScale = 0;
            other.GetComponent<Player>().enabled = false;
        }
    }

    public void ConfirmEnter()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(targetScene);
    }

    public void CancelEnter()
    {
        Time.timeScale = 1;
        confirmationPanel.SetActive(false);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player)
        {
            player.GetComponent<Player>().enabled = true;
        }
    }
}
