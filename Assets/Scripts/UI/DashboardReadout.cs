using UnityEngine;
using UnityEngine.UI;

public sealed class DashboardReadout : MonoBehaviour
{
    public VehicleController vehicle;
    public Text speedText;
    public Text gearText;
    public Text rpmText;
    public Text distanceText;

    void Update()
    {
        if (!vehicle) return;
        if (speedText) speedText.text = Mathf.RoundToInt(vehicle.SpeedKmh).ToString();
        if (gearText) gearText.text = vehicle.Gear.ToString();
        if (rpmText) rpmText.text = Mathf.RoundToInt(vehicle.EngineRpm).ToString("N0") + " RPM";
        if (distanceText) distanceText.text = vehicle.DistanceMeters.ToString("N0") + " m";
    }
}
