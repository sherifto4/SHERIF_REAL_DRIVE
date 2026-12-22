using UnityEngine;

public sealed class WeatherController : MonoBehaviour
{
    [Range(0f, 1f)] public float rainIntensity;
    public VehicleController[] vehicles;
    public Light sun;
    public Material wetRoadMaterial;
    public float dryGrip = 1f;
    public float heavyRainGrip = 0.68f;

    void Update()
    {
        bool wet = rainIntensity > 0.05f;
        if (vehicles == null) return;
        foreach (var v in vehicles)
            if (v) v.wetRoad = wet;
        if (wetRoadMaterial && wetRoadMaterial.HasProperty("_Smoothness"))
            wetRoadMaterial.SetFloat("_Smoothness", Mathf.Lerp(0.25f, 0.85f, rainIntensity));
    }
}
