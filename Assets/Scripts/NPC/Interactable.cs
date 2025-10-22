using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Interactable : MonoBehaviour
{
    public float radius = 3f;
    public Transform interactionTransform;
    public GameObject interactPanel;
    public TextMeshProUGUI interactText;
    public string interactionMessage = "Press F to Interact";

    public virtual void Interact()
    {
        Debug.Log("Interacting with " + transform.name);
    }
}
