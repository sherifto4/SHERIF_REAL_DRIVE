using UnityEngine;

[System.Serializable]
public struct VehicleInput
{
    [Range(-1f, 1f)] public float steering;
    [Range(0f, 1f)] public float throttle;
    [Range(0f, 1f)] public float brake;
    [Range(0f, 1f)] public float handbrake;
}
