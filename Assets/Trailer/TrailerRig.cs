// COMP30019 - Graphics and Interaction

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

// Drives one staged trailer shot (Trailer_* scenes). Everything is a pure
// function of a single clock, so the shot can be scrubbed, looped or recorded
// without any state to reset. These scenes are for the Milestone 3 gameplay
// video only and are not in Build Settings.
public class TrailerRig : MonoBehaviour
{
    public enum Ease { Linear, InOut, Out, In }

    [Serializable]
    public class CamShot
    {
        public float t0, t1;
        public Vector3 posA, posB, lookA, lookB;
        public Transform follow;
        public float fovA = 40.0f, fovB = 40.0f;
        public float rollA, rollB;
        public Ease ease = Ease.InOut;
        public float shake;
    }

    [Serializable]
    public class Move
    {
        public Transform target;
        public float t0, t1;
        public bool pos, rot, scale, hold = true;
        public Vector3 posA, posB, eulA, eulB, scaleA, scaleB;
        public Ease ease = Ease.InOut;
    }

    [Serializable]
    public class Pose
    {
        public Transform bone;
        public float t0, t1;
        public bool local, hold = true;
        public Quaternion rotA = Quaternion.identity, rotB = Quaternion.identity;
        public Ease ease = Ease.InOut;
    }

    [Serializable]
    public class Toggle
    {
        public GameObject go;
        public float on, off = 9999.0f;
    }

    [Serializable]
    public class LightAnim
    {
        public Light light;
        public float t0, t1, intA, intB;
        public float flickerAmp, flickerFreq = 12.0f, seed;
    }

    [Serializable]
    public class Glow
    {
        public Renderer renderer;
        public float t0, t1;
        [ColorUsage(false, true)] public Color a, b;

        // Above zero, the glow cuts out in short irregular blinks between t0
        // and t1, like a faulty screen. Zero is a plain fade from a to b.
        // The blinks run on real time, not the shot clock, so they keep going
        // over a frozen last frame.
        public float flickerFreq;
    }

    [Serializable]
    public class Spawn
    {
        public GameObject prefab;
        public Vector3 pos, eul;
        public float t, end = 9999.0f;
        [NonSerialized] public GameObject instance;
        [NonSerialized] public bool fired;
    }

    [Serializable]
    public class TextKey
    {
        public TMP_Text text;
        public float t;
        public string value;
        public Color color = Color.white;
    }

    [Serializable]
    public class Hit
    {
        public float t, amp;
    }

    public Camera cam;
    public float duration = 3.0f;
    public bool loop = true;
    public List<CamShot> shots = new List<CamShot>();
    public List<Move> moves = new List<Move>();
    public List<Pose> poses = new List<Pose>();
    public List<Toggle> toggles = new List<Toggle>();
    public List<LightAnim> lights = new List<LightAnim>();
    public List<Glow> glows = new List<Glow>();
    public List<Spawn> spawns = new List<Spawn>();
    public List<Hit> hits = new List<Hit>();
    public List<TextKey> textKeys = new List<TextKey>();
    public List<Transform> spinners = new List<Transform>();
    public float spinSpeed = 1080.0f;

    // From this clock time the camera renders nothing (a clean hard cut to black).
    public float blackoutAt = 9999.0f;
    private int baseMask = -1;
    private CameraClearFlags baseFlags;
    private Color baseBg;

    public float time;
    public bool scrub;
    public bool stillsDone;

    private void Update()
    {
        foreach (Transform s in this.spinners)
        {
            if (s != null) s.Rotate(0.0f, this.spinSpeed * Time.deltaTime, 0.0f, Space.Self);
        }

        if (this.scrub) return;

        this.time += Time.deltaTime;
        if (this.time > this.duration)
        {
            this.time = this.loop ? this.time - this.duration : this.duration;
        }
    }

    private void LateUpdate()
    {
        this.Apply(this.time);
    }

    private static float E(Ease e, float x)
    {
        x = Mathf.Clamp01(x);
        switch (e)
        {
            case Ease.InOut: return x * x * (3.0f - 2.0f * x);
            case Ease.Out: return 1.0f - Mathf.Pow(1.0f - x, 3.0f);
            case Ease.In: return x * x * x;
            default: return x;
        }
    }

    private static float Frac(float t, float t0, float t1)
    {
        return t1 > t0 ? (t - t0) / (t1 - t0) : (t >= t0 ? 1.0f : 0.0f);
    }

    private void Apply(float t)
    {
        foreach (Move m in this.moves)
        {
            if (m.target == null || (t < m.t0 && !m.hold)) continue;
            float e = E(m.ease, Frac(t, m.t0, m.t1));
            if (m.pos) m.target.position = Vector3.Lerp(m.posA, m.posB, e);
            if (m.rot) m.target.rotation = Quaternion.Euler(Vector3.Lerp(m.eulA, m.eulB, e));
            if (m.scale) m.target.localScale = Vector3.Lerp(m.scaleA, m.scaleB, e);
        }

        foreach (Pose p in this.poses)
        {
            if (p.bone == null || (t < p.t0 && !p.hold)) continue;
            Quaternion q = Quaternion.Slerp(p.rotA, p.rotB, E(p.ease, Frac(t, p.t0, p.t1)));
            if (p.local) p.bone.localRotation = q; else p.bone.rotation = q;
        }

        foreach (Toggle g in this.toggles)
        {
            if (g.go != null) g.go.SetActive(t >= g.on && t < g.off);
        }

        foreach (LightAnim l in this.lights)
        {
            if (l.light == null) continue;
            float v = Mathf.Lerp(l.intA, l.intB, Frac(t, l.t0, l.t1));
            if (l.flickerAmp > 0.0f)
            {
                v *= 1.0f + l.flickerAmp * (Mathf.PerlinNoise(t * l.flickerFreq, l.seed) - 0.5f) * 2.0f;
            }
            l.light.intensity = Mathf.Max(0.0f, v);
        }

        foreach (Glow g in this.glows)
        {
            if (g.renderer == null) continue;
            Material mat = g.renderer.material;
            mat.EnableKeyword("_EMISSION");
            Color c = Color.Lerp(g.a, g.b, Frac(t, g.t0, g.t1));
            bool flickering = g.flickerFreq > 0.0f && t >= g.t0 && t < g.t1;
            if (flickering && Mathf.PerlinNoise(Time.unscaledTime * g.flickerFreq, 0.37f) < 0.3f) c = Color.black;
            mat.SetColor("_EmissionColor", c);
        }

        foreach (TextKey k in this.textKeys)
        {
            if (k.text == null || t < k.t) continue;
            if (k.text.text != k.value) k.text.text = k.value;
            k.text.color = k.color;
        }

        foreach (Spawn s in this.spawns)
        {
            bool shouldExist = t >= s.t && t < s.end;
            if (shouldExist && !s.fired)
            {
                s.fired = true;
                s.instance = Instantiate(s.prefab, s.pos, Quaternion.Euler(s.eul));
            }
            else if (!shouldExist && s.fired)
            {
                s.fired = false;
                if (s.instance != null) Destroy(s.instance);
            }
        }

        this.ApplyCamera(t);
    }

    private void ApplyCamera(float t)
    {
        if (this.cam == null || this.shots.Count == 0) return;
        if (this.baseMask < 0)
        {
            this.baseMask = this.cam.cullingMask;
            this.baseFlags = this.cam.clearFlags;
            this.baseBg = this.cam.backgroundColor;
        }

        bool black = t >= this.blackoutAt;
        this.cam.cullingMask = black ? 0 : this.baseMask;
        if (black)
        {
            this.cam.clearFlags = CameraClearFlags.SolidColor;
            this.cam.backgroundColor = Color.black;
        }
        else
        {
            this.cam.clearFlags = this.baseFlags;
            this.cam.backgroundColor = this.baseBg;
        }

        CamShot shot = this.shots[0];
        foreach (CamShot s in this.shots)
        {
            if (s.t0 <= t) shot = s;
        }

        float e = E(shot.ease, Frac(t, shot.t0, shot.t1));
        Vector3 pos = Vector3.Lerp(shot.posA, shot.posB, e);
        Vector3 look = Vector3.Lerp(shot.lookA, shot.lookB, e);
        if (shot.follow != null) look += shot.follow.position;

        float amp = shot.shake;
        foreach (Hit h in this.hits)
        {
            if (t >= h.t) amp += h.amp * Mathf.Exp(-(t - h.t) * 9.0f);
        }

        Quaternion rot = Quaternion.LookRotation((look - pos).normalized, Vector3.up);
        rot *= Quaternion.Euler(0.0f, 0.0f, Mathf.Lerp(shot.rollA, shot.rollB, e));
        if (amp > 0.0f)
        {
            float nx = Mathf.PerlinNoise(t * 31.0f, 1.3f) - 0.5f;
            float ny = Mathf.PerlinNoise(t * 29.0f, 7.7f) - 0.5f;
            float nr = Mathf.PerlinNoise(t * 23.0f, 3.1f) - 0.5f;
            pos += rot * new Vector3(nx, ny, 0.0f) * amp * 2.0f;
            rot *= Quaternion.Euler(0.0f, 0.0f, nr * amp * 60.0f);
        }

        this.cam.transform.SetPositionAndRotation(pos, rot);
        this.cam.fieldOfView = Mathf.Lerp(shot.fovA, shot.fovB, e);
    }

    // Used by the editor tooling to grab review stills at given clock times.
    public void CaptureStills(string dir, string label, float[] times)
    {
        this.StartCoroutine(this.Stills(dir, label, times));
    }

    private IEnumerator Stills(string dir, string label, float[] times)
    {
        this.scrub = true;
        Directory.CreateDirectory(dir);
        // Shaders compile asynchronously on first play; wait so stills aren't pink/cyan.
        this.time = times[0];
        yield return new WaitForSecondsRealtime(5.0f);
        foreach (float t in times)
        {
            this.time = t;
            for (int i = 0; i < 4; i++) yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(dir, label + "_" + t.ToString("0.00") + ".png"), tex.EncodeToPNG());
            Destroy(tex);
        }
        this.stillsDone = true;
    }
}
