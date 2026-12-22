# First playable greybox — setup and limitations

This branch adds `DriveTestBootstrap.cs`. When a Unity scene enters Play mode, it creates a temporary straight test road, a primitive rear-wheel-drive car, four raycast wheel units, a follow camera, directional lighting, and keyboard/on-screen hold controls.

## Try it
1. Open the project in Unity 6.0.32f1 or a compatible Unity 6 release.
2. Let Package Manager resolve packages.
3. Use the Unity menu `SHERIF REAL DRIVE > Create Main Test Scene`. This creates `Assets/Scenes/Main.unity` and adds it to Build Settings.
4. Press Play. The bootstrap creates the test environment automatically.
5. On desktop: W/Up accelerates, S/Down brakes, A/D or arrows steer, Space handbrake. On a touch device use the on-screen controls.
6. Stop Play mode to remove the generated test objects.

## Important
- This is a greybox integration test, not the final exterior/interior vehicle asset.
- Vehicle parameters remain estimates and are not calibrated against a named production car.
- The existing tire model is a simplified friction-ellipse model, not a validated Pacejka tire model.
- Do not treat the first test as proof of realistic handling. Record acceleration, braking distance, cornering and suspension behavior, then calibrate against measured specifications.
- No Android APK has been built or device-tested by this commit.
