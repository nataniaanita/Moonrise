using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwipMenu : MonoBehaviour
{
    public Scrollbar scrollBar; // Pastikan ini di-drag ke inspector
    private float scrollPos = 0;
    private float[] pos;
    private bool isDragging = false;

    void Start()
    {
        pos = new float[transform.childCount];
        float distance = 1f / (pos.Length - 1);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }
    }

    void Update()
    {
        if (Input.GetMouseButton(0)) // Saat user sedang scroll
        {
            scrollPos = scrollBar.value;
            isDragging = true;
        }
        else if (isDragging) // Saat user melepas scroll
        {
            isDragging = false;

            // Cari posisi terdekat
            float closestPos = pos[0];
            float minDistance = Mathf.Abs(scrollPos - pos[0]);

            for (int i = 1; i < pos.Length; i++)
            {
                float distance = Mathf.Abs(scrollPos - pos[i]);
                if (distance < minDistance)
                {
                    closestPos = pos[i];
                    minDistance = distance;
                }
            }

            // Scroll ke posisi terdekat
            StartCoroutine(SmoothScroll(closestPos));
        }

        // Scaling efek pada item
        for (int i = 0; i < pos.Length; i++)
        {
            if (Mathf.Abs(scrollPos - pos[i]) < (1f / (pos.Length - 1) / 2))
            {
                transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1f, 1f), 0.1f);
                for (int j = 0; j < pos.Length; j++)
                {
                    if (j != i)
                    {
                        transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                    }
                }
            }
        }
    }

    IEnumerator SmoothScroll(float targetPos)
    {
        float duration = 0.2f;
        float elapsedTime = 0f;
        float startValue = scrollBar.value;

        while (elapsedTime < duration)
        {
            scrollBar.value = Mathf.Lerp(startValue, targetPos, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        scrollBar.value = targetPos;
    }
}
