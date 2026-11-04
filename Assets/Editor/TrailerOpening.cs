// COMP30019 - Graphics and Interaction

using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Ease = TrailerRig.Ease;

// The cold-open story shots for the Milestone 3 trailer: Leo is replaced by
// an AI and terminated (Trailer_Terminated), clears his desk and plugs in the
// USB marked VIRUS (Trailer_Desk), and Pen waits for him at home
// (Trailer_Home). Same rules as the other staged shots: one TrailerRig per
// scene, not in Build Settings.
public static partial class TrailerSceneBuilder
{
    // ------------------------------------------------------------ Terminated

    private static void BuildTerminated()
    {
        Stage st = NewStage("Trailer_Terminated", new Color(0.05f, 0.06f, 0.08f), new Color(0.03f, 0.04f, 0.06f), 0.03f, new Color(0.01f, 0.012f, 0.02f));
        TrailerRig rig = st.rig;
        rig.duration = 6.0f;

        Material floor = Mat("T_Floor", new Color(0.05f, 0.055f, 0.065f), Color.black, 0.3f, 0.7f);
        Material wall = Mat("T_Wall", new Color(0.07f, 0.08f, 0.1f), Color.black, 0.0f, 0.2f);
        Material tube = Mat("T_Tube", new Color(0.6f, 0.7f, 0.8f), new Color(0.5f, 0.7f, 1.0f), 0.0f, 0.5f);
        Material plastic = Mat("T_Plastic", new Color(0.04f, 0.04f, 0.05f), Color.black, 0.2f, 0.5f);
        Material screenMat = Mat("T_Screen", new Color(0.0f, 0.01f, 0.03f), new Color(0.02f, 0.07f, 0.14f), 0.0f, 0.0f);

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 2), new Vector3(2, 1, 2), floor);
        Prim("BackWall", PrimitiveType.Cube, null, new Vector3(0, 2, 6), new Vector3(14, 4, 0.2f), wall);
        Prim("SideWall", PrimitiveType.Cube, null, new Vector3(-5, 2, 1), new Vector3(0.2f, 4, 14), wall);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.6f, 1), new Vector3(14, 0.1f, 14), wall);
        for (int i = 0; i < 4; i++) Prim("Tube", PrimitiveType.Cube, null, new Vector3(-1.5f + i * 1.5f, 3.5f, 2.5f), new Vector3(0.1f, 0.05f, 1.6f), tube);
        // Rows of dead cubicles behind, for depth.
        for (int i = 0; i < 5; i++) Prim("Partition", PrimitiveType.Cube, null, new Vector3(-4 + i * 2.2f, 0.65f, 4.4f), new Vector3(1.6f, 1.3f, 0.08f), wall);

        GameObject desk = Prefab("Assets/VNB - Office Set/Prefabs/Office/desk_1.prefab", new Vector3(0, 0, 0.55f), 0);
        Bounds db = Bnd(desk);
        TrailerControl.Log("desk bounds " + db.center + " size " + db.size);
        float top = db.max.y;
        GameObject chair = Prefab("Assets/VNB - Office Set/Prefabs/Office/office_chair.prefab", new Vector3(0, 0, -0.45f), 0);
        TrailerControl.Log("chair bounds " + Bnd(chair).size);

        // Monitor on the desk; its screen quad faces back at Leo (-z).
        Prim("MonitorFrame", PrimitiveType.Cube, null, new Vector3(0, top + 0.4f, 0.75f), new Vector3(1.3f, 0.8f, 0.04f), plastic);
        Prim("MonitorStand", PrimitiveType.Cube, null, new Vector3(0, top + 0.06f, 0.75f), new Vector3(0.1f, 0.12f, 0.1f), plastic);
        GameObject screen = Prim("Screen", PrimitiveType.Quad, null, new Vector3(0, top + 0.4f, 0.727f), new Vector3(1.22f, 0.72f, 1), screenMat);
        TextMeshPro txt = MakeText("ScreenText", screen.transform, new Vector3(0, 0, -0.01f), Vector3.zero, 11.0f, new Vector2(10.0f, 5.5f), Color.white, TextAlignmentOptions.Center);
        txt.transform.localScale = new Vector3(1.0f / 1.22f, 1.0f / 0.72f, 1) * 0.1f;

        GameObject leo = MakeLeo(new Vector3(0, 0, -0.3f), 0);
        Sit(rig, leo);
        Transform head = Bone(leo.transform, "Head");
        Phase(rig, head, 3.6f, 4.8f, Quaternion.AngleAxis(20, leo.transform.right) * head.rotation);

        // The replacement waits in the dark behind him.
        MakeRobot(new Vector3(2.4f, 0, 2.8f), 195.0f, out Light faceLight);
        faceLight.range = 6;

        Light screenLight = AddLight("ScreenGlow", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 1.6f, new Vector3(0, top + 0.4f, 0.5f), 4.0f);
        rig.lights.Add(new TrailerRig.LightAnim { light = screenLight, t0 = 0, t1 = 3.5f, intA = 1.6f, intB = 1.6f, flickerAmp = 0.1f });
        rig.toggles.Add(new TrailerRig.Toggle { go = screenLight.gameObject, on = 0, off = 3.6f });
        Light redLight = AddLight("ScreenRed", LightType.Point, new Color(1, 0.12f, 0.08f), 2.6f, new Vector3(0, top + 0.35f, 0.5f), 4.0f);
        rig.toggles.Add(new TrailerRig.Toggle { go = redLight.gameObject, on = 3.6f });
        rig.lights.Add(new TrailerRig.LightAnim { light = faceLight, t0 = 3.4f, t1 = 3.8f, intA = 0, intB = 3.5f });
        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.6f, 0.85f), 0.35f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(50, -30, 0);
        AddLight("DeskWarm", LightType.Point, new Color(1, 0.65f, 0.35f), 1.2f, new Vector3(-1.4f, 2.3f, -0.4f), 5);

        Color cyan = new Color(0.6f, 1, 1), amber = new Color(1, 0.75f, 0.3f);
        Key(rig, txt, 0.0f, "LEO.W\nDATA JANITOR\nTRAINING: 100%", cyan);
        Key(rig, txt, 1.8f, "MODEL v9 DEPLOYED\nROLE: REPLACED", amber);
        Key(rig, txt, 3.6f, "TERMINATED", Color.white);
        rig.glows.Add(new TrailerRig.Glow { renderer = screen.GetComponent<Renderer>(), t0 = 3.55f, t1 = 3.6f, a = new Color(0.02f, 0.07f, 0.14f), b = new Color(0.5f, 0.02f, 0.02f) });
        rig.hits.Add(new TrailerRig.Hit { t = 3.6f, amp = 0.02f });

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 6.0f,
            posA = new Vector3(1.5f, 1.75f, -1.6f), posB = new Vector3(1.45f, 1.72f, -1.55f),
            lookA = new Vector3(-0.1f, top + 0.4f, 0.75f), lookB = new Vector3(-0.1f, top + 0.4f, 0.75f),
            fovA = 36, fovB = 35, ease = Ease.Linear,
        });
        SaveStage(st);
    }

    // ------------------------------------------------------------------ Desk

    private static void BuildDesk()
    {
        Stage st = NewStage("Trailer_Desk", new Color(0.05f, 0.06f, 0.08f), new Color(0.03f, 0.04f, 0.06f), 0.03f, new Color(0.01f, 0.012f, 0.02f));
        TrailerRig rig = st.rig;
        rig.duration = 3.8f;

        Material floor = Mat("D_Floor", new Color(0.05f, 0.055f, 0.065f), Color.black, 0.3f, 0.7f);
        Material wall = Mat("D_Wall", new Color(0.07f, 0.08f, 0.1f), Color.black, 0.0f, 0.2f);
        Material plastic = Mat("D_Plastic", new Color(0.05f, 0.05f, 0.06f), Color.black, 0.2f, 0.5f);
        Material screenMat = Mat("D_Screen", new Color(0.0f, 0.03f, 0.04f), new Color(0.0f, 0.35f, 0.45f), 0.0f, 0.0f);
        Material usbBody = Mat("D_UsbBody", new Color(0.55f, 0.04f, 0.04f), new Color(0.35f, 0.0f, 0.0f), 0.2f, 0.6f);
        Material metal = Mat("D_Metal", new Color(0.8f, 0.8f, 0.85f), Color.black, 1.0f, 0.8f);
        Material port = Mat("D_Port", Color.black, new Color(0.0f, 0.0f, 0.0f), 0.0f, 0.1f);
        Material cardboard = Mat("D_Card", new Color(0.45f, 0.32f, 0.18f), Color.black, 0.0f, 0.2f);
        Material mug = Mat("D_Mug", new Color(0.8f, 0.8f, 0.82f), Color.black, 0.0f, 0.5f);
        Material plant = Mat("D_Plant", new Color(0.12f, 0.35f, 0.15f), Color.black, 0.0f, 0.3f);

        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, 2), new Vector3(2, 1, 2), floor);
        Prim("BackWall", PrimitiveType.Cube, null, new Vector3(0, 2, 5), new Vector3(14, 4, 0.2f), wall);
        Prim("SideWall", PrimitiveType.Cube, null, new Vector3(-4, 2, 1), new Vector3(0.2f, 4, 14), wall);

        GameObject desk = Prefab("Assets/VNB - Office Set/Prefabs/Office/desk_1.prefab", new Vector3(0, 0, 0.55f), 0);
        float top = Bnd(desk).max.y;

        Prim("Monitor", PrimitiveType.Cube, null, new Vector3(-0.2f, top + 0.3f, 0.85f), new Vector3(0.78f, 0.48f, 0.04f), plastic);
        GameObject screen = Prim("Screen", PrimitiveType.Quad, null, new Vector3(-0.2f, top + 0.3f, 0.827f), new Vector3(0.72f, 0.42f, 1), screenMat);
        TextMeshPro txt = MakeText("ScreenText", screen.transform, new Vector3(0, 0, -0.01f), Vector3.zero, 5.5f, new Vector2(6.4f, 3.6f), new Color(0.6f, 1, 1), TextAlignmentOptions.Center);
        txt.transform.localScale = new Vector3(1.0f / 0.72f, 1.0f / 0.42f, 1) * 0.1f;

        // PC tower with a front USB port.
        Vector3 towerPos = new Vector3(0.75f, top + 0.23f, 0.45f);
        Prim("Tower", PrimitiveType.Cube, null, towerPos, new Vector3(0.22f, 0.46f, 0.46f), plastic);
        Vector3 portPos = new Vector3(0.75f, top + 0.33f, 0.45f - 0.23f - 0.002f);
        GameObject portGo = Prim("Port", PrimitiveType.Cube, null, portPos, new Vector3(0.06f, 0.018f, 0.01f), port);

        // Packed box on the desk: the end of the job.
        Prim("Box", PrimitiveType.Cube, null, new Vector3(-0.85f, top + 0.12f, 0.3f), new Vector3(0.45f, 0.24f, 0.35f), cardboard);
        Prim("Mug", PrimitiveType.Cylinder, null, new Vector3(-0.8f, top + 0.3f, 0.3f), new Vector3(0.1f, 0.06f, 0.1f), mug);
        Prim("Plant", PrimitiveType.Sphere, null, new Vector3(-0.95f, top + 0.33f, 0.28f), new Vector3(0.2f, 0.2f, 0.2f), plant);

        // USB stick marked VIRUS (long axis = z, tip forward).
        GameObject usb = new GameObject("USB_VIRUS");
        Prim("Body", PrimitiveType.Cube, usb.transform, new Vector3(0, 0, 0), new Vector3(0.055f, 0.018f, 0.1f), usbBody);
        Prim("Tip", PrimitiveType.Cube, usb.transform, new Vector3(0, 0, 0.07f), new Vector3(0.036f, 0.01f, 0.04f), metal);
        TextMeshPro usbText = MakeText("Label", usb.transform, new Vector3(0, 0.0095f, -0.005f), new Vector3(90, 0, 0), 0.26f, new Vector2(0.2f, 0.1f), new Color(1, 0.9f, 0.9f), TextAlignmentOptions.Center);
        usbText.text = "VIRUS";

        GameObject leo = MakeLeo(new Vector3(0.62f, 0, -0.1f), 0);
        ArmsDown(rig, leo);
        Transform lr = leo.transform;
        Transform uaR = Bone(lr, "UpperArm.R"), laR = Bone(lr, "LowerArm.R"), wrR = Bone(lr, "Wrist.R");
        Transform head = Bone(lr, "Head");
        float lenU = Vector3.Distance(uaR.position, laR.position), lenL = Vector3.Distance(laR.position, wrR.position);
        Vector3 shoulder = uaR.position;

        // Arm: down -> holds the stick at his chest -> reaches the port.
        Vector3 dU1 = (Vector3.down * 0.55f + lr.forward * 0.5f).normalized, dL1 = (lr.forward * 0.7f + Vector3.up * 0.2f).normalized;
        ArmPose(rig, uaR, laR, wrR, dU1, dL1, 0.3f, 0.9f);
        Vector3 chest = shoulder + dU1 * lenU + dL1 * lenL;
        Vector3 portTarget = new Vector3(portPos.x, portPos.y, portPos.z - 0.06f);
        Vector3 reach = (portTarget - shoulder).normalized;
        ArmPose(rig, uaR, laR, wrR, reach, reach, 1.15f, 1.65f);
        Phase(rig, head, 0.2f, 1.0f, Quaternion.AngleAxis(14, lr.right) * head.rotation);

        usb.transform.position = chest + new Vector3(0, 0, 0.05f);
        MovePos(rig, usb.transform, 0.0f, 0.3f, chest + new Vector3(0, 0, 0.05f), Ease.Linear);
        MovePos(rig, usb.transform, 0.3f, 0.9f, chest + new Vector3(0, 0.0f, 0.05f), Ease.Linear);
        MovePos(rig, usb.transform, 1.15f, 1.65f, portTarget + new Vector3(0, 0, -0.08f), Ease.InOut);
        MovePos(rig, usb.transform, 1.75f, 1.95f, portTarget + new Vector3(0, 0, 0.065f), Ease.In);
        rig.toggles.Add(new TrailerRig.Toggle { go = leo, on = 0, off = 1.4f });
        rig.glows.Add(new TrailerRig.Glow { renderer = portGo.GetComponent<Renderer>(), t0 = 1.9f, t1 = 2.0f, a = Color.black, b = new Color(2.5f, 0.1f, 0.05f) });
        rig.hits.Add(new TrailerRig.Hit { t = 1.95f, amp = 0.035f });

        AddLight("Cold", LightType.Directional, new Color(0.5f, 0.6f, 0.85f), 0.3f, Vector3.zero, 0).transform.rotation = Quaternion.Euler(50, -30, 0);
        Light desklamp = AddLight("Lamp", LightType.Spot, new Color(1, 0.85f, 0.6f), 2.2f, new Vector3(-0.2f, top + 1.6f, -0.2f), 6);
        desklamp.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, top, 0.4f) - desklamp.transform.position);
        desklamp.spotAngle = 70;
        AddLight("ScreenGlow", LightType.Point, new Color(0.3f, 0.9f, 1.0f), 1.2f, new Vector3(-0.2f, top + 0.4f, 0.6f), 3.5f);
        Light redLight = AddLight("TrojanRed", LightType.Point, new Color(1, 0.1f, 0.06f), 0, new Vector3(0, top + 0.5f, 0.3f), 6);
        rig.lights.Add(new TrailerRig.LightAnim { light = redLight, t0 = 2.9f, t1 = 3.1f, intA = 0, intB = 6, flickerAmp = 0.4f, flickerFreq = 25 });
        Light portLight = AddLight("PortRed", LightType.Point, new Color(1, 0.1f, 0.06f), 0, portPos + new Vector3(0, 0.05f, -0.15f), 2);
        rig.lights.Add(new TrailerRig.LightAnim { light = portLight, t0 = 1.9f, t1 = 2.0f, intA = 0, intB = 2.5f });

        Color cyan = new Color(0.6f, 1, 1), amber = new Color(1, 0.75f, 0.3f), pale = new Color(1, 0.88f, 0.86f);
        Key(rig, txt, 0.0f, "ACCESS REVOKED\nBADGE: DISABLED", amber);
        Key(rig, txt, 2.2f, "> mount /dev/usb0\n> run  VIRUS.EXE", cyan);
        Key(rig, txt, 2.5f, "INSTALLING TROJAN ...  37%", pale);
        Key(rig, txt, 2.7f, "INSTALLING TROJAN ...  81%", pale);
        Key(rig, txt, 2.9f, "INSTALLING TROJAN ... 100%", pale);
        string[] glitch = { "TR0JAN H0RSE\nACT1VE", "TROJAN HORSE\nACTIVE", "TRO\\AN HOR$E\nACT!VE", "TROJAN HORSE\nACTIVE" };
        for (int i = 0; i < 8; i++) Key(rig, txt, 3.1f + i * 0.08f, glitch[i % glitch.Length], Color.white);
        rig.glows.Add(new TrailerRig.Glow { renderer = screen.GetComponent<Renderer>(), t0 = 2.45f, t1 = 2.5f, a = new Color(0.0f, 0.35f, 0.45f), b = new Color(0.5f, 0.03f, 0.02f) });
        rig.hits.Add(new TrailerRig.Hit { t = 3.1f, amp = 0.04f });
        rig.hits.Add(new TrailerRig.Hit { t = 3.35f, amp = 0.03f });

        // Medium -> extreme close-up on the port -> monitor.
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 1.4f,
            posA = new Vector3(-0.35f, 1.55f, -1.5f), posB = new Vector3(-0.3f, 1.55f, -1.4f),
            lookA = new Vector3(0.5f, 1.15f, 0.2f), lookB = new Vector3(0.55f, 1.15f, 0.2f), fovA = 45, fovB = 44, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 1.4f, t1 = 2.3f,
            posA = portPos + new Vector3(-0.5f, 0.14f, -0.2f), posB = portPos + new Vector3(-0.45f, 0.12f, -0.18f),
            lookA = portPos + new Vector3(0, 0, -0.1f), lookB = portPos + new Vector3(0, 0, -0.04f), fovA = 28, fovB = 27, ease = Ease.Linear,
        });
        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 2.3f, t1 = 3.8f,
            posA = new Vector3(-0.1f, top + 0.4f, 0.0f), posB = new Vector3(-0.2f, top + 0.33f, 0.1f),
            lookA = new Vector3(-0.2f, top + 0.3f, 0.85f), lookB = new Vector3(-0.2f, top + 0.3f, 0.85f), fovA = 40, fovB = 38, ease = Ease.Linear, shake = 0.001f,
        });
        SaveStage(st);
    }

    // ------------------------------------------------------------------ Home

    // The original Pen scene (kept as-is; Trailer_PenWaiting replaces it in the sequence).
    private static void BuildHome()
    {
        Stage st = NewStage("Trailer_Home", new Color(0.07f, 0.045f, 0.04f), new Color(0.05f, 0.07f, 0.12f), 0.018f, new Color(0.02f, 0.03f, 0.07f));
        TrailerRig rig = st.rig;
        rig.duration = 3.4f;

        Material wood = Mat("H_Wood", new Color(0.3f, 0.18f, 0.1f), Color.black, 0.0f, 0.5f);
        Material wall = Mat("H_Wall", new Color(0.2f, 0.14f, 0.11f), Color.black, 0.0f, 0.15f);
        Material wet = Mat("H_Wet", new Color(0.04f, 0.05f, 0.09f), Color.black, 0.5f, 0.9f);
        Material block = Mat("H_Block", new Color(0.05f, 0.05f, 0.08f), Color.black, 0.1f, 0.3f);
        Material couch = Mat("H_Couch", new Color(0.35f, 0.08f, 0.07f), Color.black, 0.0f, 0.2f);
        Material shade = Mat("H_Shade", new Color(0.9f, 0.7f, 0.4f), new Color(2.0f, 1.3f, 0.6f), 0.0f, 0.3f);
        Material[] neon =
        {
            Mat("H_NeonPink", new Color(0.3f, 0.02f, 0.15f), new Color(3.0f, 0.2f, 1.2f), 0, 0.2f),
            Mat("H_NeonCyan", new Color(0.02f, 0.2f, 0.3f), new Color(0.2f, 2.2f, 3.0f), 0, 0.2f),
            Mat("H_NeonAmber", new Color(0.3f, 0.15f, 0.02f), new Color(3.0f, 1.5f, 0.3f), 0, 0.2f),
        };

        // Room.
        Prim("Floor", PrimitiveType.Plane, null, new Vector3(0, 0, -2), new Vector3(0.7f, 1, 0.9f), wood);
        Prim("Ceiling", PrimitiveType.Cube, null, new Vector3(0, 3.05f, -2), new Vector3(7, 0.1f, 8.4f), wall);
        Prim("WallL", PrimitiveType.Cube, null, new Vector3(-3.4f, 1.5f, -2), new Vector3(0.2f, 3, 8.4f), wall);
        Prim("WallR", PrimitiveType.Cube, null, new Vector3(3.4f, 1.5f, -2), new Vector3(0.2f, 3, 8.4f), wall);
        Prim("DoorWallL", PrimitiveType.Cube, null, new Vector3(-2.5f, 1.5f, 1.2f), new Vector3(3.0f, 3, 0.2f), wall);
        Prim("DoorWallR", PrimitiveType.Cube, null, new Vector3(2.5f, 1.5f, 1.2f), new Vector3(3.0f, 3, 0.2f), wall);
        Prim("Lintel", PrimitiveType.Cube, null, new Vector3(0, 2.6f, 1.2f), new Vector3(2.1f, 0.9f, 0.2f), wall);
        Prim("Couch", PrimitiveType.Cube, null, new Vector3(1.9f, 0.3f, -2.2f), new Vector3(2.2f, 0.6f, 0.9f), couch);
        Prim("LampPole", PrimitiveType.Cylinder, null, new Vector3(-1.5f, 0.8f, -1.0f), new Vector3(0.05f, 0.8f, 0.05f), block);
        Prim("LampShade", PrimitiveType.Sphere, null, new Vector3(-1.5f, 1.7f, -1.0f), new Vector3(0.35f, 0.3f, 0.35f), shade);

        // The wet street outside, neon city, two drones searching.
        Prim("Street", PrimitiveType.Plane, null, new Vector3(0, -0.02f, 14), new Vector3(3, 1, 2.6f), wet);
        System.Random rnd = new System.Random(3);
        for (int i = 0; i < 30; i++)
        {
            float x = -30 + i * 2.1f + (float)rnd.NextDouble();
            float h = 5 + (float)rnd.NextDouble() * 18;
            float z = 22 + (float)rnd.NextDouble() * 10;
            Prim("Block", PrimitiveType.Cube, null, new Vector3(x, h / 2, z), new Vector3(3.5f, h, 4), block);
            int n = 1 + rnd.Next(4);
            for (int k = 0; k < n; k++)
            {
                Prim("Sign", PrimitiveType.Quad, null, new Vector3(x + ((float)rnd.NextDouble() - 0.5f) * 2, 1.5f + (float)rnd.NextDouble() * (h - 2), z - 2.05f),
                    new Vector3(0.6f + (float)rnd.NextDouble(), 0.4f + (float)rnd.NextDouble() * 1.2f, 1), neon[rnd.Next(3)]);
            }
        }
        Vector3[] dronePos = { new Vector3(-3.5f, 4.2f, 14), new Vector3(5, 5.2f, 19) };
        for (int i = 0; i < 2; i++)
        {
            GameObject d = MakeDrone(rig, "WatchDrone" + i, dronePos[i], 180 + (i == 0 ? 20 : -15));
            Light spot = AddLight("DroneSpot" + i, LightType.Spot, new Color(0.7f, 0.85f, 1.0f), 22, dronePos[i], 20);
            spot.transform.rotation = Quaternion.Euler(80, 0, 0);
            spot.spotAngle = 40;
            spot.transform.SetParent(d.transform, true);
            MovePos(rig, d.transform, 0, rig.duration, dronePos[i] + new Vector3(i == 0 ? 2.5f : -2.5f, 0, 0), Ease.InOut);
        }

        // Rain.
        GameObject rain = new GameObject("Rain");
        rain.transform.position = new Vector3(0, 12, 8);
        rain.transform.rotation = Quaternion.Euler(90, 0, 0);
        ParticleSystem ps = rain.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 1.0f;
        main.startSpeed = 14;
        main.startSize = 0.008f;
        main.maxParticles = 4000;
        main.prewarm = true;
        main.loop = true;
        main.startColor = new Color(0.7f, 0.85f, 1.0f, 0.55f);
        var em = ps.emission;
        em.rateOverTime = 2500;
        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(26, 20, 0.1f);
        var psr = rain.GetComponent<ParticleSystemRenderer>();
        psr.renderMode = ParticleSystemRenderMode.Stretch;
        psr.lengthScale = 3;
        psr.sharedMaterial = SpriteMat("H_Rain", Color.white);

        // Pen waits in the doorway, back to us.
        string penPath = "Assets/Art/Kenney/Characters/character-female-d.fbx";
        GameObject pen = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(penPath));
        PrefabUtility.UnpackPrefabInstance(pen, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        pen.transform.SetPositionAndRotation(new Vector3(0, 0, 0.45f), Quaternion.identity);
        AnimationClip idle = null;
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(penPath))
        {
            AnimationClip c = o as AnimationClip;
            if (c != null && !c.name.StartsWith("__preview") && (idle == null || c.name == "idle")) idle = c;
        }
        TrailerControl.Log("pen clip " + (idle != null ? idle.name : "none"));
        if (idle != null)
        {
            var ctrl = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(ArtDir + "/PenIdle.controller");
            ctrl.layers[0].stateMachine.AddState("Idle").motion = idle;
            Animator anim = pen.GetComponentInChildren<Animator>();
            if (anim == null) anim = pen.AddComponent<Animator>();
            anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;
        }
        Bounds pb = Bnd(pen);
        float k2 = 1.65f / pb.size.y;
        pen.transform.localScale = Vector3.one * k2;
        pen.transform.position = new Vector3(0, -pb.min.y * k2 + 0.0f, 0.45f);
        TrailerControl.Log("pen bounds " + pb.size + " scale " + k2);
        MoveRot(rig, pen.transform, 0.4f, 3.2f, new Vector3(0, -10, 0), Ease.InOut);

        Light lamp = AddLight("LampWarm", LightType.Point, new Color(1.0f, 0.65f, 0.35f), 1.3f, new Vector3(-1.4f, 1.7f, -1.0f), 8);
        rig.lights.Add(new TrailerRig.LightAnim { light = lamp, t0 = 0, t1 = rig.duration, intA = 1.3f, intB = 1.3f, flickerAmp = 0.05f, flickerFreq = 4 });
        AddLight("RoomFill", LightType.Point, new Color(1.0f, 0.7f, 0.45f), 0.35f, new Vector3(0, 2.6f, -2.5f), 7);
        AddLight("NeonPink", LightType.Point, new Color(1.0f, 0.2f, 0.6f), 2.0f, new Vector3(1.0f, 1.8f, 4), 8);
        AddLight("NeonCyan", LightType.Point, new Color(0.2f, 0.8f, 1.0f), 2.0f, new Vector3(-1.0f, 1.8f, 5), 8);
        Light moon = AddLight("Moon", LightType.Directional, new Color(0.35f, 0.5f, 0.9f), 0.3f, Vector3.zero, 0);
        moon.transform.rotation = Quaternion.Euler(40, 190, 0);

        rig.shots.Add(new TrailerRig.CamShot
        {
            t0 = 0, t1 = 3.4f,
            posA = new Vector3(0.6f, 1.5f, -4.8f), posB = new Vector3(0.4f, 1.45f, -4.4f),
            lookA = new Vector3(0, 1.4f, 3), lookB = new Vector3(0, 1.45f, 3), fovA = 38, fovB = 37, ease = Ease.Linear,
        });
        SaveStage(st);
    }

    // ------------------------------------------------------------- Sequence

    // Master scene: plays every staged shot in story order.
    private static void BuildSequence()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject cg = new GameObject("Camera");
        cg.tag = "MainCamera";
        Camera cam = cg.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cg.AddComponent<AudioListener>();
        GameObject sg = new GameObject("TrailerSequencer");
        TrailerSequencer seq = sg.AddComponent<TrailerSequencer>();
        string[] order = { "Trailer_Agamemnon", "Trailer_Terminated", "Trailer_Desk", "Trailer_PenWaiting", "Trailer_IntroOffice", "Trailer_IntroTrain", "Trailer_Mast", "Trailer_IntroCasino", "Trailer_IntroHouse", "Trailer_DroneBurst" };
        seq.scenePaths = new string[order.Length];
        for (int i = 0; i < order.Length; i++) seq.scenePaths[i] = SceneDir + "/" + order[i] + ".unity";
        EditorSceneManager.SaveScene(scene, SceneDir + "/Trailer_Sequence.unity");
        TrailerControl.Log("saved Trailer_Sequence");
    }

    // ---------------------------------------------------------------- shared

    private static GameObject Prefab(string path, Vector3 pos, float yaw)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        GameObject g = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        g.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        Strip(g);
        return g;
    }

    private static Bounds Bnd(GameObject g)
    {
        Renderer[] rs = g.GetComponentsInChildren<Renderer>();
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    private static TextMeshPro MakeText(string name, Transform parent, Vector3 lp, Vector3 euler, float size, Vector2 rect, Color col, TextAlignmentOptions align)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = lp;
        go.transform.localRotation = Quaternion.Euler(euler);
        TextMeshPro tmp = go.AddComponent<TextMeshPro>();
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/Anton SDF.asset");
        tmp.fontSize = size;
        tmp.alignment = align;
        tmp.color = col;
        tmp.rectTransform.sizeDelta = rect;
        return tmp;
    }

    private static void Key(TrailerRig rig, TMP_Text text, float t, string value, Color color)
    {
        rig.textKeys.Add(new TrailerRig.TextKey { text = text, t = t, value = value, color = color });
    }

    // Leo seated at a desk: thighs forward, shins down, arms on the keyboard.
    private static void Sit(TrailerRig rig, GameObject leo)
    {
        Transform root = leo.transform;
        Vector3 fwd = root.forward, down = Vector3.down;
        Transform hips = Bone(root, "Hips"), torso = Bone(root, "Torso");
        Transform ulR = Bone(root, "UpperLeg.R"), llR = Bone(root, "LowerLeg.R"), footR = Bone(root, "Foot.R");
        Transform ulL = Bone(root, "UpperLeg.L"), llL = Bone(root, "LowerLeg.L"), footL = Bone(root, "Foot.L");
        float shin = Vector3.Distance(llR.position, footR.position);
        Vector3 h0 = hips.position;
        MovePos(rig, hips, -1f, -0.99f, new Vector3(h0.x, footR.position.y + shin + 0.06f, h0.z - 0.03f), Ease.Linear);
        Phase(rig, ulR, -1f, -0.99f, Aim(ulR, llR, (fwd + down * 0.05f).normalized));
        Phase(rig, llR, -1f, -0.99f, Aim(llR, footR, down));
        Phase(rig, ulL, -1f, -0.99f, Aim(ulL, llL, (fwd + down * 0.05f).normalized));
        Phase(rig, llL, -1f, -0.99f, Aim(llL, footL, down));
        Phase(rig, torso, -1f, -0.99f, Quaternion.AngleAxis(8, root.right) * torso.rotation);
        foreach (string side in new[] { "L", "R" })
        {
            ArmPose(rig, Bone(root, "UpperArm." + side), Bone(root, "LowerArm." + side), Bone(root, "Wrist." + side),
                (down * 0.7f + fwd * 0.4f).normalized, (fwd * 0.9f + down * 0.2f).normalized, -1f, -0.99f);
        }
    }

    // Blocky AI "king": a robot whose face is the letters AI (see Shot A).
    private static Transform MakeRobot(Vector3 pos, float yaw, out Light faceLight)
    {
        Material steel = Mat("A_Steel", new Color(0.13f, 0.14f, 0.17f), Color.black, 0.85f, 0.6f);
        Material bronze = Mat("A_Bronze", new Color(0.55f, 0.34f, 0.14f), Color.black, 1.0f, 0.65f);
        Material plume = Mat("A_Plume", new Color(0.01f, 0.01f, 0.012f), Color.black, 0.0f, 0.2f);
        Material cyan = Mat("A_Cyan", new Color(0.1f, 0.2f, 0.25f), new Color(0.2f, 1.1f, 1.5f), 0.0f, 0.5f);
        Material screen = Mat("A_Screen", new Color(0.0f, 0.02f, 0.03f), new Color(0.0f, 0.12f, 0.18f), 0.0f, 0.9f);
        GameObject robot = new GameObject("AI_Replacement");
        robot.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        robot.transform.localScale = Vector3.one * 1.2f;
        Transform r = robot.transform;
        Prim("LegL", PrimitiveType.Cube, r, new Vector3(-0.28f, 0.6f, 0), new Vector3(0.32f, 1.2f, 0.38f), steel);
        Prim("LegR", PrimitiveType.Cube, r, new Vector3(0.28f, 0.6f, 0), new Vector3(0.32f, 1.2f, 0.38f), steel);
        Prim("Pelvis", PrimitiveType.Cube, r, new Vector3(0, 1.25f, 0), new Vector3(0.85f, 0.3f, 0.5f), bronze);
        Prim("Torso", PrimitiveType.Cube, r, new Vector3(0, 1.9f, 0), new Vector3(1.0f, 1.0f, 0.58f), steel);
        Prim("ChestCore", PrimitiveType.Cube, r, new Vector3(0, 2.05f, 0.295f), new Vector3(0.5f, 0.07f, 0.02f), cyan);
        Prim("Breastplate", PrimitiveType.Cube, r, new Vector3(0, 1.75f, 0.3f), new Vector3(0.8f, 0.45f, 0.04f), bronze);
        Prim("PauldronL", PrimitiveType.Sphere, r, new Vector3(-0.7f, 2.3f, 0), new Vector3(0.5f, 0.45f, 0.5f), bronze);
        Prim("PauldronR", PrimitiveType.Sphere, r, new Vector3(0.7f, 2.3f, 0), new Vector3(0.5f, 0.45f, 0.5f), bronze);
        Prim("ArmL", PrimitiveType.Capsule, r, new Vector3(-0.76f, 1.7f, 0), new Vector3(0.18f, 0.55f, 0.18f), steel);
        Prim("ArmR", PrimitiveType.Capsule, r, new Vector3(0.76f, 1.7f, 0), new Vector3(0.18f, 0.55f, 0.18f), steel);
        Prim("Neck", PrimitiveType.Cylinder, r, new Vector3(0, 2.5f, 0), new Vector3(0.16f, 0.1f, 0.16f), steel);
        Transform head = Prim("Head", PrimitiveType.Cube, r, new Vector3(0, 2.88f, 0), new Vector3(0.58f, 0.62f, 0.62f), steel).transform;
        Prim("Screen", PrimitiveType.Cube, head, new Vector3(0, 0, 0.5f), new Vector3(0.82f, 0.68f, 0.03f), screen);
        Prim("Crest", PrimitiveType.Cube, r, new Vector3(0, 3.35f, -0.12f), new Vector3(0.12f, 0.6f, 1.0f), plume).transform.localRotation = Quaternion.Euler(-18, 0, 0);
        Prim("Crown", PrimitiveType.Cube, head, new Vector3(0, 0.52f, 0), new Vector3(1.05f, 0.1f, 1.0f), bronze);
        TextMeshPro tmp = MakeText("FaceAI", head, new Vector3(0, 0, 0.52f), new Vector3(0, 180, 0), 4.2f, new Vector2(1.0f, 0.5f), new Color(0.65f, 0.97f, 1.0f), TextAlignmentOptions.Center);
        tmp.text = "AI";
        tmp.transform.localScale = new Vector3(1.7f, 1.6f, 1.0f);
        faceLight = AddLight("RobotFace", LightType.Point, new Color(0.35f, 0.9f, 1.0f), 0.0f, pos + new Vector3(0, 3.0f, 0), 9.0f);
        faceLight.transform.SetParent(r, true);
        return r;
    }

    // Stretches every time in a rig (used to lengthen a finished shot).
    private static void ScaleTime(TrailerRig rig, float k)
    {
        foreach (var s in rig.shots) { s.t0 *= k; s.t1 *= k; }
        foreach (var m in rig.moves) { m.t0 *= k; m.t1 *= k; }
        foreach (var p in rig.poses) { p.t0 *= k; p.t1 *= k; }
        foreach (var g in rig.toggles) { g.on *= k; if (g.off < 9000) g.off *= k; }
        foreach (var l in rig.lights) { l.t0 *= k; l.t1 *= k; }
        foreach (var g in rig.glows) { g.t0 *= k; g.t1 *= k; }
        foreach (var s in rig.spawns) { s.t *= k; if (s.end < 9000) s.end *= k; }
        foreach (var h in rig.hits) h.t *= k;
        foreach (var t in rig.textKeys) t.t *= k;
        if (rig.blackoutAt < 9000) rig.blackoutAt *= k;
        rig.duration *= k;
    }
}
