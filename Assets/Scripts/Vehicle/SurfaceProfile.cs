using UnityEngine;

[CreateAssetMenu(menuName = "SHERIF REAL DRIVE/Surface Profile")]
public sealed class SurfaceProfile : ScriptableObject
{
    [Min(0.05f)] public float longitudinalGrip = 1.0f;
    [Min(0.05f)] public float lateralGrip = 1.0f;
    [Min(0.05f)] public float rollingResistance = 0.015f;
    [Min(0f)] public float wetGripMultiplier = 0.78f;

    public float Grip(bool wet, bool lateral)
    {
        float baseGrip = lateral ? lateralGrip : longitudinalGrip;
        return baseGrip * (wet ? wetGripMultiplier : 1f);
    }
}
