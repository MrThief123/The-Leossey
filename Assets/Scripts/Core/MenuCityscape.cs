// COMP30019 - Graphics and Interaction

using UnityEngine;
using UnityEngine.UI;

// Builds a small procedural cyberpunk cityscape in front of StartScene's
// own camera: buildings with lit, occasionally flashing windows, a
// handful of the game's own Drone model patrolling the skyline (stripped
// of its House-episode AI, since that expects to be playing Episode 4,
// not sitting behind a menu), and a lit train sliding along the
// skyline -- a living backdrop in the poster's own mood, built from the
// game's own parts rather than a flat panel, a pasted-in photo, or a
// mismatched trailer shot.
//
// Everything here is spawned directly into StartScene -- no additive
// scene load, so no second camera or AudioListener to juggle. The camera
// just needs to stop clearing to the default skybox, and the menu's own
// opaque Background panels need to get out of the way so the city shows
// through underneath the UI.
public static class MenuCityscape
{
    private static readonly Color Sky = new Color(0.03f, 0.035f, 0.06f, 1.0f);

    // More saturated than the first pass -- Episode 2's own neon (cyan
    // holograms, magenta signage) reads as far more vivid than a realistic
    // window colour would, and the city should match that, not undersell it.
    private static readonly Color[] WindowTints =
    {
        new Color(1.0f, 0.7f, 0.1f, 1.0f),  // amber, the game's own accent
        new Color(0.1f, 0.85f, 1.0f, 1.0f), // neon cyan, Ep2's holograms
        new Color(1.0f, 0.1f, 0.75f, 1.0f), // neon magenta, Ep2's signage
    };

    private static readonly System.Random rng = new System.Random(7);

    public static void Install()
    {
        var camera = Object.FindFirstObjectByType<Camera>();
        if (camera != null)
        {
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Sky;
        }

        HideMenuBackgrounds();

        var root = new GameObject("MenuCityscape").transform;
        BuildHorizonGlow(root);
        BuildGround(root);
        BuildSkyline(root);
        BuildTrain(root);
        BuildDrones(root);
        BuildStreet(root);
        BuildChase(root);
    }

    // A single large, thin backdrop standing far behind the skyline, with
    // a vertical gradient from the night sky into a warm glow near the
    // rooftops -- the poster's own glow of light pollution over the city,
    // rather than a flat solid-colour sky.
    private static void BuildHorizonGlow(Transform parent)
    {
        var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
        slab.name = "HorizonGlow";
        slab.transform.SetParent(parent, false);
        slab.transform.position = new Vector3(0.0f, 20.0f, 90.0f);
        slab.transform.localScale = new Vector3(220.0f, 70.0f, 1.0f);
        Object.Destroy(slab.GetComponent<Collider>());

        slab.GetComponent<Renderer>().sharedMaterial = UnlitMaterial(Color.white, HorizonTexture());
    }

    private static void HideMenuBackgrounds()
    {
        var canvas = MenuLook.MenuCanvas();
        if (canvas == null) return;

        HideBackground(canvas.transform.Find("MainMenu/Background"));
        HideBackground(canvas.transform.Find("SkipEpisodeMenu/Background"));
    }

    private static void HideBackground(Transform background)
    {
        if (background == null) return;
        var image = background.GetComponent<Image>();
        if (image != null) image.enabled = false;
    }

    private static void BuildGround(Transform parent)
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.position = new Vector3(0.0f, -2.0f, 60.0f);
        ground.transform.localScale = new Vector3(30.0f, 1.0f, 30.0f);
        Object.Destroy(ground.GetComponent<Collider>());

        ground.GetComponent<Renderer>().sharedMaterial = UnlitMaterial(new Color(0.015f, 0.018f, 0.03f, 1.0f));
    }

    // Buildings whose centre would land within this many units of x=0 are
    // skipped, leaving a clear gap in the skyline directly behind the
    // title/caption instead of windows fighting with the text.
    private const float TitleGapHalfWidth = 13.0f;

    // Two depth bands -- a nearer, shorter skyline and a taller, hazier one
    // behind it -- rather than one flat row, so the city reads as having
    // depth even though every building is a flat-shaded, unlit cube.
    private static void BuildSkyline(Transform parent)
    {
        BuildBand(parent, 20.0f, 28.0f, -42.0f, 42.0f, 11, 5.0f, 15.0f, 0.0f);
        BuildBand(parent, 36.0f, 58.0f, -58.0f, 58.0f, 13, 9.0f, 25.0f, 0.4f);
    }

    // `haze` (0-1) pushes the building's colour toward the sky colour, the
    // cheap stand-in for atmospheric perspective on distant buildings.
    private static void BuildBand(Transform parent, float zNear, float zFar, float xMin, float xMax,
        int count, float heightMin, float heightMax, float haze)
    {
        for (int i = 0; i < count; i++)
        {
            float x = Mathf.Lerp(xMin, xMax, (i + 0.5f) / count) + Range(-2.5f, 2.5f);
            if (Mathf.Abs(x) < TitleGapHalfWidth) continue;

            float z = Range(zNear, zFar);
            float height = Range(heightMin, heightMax);
            float width = Range(4.0f, 8.0f);
            float depth = Range(4.0f, 8.0f);

            var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = "Building";
            building.transform.SetParent(parent, false);
            building.transform.position = new Vector3(x, height * 0.5f - 2.0f, z);
            building.transform.localScale = new Vector3(width, height, depth);
            Object.Destroy(building.GetComponent<Collider>());

            var tint = WindowTints[rng.Next(WindowTints.Length)];
            var renderer = building.GetComponent<Renderer>();
            var material = UnlitMaterial(Color.Lerp(tint, Sky, haze * 0.6f), WindowTexture());
            renderer.material = material;

            // Roughly one building in five has its windows pulse, rather
            // than everything flashing at once.
            if (rng.NextDouble() < 0.2)
            {
                var flicker = building.AddComponent<Flicker>();
                flicker.target = renderer;
                flicker.baseColour = material.color;
            }

            // Roughly one building in three gets a rooftop antenna or vent
            // block, so the skyline's silhouette isn't just flat-topped
            // rectangles.
            if (rng.NextDouble() < 0.33)
            {
                AddRoofDetail(building.transform, width, depth, height);
            }
        }
    }

    // The building carries a non-uniform scale (width, height, depth), so
    // a child's localScale has to be divided through by that to land on
    // a specific size in world units -- and its local Y position, still
    // in the parent's local space, sits at the roof (0.5) plus half the
    // detail's own local height so it rests on top rather than cutting
    // into the roof.
    private static void AddRoofDetail(Transform building, float width, float depth, float height)
    {
        bool antenna = rng.NextDouble() < 0.5;
        float worldHeight = antenna ? 2.5f : 0.6f;
        float worldFootprint = antenna ? 0.12f : 1.0f;

        var detail = GameObject.CreatePrimitive(PrimitiveType.Cube);
        detail.name = "RoofDetail";
        detail.transform.SetParent(building, false);
        Object.Destroy(detail.GetComponent<Collider>());

        var scale = new Vector3(worldFootprint / width, worldHeight / height, worldFootprint / depth);
        detail.transform.localScale = scale;

        float jitter = antenna ? 0.0f : 0.25f;
        detail.transform.localPosition = new Vector3(Range(-jitter, jitter), 0.5f + scale.y * 0.5f, Range(-jitter, jitter));

        detail.GetComponent<Renderer>().sharedMaterial = UnlitMaterial(new Color(0.08f, 0.08f, 0.1f, 1.0f));
    }

    // Three carriages -- a body, a thin accent stripe, and six individual
    // lit windows apiece -- the same recipe Trailer_IntroTrain's own
    // builder (Editor/TrailerChapters.cs, BuildIntroTrain) used for its
    // train, rebuilt here with unlit materials instead of lit+emission so
    // it doesn't depend on StartScene having any lights. Runs on a lane in
    // front of every building, so the skyline never occludes it, and
    // loops back around once it clears the visible area.
    //
    // Windows and the stripe are thin cubes, not quads -- a quad's visible
    // face depends on which way its default normal happens to point, which
    // isn't worth gambling on without a way to preview the result; a thin
    // cube reads the same from the front regardless.
    private static void BuildTrain(Transform parent)
    {
        var mover = new GameObject("Train").AddComponent<Loop>();
        mover.transform.SetParent(parent, false);
        mover.speed = 7.0f;
        mover.resetX = -90.0f;
        mover.wrapAtX = 90.0f;
        mover.transform.position = new Vector3(-90.0f, 7.0f, 14.0f);

        Color body = new Color(0.08f, 0.08f, 0.1f, 1.0f);
        Color stripe = WindowTints[2];
        const float length = 9.0f;
        const float gap = 0.6f;
        float x = 0.0f;

        for (int c = 0; c < 3; c++)
        {
            Bar(mover.transform, "Carriage", new Vector3(x, 0.0f, 0.0f), new Vector3(length, 2.6f, 2.5f), body);
            Bar(mover.transform, "Stripe", new Vector3(x, -0.5f, -1.27f), new Vector3(length + 0.05f, 0.16f, 0.05f), stripe);

            for (int w = 0; w < 6; w++)
            {
                var tint = (w + c) % 2 == 0 ? WindowTints[0] : WindowTints[1];
                Bar(mover.transform, "Window", new Vector3(x - 3.6f + w * 1.45f, 0.35f, -1.27f),
                    new Vector3(1.0f, 0.85f, 0.05f), tint);
            }

            x -= length + gap;
        }
    }

    // A thin, axis-aligned box: used for the train's carriages, stripe
    // and windows alike, just with different sizes and colours.
    private static void Bar(Transform parent, string name, Vector3 localPosition, Vector3 size, Color colour)
    {
        var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bar.name = name;
        bar.transform.SetParent(parent, false);
        bar.transform.localPosition = localPosition;
        bar.transform.localScale = size;
        Object.Destroy(bar.GetComponent<Collider>());

        bar.GetComponent<Renderer>().sharedMaterial = UnlitMaterial(colour);
    }

    // Three copies of the game's own Drone model, patrolling slow circular
    // paths in the air above the skyline -- stripped of Drone/DronePhase
    // (the House episode's AI, which expects a live run in progress) and
    // any collider, since here they're purely decorative.
    private static void BuildDrones(Transform parent)
    {
        var prefab = Resources.Load<GameObject>("Drone");
        if (prefab == null) return;

        Vector3[] centres =
        {
            new Vector3(-18.0f, 10.0f, 20.0f), new Vector3(10.0f, 13.0f, 26.0f), new Vector3(26.0f, 8.0f, 18.0f),
            new Vector3(-32.0f, 14.0f, 34.0f), new Vector3(2.0f, 17.0f, 42.0f),
        };
        float[] radii = { 9.0f, 7.0f, 6.0f, 8.0f, 10.0f };
        float[] speeds = { 0.25f, 0.33f, 0.4f, 0.22f, 0.29f };

        for (int i = 0; i < centres.Length; i++)
        {
            var drone = SpawnStripped(prefab, parent);
            drone.name = "MenuDrone";

            var patrol = drone.AddComponent<Patrol>();
            patrol.centre = centres[i];
            patrol.radius = radii[i];
            patrol.angularSpeed = speeds[i];
            patrol.phase = i * 2.0f;
        }
    }

    // Strips a copy of one of the game's own prefabs down to its mesh and
    // renderers -- no scripts (its House/Episode AI, which expects a live
    // run in progress, not a menu), no CharacterController, no NavMeshAgent,
    // no colliders, since here it's purely decorative.
    private static void StripGameplayComponents(GameObject instance)
    {
        foreach (var behaviour in instance.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(behaviour);
        foreach (var collider in instance.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
        foreach (var agent in instance.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>(true)) Object.DestroyImmediate(agent);
        foreach (var cc in instance.GetComponentsInChildren<CharacterController>(true)) Object.DestroyImmediate(cc);
    }

    // Spawned under an inactive holder so nothing wakes up (e.g. a NavMeshAgent warning) before it is stripped.
    private static GameObject SpawnStripped(GameObject prefab, Transform parent)
    {
        var holder = new GameObject();
        holder.SetActive(false);
        var instance = Object.Instantiate(prefab, holder.transform);
        StripGameplayComponents(instance);
        instance.transform.SetParent(parent, false);
        Object.Destroy(holder);
        return instance;
    }

    // A two-lane street at the foot of the buildings, with a handful of
    // low-poly cars drifting along it in both directions -- street-level
    // life, the same idea as Episode 4's own street, built the same way
    // as everything else here rather than borrowed wholesale (Leo and EVA
    // didn't show up reliably as a cameo -- stripping their rig down to
    // "just the mesh" plus a hand-set Animator parameter wasn't safe to
    // get right blind, so this replaces that attempt rather than trying
    // to debug it further without a way to see the result).
    private static void BuildStreet(Transform parent)
    {
        const float roadZ = 9.0f;

        // Noticeably lighter than the near-black ground it sits on top
        // of -- the first pass used almost the same dark grey for both,
        // so the road itself was invisible even though it was there.
        Bar(parent, "Road", new Vector3(0.0f, -1.95f, roadZ), new Vector3(220.0f, 0.1f, 11.0f),
            new Color(0.16f, 0.16f, 0.19f, 1.0f));
        Bar(parent, "RoadLine", new Vector3(0.0f, -1.88f, roadZ), new Vector3(220.0f, 0.03f, 0.35f),
            new Color(0.95f, 0.9f, 0.4f, 1.0f));

        // Pavement in front of the road, so the bottom of the screen isn't empty black.
        var paving = new Color(0.1f, 0.1f, 0.12f, 1.0f);
        var joint = new Color(0.06f, 0.06f, 0.08f, 1.0f);
        Bar(parent, "Pavement", new Vector3(0.0f, -1.95f, -1.5f), new Vector3(220.0f, 0.1f, 10.0f), paving);
        Bar(parent, "Kerb", new Vector3(0.0f, -1.9f, 3.4f), new Vector3(220.0f, 0.15f, 0.3f), new Color(0.3f, 0.3f, 0.33f, 1.0f));
        for (float z = -4.5f; z < 3.0f; z += 2.5f)
        {
            Bar(parent, "PavementJoint", new Vector3(0.0f, -1.89f, z), new Vector3(220.0f, 0.02f, 0.06f), joint);
        }
        for (float x = -40.0f; x <= 40.0f; x += 2.5f)
        {
            Bar(parent, "PavementJoint", new Vector3(x, -1.89f, -1.5f), new Vector3(0.06f, 0.02f, 10.0f), joint);
        }

        Car(parent, -60.0f, roadZ - 2.7f, 5.0f);
        Car(parent, -20.0f, roadZ - 2.7f, 4.2f);
        Car(parent, 40.0f, roadZ + 2.7f, -4.6f);
        Car(parent, 10.0f, roadZ + 2.7f, -5.2f);
    }

    // The game's own SUV model (Art/Kenney/Cars/suv.fbx, also used as
    // Ep4's Cover_Car) rather than a procedural box -- the same reasoning
    // as reusing Drone.prefab for the drones. Drives along X at `speed`
    // (sign gives direction) and loops back around once it clears the
    // visible area.
    private static void Car(Transform parent, float startX, float z, float speed)
    {
        if (suvPrefab == null) suvPrefab = Resources.Load<GameObject>("suv");
        if (suvPrefab == null) return;

        var mover = new GameObject("Car").AddComponent<Loop>();
        mover.transform.SetParent(parent, false);
        mover.speed = speed;
        mover.resetX = speed >= 0.0f ? -65.0f : 65.0f;
        mover.wrapAtX = speed >= 0.0f ? 65.0f : -65.0f;
        mover.transform.position = new Vector3(startX, -1.6f, z);

        // Best-effort facing: assumes the model's own un-rotated forward
        // is +Z, the common convention, so LookRotation points it the way
        // it's travelling -- not verified against the model itself, since
        // there's no way to preview which way it's actually facing.
        mover.transform.rotation = Quaternion.LookRotation(speed >= 0.0f ? Vector3.right : Vector3.left);

        var suv = Object.Instantiate(suvPrefab, mover.transform, false);
        suv.name = "SUV";
        foreach (var collider in suv.GetComponentsInChildren<Collider>()) Object.Destroy(collider);
    }

    private static GameObject suvPrefab;

    // Every 18-28 seconds: a stripped copy of the real Leo model runs
    // along the road with a drone chasing a few units behind him, both
    // despawning once they clear the far side. Leo's own Animator is
    // kept (just its House/Ep1-4 gameplay scripts stripped) and its
    // Speed parameter forced to 1 to hold the run blend -- the one
    // locomotion parameter PlayerController.cs itself ever sets, so it
    // should be enough, but this is still unverified without a way to
    // see the result.
    private static void BuildChase(Transform parent)
    {
        parent.gameObject.AddComponent<ChaseDirector>();
    }

    private const float ChaseZ = 7.0f;
    private const float ChaseGroundY = -1.85f;

    private static void SpawnChase(Transform parent)
    {
        var leoPrefab = Resources.Load<GameObject>("Leo");
        if (leoPrefab == null) return;

        var leo = SpawnStripped(leoPrefab, parent);
        leo.name = "MenuLeo";
        leo.transform.position = new Vector3(-50.0f, ChaseGroundY, ChaseZ);
        leo.transform.rotation = Quaternion.LookRotation(Vector3.right);

        var animator = leo.GetComponent<Animator>();
        if (animator != null) animator.SetFloat("Speed", 1.0f);

        var runner = leo.AddComponent<CrossScreen>();
        runner.velocity = new Vector3(7.0f, 0.0f, 0.0f);
        runner.despawnAtX = 50.0f;

        var dronePrefab = Resources.Load<GameObject>("Drone");
        if (dronePrefab == null) return;

        var drone = SpawnStripped(dronePrefab, parent);
        drone.name = "MenuChaseDrone";
        drone.transform.position = new Vector3(-57.0f, ChaseGroundY + 2.5f, ChaseZ + 1.0f);
        drone.transform.rotation = Quaternion.LookRotation(Vector3.right);

        var chaser = drone.AddComponent<CrossScreen>();
        chaser.velocity = new Vector3(7.0f, 0.0f, 0.0f);
        chaser.despawnAtX = 54.0f;
    }

    // Moves at a constant velocity and deletes itself once it crosses
    // despawnAtX, in whichever direction velocity.x is heading.
    private class CrossScreen : MonoBehaviour
    {
        public Vector3 velocity;
        public float despawnAtX;

        private void Update()
        {
            this.transform.position += this.velocity * Time.unscaledDeltaTime;

            bool past = this.velocity.x >= 0.0f
                ? this.transform.position.x > this.despawnAtX
                : this.transform.position.x < this.despawnAtX;
            if (past) Object.Destroy(this.gameObject);
        }
    }

    // Fires SpawnChase on a loose timer -- 5 seconds after the menu
    // loads, then every 18-28 seconds after that.
    private class ChaseDirector : MonoBehaviour
    {
        private float timer = 5.0f;

        private void Update()
        {
            this.timer -= Time.unscaledDeltaTime;
            if (this.timer > 0.0f) return;

            SpawnChase(this.transform);
            this.timer = Random.Range(18.0f, 28.0f);
        }
    }

    private static float Range(float min, float max)
    {
        return min + (float)rng.NextDouble() * (max - min);
    }

    private static Material UnlitMaterial(Color colour, Texture2D texture = null)
    {
        var material = new Material(Shader.Find(texture == null ? "Unlit/Color" : "Unlit/Texture"));
        if (texture != null) material.mainTexture = texture;
        material.color = colour;
        return material;
    }

    private static Texture2D cachedHorizon;

    // A vertical gradient, dark navy sky at the top falling into a warm
    // glow near the bottom -- light pollution sitting over the skyline.
    private static Texture2D HorizonTexture()
    {
        if (cachedHorizon != null) return cachedHorizon;

        const int h = 128;
        var tex = new Texture2D(1, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };

        Color top = new Color(0.02f, 0.025f, 0.05f, 1.0f);
        Color glow = new Color(0.38f, 0.14f, 0.24f, 1.0f);

        for (int y = 0; y < h; y++)
        {
            float t = (float)y / (h - 1);
            float glowAmount = Mathf.Pow(1.0f - t, 3.0f) * 0.85f;
            tex.SetPixel(0, y, Color.Lerp(top, glow, glowAmount));
        }

        tex.Apply();
        cachedHorizon = tex;
        return tex;
    }

    private static Texture2D cachedWindows;

    // A grid of irregular bright squares over a dark base -- lit windows
    // on a building face, shared by every building/train car and tinted
    // per-instance via the material's own colour. 128px (not the first
    // pass's 64px) so the window edges hold up at the size these actually
    // render on screen instead of looking soft/low-res.
    private static Texture2D WindowTexture()
    {
        if (cachedWindows != null) return cachedWindows;

        const int n = 128;
        const int cell = 16;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
        var cellRng = new System.Random(11);

        for (int cyi = 0; cyi < n / cell; cyi++)
        {
            for (int cxi = 0; cxi < n / cell; cxi++)
            {
                bool lit = cellRng.NextDouble() < 0.45;
                for (int py = 0; py < cell; py++)
                {
                    for (int px = 0; px < cell; px++)
                    {
                        bool inset = px > 1 && py > 1 && px < cell - 3 && py < cell - 3;
                        float v = lit && inset ? 1.0f : 0.12f;
                        tex.SetPixel(cxi * cell + px, cyi * cell + py, new Color(v, v, v, 1.0f));
                    }
                }
            }
        }

        tex.Apply(true);
        cachedWindows = tex;
        return tex;
    }

    // Pulses a building's windows between lit and mostly-dark.
    private class Flicker : MonoBehaviour
    {
        public Renderer target;
        public Color baseColour;
        private float seed;

        private void Start() { this.seed = Random.Range(0.0f, 100.0f); }

        private void Update()
        {
            if (this.target == null) return;

            float t = Mathf.PerlinNoise(Time.unscaledTime * 0.7f, this.seed);
            float brightness = t > 0.72f ? 0.25f : 1.0f;
            this.target.material.color = this.baseColour * brightness;
        }
    }

    // Slides a transform along X at a constant height/depth, wrapping back
    // to the far side once it clears the visible area -- an elevated
    // train line (or a car's lane) rather than a true loop, which is
    // unnoticeable for something this far in the background. `speed` may
    // be negative (a car driving the other way down the street), so the
    // wrap check has to compare in whichever direction it's travelling --
    // a one-sided ">" check would snap a negative-speed mover to resetX
    // on its very first frame.
    private class Loop : MonoBehaviour
    {
        public float speed;
        public float resetX;
        public float wrapAtX;

        private void Update()
        {
            var p = this.transform.position;
            p.x += this.speed * Time.unscaledDeltaTime;

            bool past = this.speed >= 0.0f ? p.x > this.wrapAtX : p.x < this.wrapAtX;
            if (past) p.x = this.resetX;

            this.transform.position = p;
        }
    }

    // Carries a drone around a slow, level circle centred on `centre`.
    private class Patrol : MonoBehaviour
    {
        public Vector3 centre;
        public float radius;
        public float angularSpeed;
        public float phase;

        private void Update()
        {
            float t = Time.unscaledTime * this.angularSpeed + this.phase;
            var offset = new Vector3(Mathf.Cos(t), Mathf.Sin(t * 1.3f) * 0.2f, Mathf.Sin(t)) * this.radius;
            this.transform.position = this.centre + offset;
            this.transform.rotation = Quaternion.LookRotation(
                new Vector3(-Mathf.Sin(t), 0.0f, Mathf.Cos(t)), Vector3.up);
        }
    }
}
