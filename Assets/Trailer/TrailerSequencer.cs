// COMP30019 - Graphics and Interaction

using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Plays the staged Trailer_* scenes back to back in the Editor. The scenes
// are deliberately not in Build Settings, so this loads them by path with the
// Editor's play-mode loader; it only works in the Editor (for recording).
public class TrailerSequencer : MonoBehaviour
{
    public string[] scenePaths;
    public bool loopAll;

    // Seconds trimmed off the end of every shot (hard cuts between scenes).
    public float trimEnd;

    public bool finished;
    public int index;

    public bool recording;
    public int framesWritten;
    public int recWidth = 1920, recHeight = 1080, recFps = 60;
    private RenderTexture recRt;

    private IEnumerator Start()
    {
        DontDestroyOnLoad(this.gameObject);
        do
        {
            for (this.index = 0; this.index < this.scenePaths.Length; this.index++)
            {
                yield return this.PlayOne(this.scenePaths[this.index]);
            }
        }
        while (this.loopAll);
        this.finished = true;
        if (this.recording) { Time.captureFramerate = 0; this.recording = false; }
    }

    private IEnumerator PlayOne(string path)
    {
#if UNITY_EDITOR
        AsyncOperation op = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
        yield return op;
        yield return null;
        TrailerRig rig = FindFirstObjectByType<TrailerRig>();
        if (rig == null) yield break;
        rig.loop = false;
        rig.time = 0.0f;
        while (rig != null && rig.time < rig.duration - this.trimEnd - 0.001f) yield return null;
#else
        yield break;
#endif
    }

    // Editor tooling: render every frame of the whole sequence at a fixed
    // frame rate into numbered JPGs (encoded to mp4 outside Unity).
    public void StartRecording(string dir)
    {
        Directory.CreateDirectory(dir);
        this.recording = true;
        Time.captureFramerate = this.recFps;
        this.recRt = new RenderTexture(this.recWidth, this.recHeight, 24, RenderTextureFormat.ARGB32);
        this.recRt.antiAliasing = 4;
        this.StartCoroutine(this.RecordLoop(dir));
    }

    private IEnumerator RecordLoop(string dir)
    {
        Texture2D tex = new Texture2D(this.recWidth, this.recHeight, TextureFormat.RGB24, false);
        while (!this.finished)
        {
            yield return new WaitForEndOfFrame();
            TrailerRig rig = FindFirstObjectByType<TrailerRig>();
            if (rig == null || rig.cam == null) continue;
            if (rig.cam.targetTexture != this.recRt)
            {
                rig.cam.targetTexture = this.recRt;
                continue;
            }
            RenderTexture.active = this.recRt;
            tex.ReadPixels(new Rect(0, 0, this.recWidth, this.recHeight), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(dir, "frame_" + this.framesWritten.ToString("00000") + ".jpg"), tex.EncodeToJPG(96));
            this.framesWritten++;
        }
        Destroy(tex);
    }

    // Editor tooling: grab review stills at a fixed interval.
    public void CaptureEvery(string dir, float every)
    {
        this.StartCoroutine(this.Capture(dir, every));
    }

    private IEnumerator Capture(string dir, float every)
    {
        Directory.CreateDirectory(dir);
        yield return new WaitForSecondsRealtime(5.0f);
        int n = 0;
        while (!this.finished)
        {
            yield return new WaitForEndOfFrame();
            Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(dir, "seq_" + (n++).ToString("00") + "_s" + this.index + ".png"), tex.EncodeToPNG());
            Destroy(tex);
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < every && !this.finished) yield return null;
        }
    }
}
