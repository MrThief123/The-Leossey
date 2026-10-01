// COMP30019 - Graphics and Interaction
//
// Base class for the three casino station minigames. A minigame builds its
// board under a content root supplied by CasinoMinigameHost, then runs as a
// single coroutine. The host owns the chrome (title, frame, hint bar), the
// Q-to-leave key, and every piece of global state; a minigame only ever
// touches the fog through the injected controller.
//
// Everything here uses scaled time, so pressing Esc mid-game freezes the
// board behind the pause menu instead of letting it run on.
//
// Minigames must NOT start their own coroutines: the host stops the single
// Play() routine when the player walks away, and nested yields are what make
// that stop everything.

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class CasinoMinigame : MonoBehaviour
{
    public abstract string Title { get; }
    public abstract string Subtitle { get; }
    public abstract string ControlHint { get; }

    public bool Solved { get; protected set; }

    // Null when a minigame is launched from the editor test harness.
    public CasinoFogController Fog { get; set; }

    // Size of the content area the host hands over, for layout maths.
    public static readonly Vector2 ContentSize = new Vector2(1440.0f, 730.0f);

    // Mistakes allowed per game before the fog takes Leo. The host then
    // starts that game over; solved stations are never lost.
    public const int MaxMistakes = 4;

    public int Mistakes { get; private set; }
    public bool FoggedOut => Mistakes >= MaxMistakes;

    // A wrong answer: the fog closes in a little for this game.
    protected void Mistake()
    {
        Mistakes++;
        if (Fog != null) Fog.PulseClarity(-0.2f);
    }

    public abstract void Build(RectTransform root);
    public abstract IEnumerator Play();

    // Set by the Wait helpers below.
    protected Key PressedKey { get; private set; }

    // 1-based number of the digit key last pressed by WaitForDigit.
    protected int Digit { get; private set; }

    private static readonly Key[] DigitKeys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5,
        Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    private static readonly Key[] NumpadKeys =
    {
        Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5,
        Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
    };

    // 1..9 for a digit-row or numpad key, otherwise 0.
    protected static int DigitOf(Key key)
    {
        for (var i = 0; i < DigitKeys.Length; i++)
        {
            if (key == DigitKeys[i] || key == NumpadKeys[i]) return i + 1;
        }

        return 0;
    }

    protected static bool Pressed(Key key)
    {
        var keyboard = Keyboard.current;
        return keyboard != null && keyboard[key].wasPressedThisFrame;
    }

    protected IEnumerator WaitForDigit(int count)
    {
        while (true)
        {
            for (var i = 0; i < count; i++)
            {
                if (Pressed(DigitKeys[i]) || Pressed(NumpadKeys[i]))
                {
                    Digit = i + 1;
                    yield break;
                }
            }

            yield return null;
        }
    }

    protected IEnumerator WaitForAnyKey(params Key[] keys)
    {
        return WaitForAnyKeyOrTime(0.0f, keys);
    }

    // seconds <= 0 waits forever. PressedKey stays Key.None on timeout.
    protected IEnumerator WaitForAnyKeyOrTime(float seconds, params Key[] keys)
    {
        PressedKey = Key.None;

        for (var elapsed = 0.0f; seconds <= 0.0f || elapsed < seconds; elapsed += Time.deltaTime)
        {
            foreach (var key in keys)
            {
                if (!Pressed(key)) continue;
                PressedKey = key;
                yield break;
            }

            yield return null;
        }
    }

    protected static IEnumerator Tween(float duration, System.Action<float> step)
    {
        for (var t = 0.0f; t < duration; t += Time.deltaTime)
        {
            step(t / duration);
            yield return null;
        }

        step(1.0f);
    }

    protected static float Smooth(float t)
    {
        return t * t * (3.0f - 2.0f * t);
    }
}
