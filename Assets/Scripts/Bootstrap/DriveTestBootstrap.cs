using UnityEngine;

/// <summary>
/// Creates a reproducible greybox driving test when an empty scene is played.
/// This is a development harness, not a final car model or calibrated simulator.
/// </summary>
public sealed class DriveTestBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartTestIfNeeded()
    {
        if (FindObjectOfType<DriveTestBootstrap>() != null) return;
        var root = new GameObject("SHERIF DRIVE TEST");
        root.AddComponent<DriveTestBootstrap>();
    }

    private void Start()
    {
        BuildEnvironment();
        BuildVehicle();
        BuildCamera();
        BuildLighting();
        gameObject.AddComponent<DriveTestHUD>();
    }

    private static Material Mat(string name, Color color, float metallic = 0f, float smoothness = 0.35f)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        var material = new Material(shader) { name = name, color = color };
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        return material;
    }

    private void BuildEnvironment()
    {
        var asphalt = Mat("Test Asphalt", new Color(.105f,.115f,.13f), .02f, .2f);
        var line = Mat("Road Markings", new Color(.88f,.86f,.72f));
        var grass = Mat("Test Ground", new Color(.19f,.25f,.17f));
        CreateCube("Ground", new Vector3(0,-.18f,120f), new Vector3(220f,.3f,320f), grass);
        CreateCube("Straight Test Road", new Vector3(0,-.015f,120f), new Vector3(12f,.12f,300f), asphalt);
        for (int z = -20; z < 270; z += 12)
            CreateCube("Center Dash", new Vector3(0,.052f,z), new Vector3(.12f,.025f,5f), line);
        CreateCube("Left Road Edge", new Vector3(-5.8f,.04f,120f), new Vector3(.12f,.04f,300f), line);
        CreateCube("Right Road Edge", new Vector3(5.8f,.04f,120f), new Vector3(.12f,.04f,300f), line);

        // Simple visible distance markers; replace with authored environment assets later.
        var markerMat = Mat("Distance Marker", new Color(.72f,.74f,.76f));
        for (int z = 0; z <= 240; z += 30)
        {
            CreateCube("Left Marker", new Vector3(-8f,.55f,z), new Vector3(.25f,1.1f,.25f), markerMat);
            CreateCube("Right Marker", new Vector3(8f,.55f,z), new Vector3(.25f,1.1f,.25f), markerMat);
        }
    }

    private void BuildVehicle()
    {
        var car = new GameObject("Test Vehicle - RWD");
        car.transform.position = new Vector3(0,.78f,0);
        var rb = car.AddComponent<Rigidbody>();
        rb.mass = 1450f;
        rb.drag = 0f;
        rb.angularDrag = .08f;
        var chassis = car.AddComponent<BoxCollider>();
        chassis.size = new Vector3(1.82f,.55f,4.15f);
        chassis.center = new Vector3(0,.08f,0);

        var bodyMat = Mat("Body - Deep Blue", new Color(.035f,.16f,.34f), .72f, .72f);
        var glassMat = Mat("Glass", new Color(.035f,.055f,.07f), .25f, .85f);
        var tireMat = Mat("Rubber", new Color(.018f,.02f,.023f), 0f, .25f);
        var rimMat = Mat("Alloy", new Color(.48f,.51f,.55f), .82f, .78f);
        var lampMat = Mat("Lamp", new Color(.8f,.84f,.9f), .1f, .9f);

        var shell = CreateCube("Body Shell", car.transform.position + new Vector3(0,.08f,0),
            new Vector3(1.82f,.55f,4.15f), bodyMat);
        shell.transform.SetParent(car.transform, true);
        Object.Destroy(shell.GetComponent<Collider>());
        var cabin = CreateCube("Cabin", car.transform.position + new Vector3(0,.52f,-.12f),
            new Vector3(1.48f,.62f,1.95f), glassMat);
        cabin.transform.SetParent(car.transform, true);
        Object.Destroy(cabin.GetComponent<Collider>());
        var hood = CreateCube("Bonnet", car.transform.position + new Vector3(0,.31f,1.25f),
            new Vector3(1.7f,.12f,1.1f), bodyMat);
        hood.transform.SetParent(car.transform, true);
        Object.Destroy(hood.GetComponent<Collider>());
        var roof = CreateCube("Roof", car.transform.position + new Vector3(0,.88f,-.12f),
            new Vector3(1.38f,.12f,1.25f), bodyMat);
        roof.transform.SetParent(car.transform, true);
        Object.Destroy(roof.GetComponent<Collider>());
        for (int side=-1; side<=1; side+=2)
        {
            var lamp=CreateCube("Headlamp", car.transform.position+new Vector3(side*.58f,.13f,2.09f),
                new Vector3(.42f,.12f,.035f),lampMat); lamp.transform.SetParent(car.transform,true); Object.Destroy(lamp.GetComponent<Collider>());
        }

        var controller = car.AddComponent<VehicleController>();
        controller.body = rb;
        controller.vehicleBody = car.transform;
        controller.massKg = 1450f;
        controller.wheelbaseM = 2.7f;
        controller.trackM = 1.56f;
        controller.frontWeightFraction = .54f;
        controller.wheels = new WheelUnit[4];

        Vector3[] positions = {
            new Vector3(-.91f,-.19f,1.28f), new Vector3(.91f,-.19f,1.28f),
            new Vector3(-.91f,-.19f,-1.28f), new Vector3(.91f,-.19f,-1.28f)
        };
        for (int i=0;i<4;i++)
        {
            var mount = new GameObject(i<2 ? "Front Wheel Mount" : "Rear Wheel Mount");
            mount.transform.SetParent(car.transform,false);
            mount.transform.localPosition=positions[i];
            var wheel=mount.AddComponent<WheelUnit>();
            wheel.drivenWheel = i>=2;
            wheel.wheelVisual = new GameObject("Wheel Visual Pivot").transform;
            wheel.wheelVisual.SetParent(mount.transform,false);
            var tire=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tire.name="Tire";
            tire.transform.SetParent(wheel.wheelVisual,false);
            tire.transform.localRotation=Quaternion.Euler(0,0,90);
            tire.transform.localScale=new Vector3(.64f,.115f,.64f);
            tire.GetComponent<Renderer>().sharedMaterial=tireMat;
            Object.Destroy(tire.GetComponent<Collider>());
            var rim=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rim.name="Alloy Wheel";
            rim.transform.SetParent(wheel.wheelVisual,false);
            rim.transform.localRotation=Quaternion.Euler(0,0,90);
            rim.transform.localScale=new Vector3(.38f,.12f,.38f);
            rim.GetComponent<Renderer>().sharedMaterial=rimMat;
            Object.Destroy(rim.GetComponent<Collider>());
            controller.wheels[i]=wheel;
        }
        var input = gameObject.AddComponent<DriveTestInput>();
        input.vehicle=controller;
    }

    private void BuildCamera()
    {
        var camObject = new GameObject("Driving Camera");
        camObject.tag = "MainCamera";
        var cam=camObject.AddComponent<Camera>();
        cam.fieldOfView=62f;
        camObject.AddComponent<AudioListener>();
        var follow=camObject.AddComponent<VehicleCamera>();
        var vehicle=GameObject.Find("Test Vehicle - RWD");
        follow.target=vehicle.transform;
        camObject.transform.position=new Vector3(0,4,-8);
    }

    private void BuildLighting()
    {
        var sunObject=new GameObject("Test Sun");
        sunObject.transform.rotation=Quaternion.Euler(48,-32,0);
        var sun=sunObject.AddComponent<Light>();
        sun.type=LightType.Directional;
        sun.intensity=1.15f;
        RenderSettings.ambientLight=new Color(.48f,.5f,.54f);
    }

    private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
    {
        var obj=GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name=name; obj.transform.position=position; obj.transform.localScale=scale;
        obj.GetComponent<Renderer>().sharedMaterial=material;
        return obj;
    }
}

/// <summary>Keyboard plus large on-screen hold controls for the first Android test.</summary>
public sealed class DriveTestInput : MonoBehaviour
{
    public VehicleController vehicle;
    private bool left,right,gas,brake,handbrake;

    private void Update()
    {
        if (!vehicle) return;
        float steer=(right?1f:0f)-(left?1f:0f);
#if ENABLE_LEGACY_INPUT_MANAGER
        steer += Input.GetAxisRaw("Horizontal");
        bool keyboardGas=Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow);
        bool keyboardBrake=Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow);
        bool keyboardHandbrake=Input.GetKey(KeyCode.Space);
#else
        bool keyboardGas=false, keyboardBrake=false, keyboardHandbrake=false;
#endif
        vehicle.Input=new VehicleInput {
            steering=Mathf.Clamp(steer,-1f,1f),
            throttle=(gas||keyboardGas)?1f:0f,
            brake=(brake||keyboardBrake)?1f:0f,
            handbrake=(handbrake||keyboardHandbrake)?1f:0f
        };
    }

    private void OnGUI()
    {
        float w=Mathf.Min(Screen.width*.2f,150f), h=Mathf.Min(Screen.height*.19f,115f);
        float y=Screen.height-h-24f;
        left=GUI.RepeatButton(new Rect(18,y,w,h),"◀");
        right=GUI.RepeatButton(new Rect(30+w,y,w,h),"▶");
        gas=GUI.RepeatButton(new Rect(Screen.width-w-18,y,w,h),"ACCEL");
        brake=GUI.RepeatButton(new Rect(Screen.width-2*w-30,y,w,h),"BRAKE");
        handbrake=GUI.RepeatButton(new Rect(Screen.width-2*w-30,y-h-12,w,h*.55f),"HANDBRAKE");
        GUI.Label(new Rect(18,18,360,34),"SHERIF REAL DRIVE  |  TEST BUILD");
    }
}
