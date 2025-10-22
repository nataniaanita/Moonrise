using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeChanger : MonoBehaviour
{
    [SerializeField] private Material daySkybox;
    [SerializeField] private Material nightSkybox;
    [SerializeField] private Light directionalLight;

    private float elapsedTime = 0f;
    private float timeScale = 0.2f;
    private float dayNightCycleDuration = 100f;
    private static readonly int Rotation = Shader.PropertyToID("_Rotation");
    private static readonly int Exposure = Shader.PropertyToID("_Exposure");

    private bool isDay = true;
    private float transitionDuration = 10f;
    private float transitionTimer = 0f;
    private bool isTransitioning = false;

    public static TimeChanger Instance { get; private set; }

    public bool IsNight => !isDay;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        RenderSettings.skybox = daySkybox;
        RenderSettings.skybox.SetFloat(Exposure, 1f);
        RenderSettings.ambientLight = Color.white;

        if (directionalLight != null)
        {
            directionalLight.intensity = 1f;
        }
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        float timeRatio = (elapsedTime % dayNightCycleDuration) / dayNightCycleDuration;

        if (timeRatio >= 0.5f && isDay)
        {
            StartTransition(false);
        }
        else if (timeRatio < 0.5f && !isDay)
        {
            StartTransition(true);
        }

        RenderSettings.skybox.SetFloat(Rotation, elapsedTime * timeScale);

        if (isTransitioning)
        {
            transitionTimer += Time.deltaTime;
            float t = Mathf.Clamp01(transitionTimer / transitionDuration);

            float dayExposure = 1f;
            float nightExposure = 0.4f;
            float exposureValue = Mathf.Lerp(isDay ? dayExposure : nightExposure, isDay ? nightExposure : dayExposure, t);
            RenderSettings.skybox.SetFloat(Exposure, exposureValue);

            if (directionalLight != null)
            {
                float dayIntensity = 1f;
                float nightIntensity = 0.3f;
                directionalLight.intensity = Mathf.Lerp(isDay ? dayIntensity : nightIntensity, isDay ? nightIntensity : dayIntensity, t);

                Color dayColor = Color.white;
                Color nightColor = new Color(0.3f, 0.3f, 0.6f);
                directionalLight.color = Color.Lerp(isDay ? dayColor : nightColor, isDay ? nightColor : dayColor, t);
            }

            Color dayAmbient = Color.white;
            Color nightAmbient = new Color(0.1f, 0.1f, 0.2f);
            RenderSettings.ambientLight = Color.Lerp(isDay ? dayAmbient : nightAmbient, isDay ? nightAmbient : dayAmbient, t);

            if (t >= 1f)
            {
                isTransitioning = false;
                isDay = !isDay;
                RenderSettings.skybox = isDay ? daySkybox : nightSkybox;
                DynamicGI.UpdateEnvironment();
            }
        }
    }

    void StartTransition(bool toDay)
    {
        if (!isTransitioning)
        {
            isTransitioning = true;
            transitionTimer = 0f;
        }
    }
}
