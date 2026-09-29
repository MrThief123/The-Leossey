// COMP30019 - Graphics and Interaction
//
// Owns the full-screen overlay the casino minigames play in. Built on first
// use, lives in the casino scene only (no DontDestroyOnLoad), so a scene
// reload takes it down with everything else.
//
// The canvas sits BELOW the fog canvas on purpose: the fog is a screen-space
// overlay at sortingOrder -10, so anything drawn beneath it ends up under the
// mind-fog. That is the whole trick behind "the fog is still over the
// minigame".

using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CasinoMinigameHost : MonoBehaviour
{
    // FogCanvas is -10 (CasinoSceneSetup) and the HUD is 0. Leaving this at
    // the default 0 would draw the minigame over the fog and silently break
    // the requirement.
    private const int SortingOrder = -20;

    private static CasinoMinigameHost instance;

    public static bool IsOpen { get; private set; }

    private GameObject canvasObject;
    private RectTransform frame;
    private TMP_Text title;
    private TMP_Text subtitle;
    private TMP_Text hint;

    private CasinoMinigame current;
    private GameObject contentObject;
    private Coroutine routine;
    private CasinoFogController fog;
    private Action onSolved;

    // Fog controller may be null (the editor test harness can run without one).
    public static void Open(int stationIndex, CasinoFogController fogController, Action solvedCallback)
    {
        if (IsOpen) return;

        if (instance == null) instance = Build();
        instance.Begin(stationIndex, fogController, solvedCallback);
    }

    private static CasinoMinigameHost Build()
    {
        var root = new GameObject("CasinoMinigameHost");
        var host = root.AddComponent<CasinoMinigameHost>();

        var canvasObject = new GameObject("MinigameCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(root.transform, false);
        host.canvasObject = canvasObject;

        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SortingOrder;

        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920.0f, 1080.0f);
        scaler.matchWidthOrHeight = 0.5f;

        var scrim = MinigameUI.Box(canvasObject.transform, "Scrim", Vector2.zero, Vector2.zero,
            MinigameUI.Scrim, MinigameUI.Shape.Rect);
        MinigameUI.Stretch(scrim.rectTransform);

        MinigameUI.Box(canvasObject.transform, "FrameBorder", new Vector2(1480.0f, 920.0f), Vector2.zero,
            MinigameUI.Accent);
        host.frame = MinigameUI.Box(canvasObject.transform, "Frame", new Vector2(1464.0f, 904.0f), Vector2.zero,
            new Color(0.06f, 0.04f, 0.11f, 0.94f)).rectTransform;

        host.title = MinigameUI.Label(host.frame, "Title", "", 64.0f,
            new Vector2(0.0f, 405.0f), new Vector2(1400.0f, 80.0f), MinigameUI.Accent);
        host.subtitle = MinigameUI.Label(host.frame, "Subtitle", "", 30.0f,
            new Vector2(0.0f, 350.0f), new Vector2(1400.0f, 44.0f), MinigameUI.Text);
        host.hint = MinigameUI.Label(host.frame, "Hint", "", 28.0f,
            new Vector2(0.0f, -415.0f), new Vector2(1400.0f, 44.0f), MinigameUI.Text);

        canvasObject.SetActive(false);
        return host;
    }

    private void Begin(int stationIndex, CasinoFogController fogController, Action solvedCallback)
    {
        fog = fogController;
        onSolved = solvedCallback;

        var content = MinigameUI.Group(frame, "Content", CasinoMinigame.ContentSize, new Vector2(0.0f, -25.0f));
        contentObject = content.gameObject;

        switch (stationIndex)
        {
            case 0: current = contentObject.AddComponent<ShellGameMinigame>(); break;
            case 1: current = contentObject.AddComponent<DealersDeckMinigame>(); break;
            default: current = contentObject.AddComponent<RiggedSlotMinigame>(); break;
        }

        current.Fog = fog;
        current.Build(content);

        title.text = current.Title;
        subtitle.text = current.Subtitle;
        hint.text = current.ControlHint + "     [Q] Walk away";

        canvasObject.SetActive(true);

        IsOpen = true;
        PlayerController.InputSuspended = true;
        HUD.SetChromeVisible(false);
        if (fog != null) fog.SetMinigameActive(true);

        routine = StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        yield return current.Play();

        // Clear before closing so Close() does not try to stop the routine
        // it is being called from.
        routine = null;
        Close(current.Solved);
    }

    private void Update()
    {
        if (!IsOpen) return;

        // Ignored while the pause menu is up, or Q would leave the game
        // behind the menu.
        if (Time.timeScale <= 0.0f) return;

        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.qKey.wasPressedThisFrame) Close(false);
    }

    private void Close(bool solved)
    {
        if (!IsOpen) return;

        if (routine != null) StopCoroutine(routine);
        routine = null;

        Destroy(contentObject);
        contentObject = null;
        current = null;
        canvasObject.SetActive(false);

        var callback = onSolved;
        onSolved = null;

        ReleaseGlobals();
        StartCoroutine(ReleaseInput());

        if (solved) callback?.Invoke();
    }

    private void ReleaseGlobals()
    {
        IsOpen = false;
        HUD.SetChromeVisible(true);
        if (fog != null) fog.SetMinigameActive(false);
    }

    // One frame late: the key that closed the game must not also reach the
    // player as an interact press.
    private IEnumerator ReleaseInput()
    {
        yield return null;
        PlayerController.InputSuspended = false;
    }

    // A scene reload mid-minigame must never leave Leo frozen or the HUD hidden.
    private void OnDisable()
    {
        if (!IsOpen) return;
        ReleaseGlobals();
        PlayerController.InputSuspended = false;
    }

    private void OnDestroy()
    {
        if (instance == this) instance = null;
    }
}
