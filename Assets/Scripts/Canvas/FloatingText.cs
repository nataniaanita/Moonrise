using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 1f;
    public float fadeSpeed = 1f;

    public TextMeshPro text;
    private Color startColor;

    void Start()
    {
        // text = GetComponent<TextMeshPro>();
        startColor = text.color;
        Destroy(gameObject, 1f);
    }

    void Update()
    {
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        text.color = new Color(startColor.r, startColor.g, startColor.b, text.color.a - (fadeSpeed * Time.deltaTime));
    }
}
