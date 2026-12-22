using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Connect UI pointer-down/up events to these public methods.</summary>
public sealed class MobileDriveInput : MonoBehaviour
{
    public VehicleController vehicle;
    [Range(0.1f, 1f)] public float steeringSensitivity = 0.8f;
    private bool left, right, throttle, brake, handbrake;

    void Update()
    {
        float steer = (right ? 1f : 0f) - (left ? 1f : 0f);
#if UNITY_EDITOR || UNITY_STANDALONE
        steer += Input.GetAxisRaw("Horizontal");
        throttle |= Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        brake |= Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        handbrake |= Input.GetKey(KeyCode.Space);
#endif
        if (vehicle)
        {
            vehicle.Input = new VehicleInput {
                steering = Mathf.Clamp(steer, -1f, 1f) * steeringSensitivity,
                throttle = throttle ? 1f : 0f,
                brake = brake ? 1f : 0f,
                handbrake = handbrake ? 1f : 0f
            };
        }
        throttle = brake = handbrake = false;
    }

    public void LeftDown() => left = true;
    public void LeftUp() => left = false;
    public void RightDown() => right = true;
    public void RightUp() => right = false;
    public void ThrottleDown() => throttle = true;
    public void ThrottleUp() => throttle = false;
    public void BrakeDown() => brake = true;
    public void BrakeUp() => brake = false;
    public void HandbrakeDown() => handbrake = true;
    public void HandbrakeUp() => handbrake = false;
}
