// COMP30019 - Graphics and Interaction
//
// Station 3 - EVA's Rigged Slot (~90s). The machine pretends to be random but
// its middle reel follows a hidden cycle. Read the pattern off the history
// strip, then call the next symbol four times. A wrong call counts as a
// mistake and the same call is asked for again, so the pattern keeps
// revealing itself.
//
// The cycle changes once mid-game ("THE MACHINE SHIFTS"). The second cycle is
// longer and its second pass swaps one symbol for the eye, so the player
// gets a longer look before being asked to predict it.
//
// The minigame also drives the fog: a dip while the reels spin (EVA fighting
// back) and a lift on every correct call, through CasinoFogController's
// transient pulse so the persistent clarity is never touched.

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RiggedSlotMinigame : CasinoMinigame
{
    public override string Title => "EVA'S SLOT MACHINE";
    public override string Subtitle => "It is not random. Break the pattern.";
    public override string ControlHint => "Watch: learn the pattern   Predict: [1-5] then [Space] pull lever";

    private const int Seven = 0, Bell = 1, Cherry = 2, Bar = 3, Eye = 4;
    private const int SymbolCount = 5;
    private const int HistorySlots = 8;

    private static readonly string[] SymbolNames = { "SEVEN", "BELL", "CHERRY", "BAR", "EYE" };

    // Phase 1: period three, readable straight off the history strip.
    private static readonly int[] CycleA = { Eye, Bell, Seven };

    // Phase 2: period four, but on the second pass the cherry becomes an eye.
    private static readonly int[] CycleB = { Bar, Cherry, Seven, Bell, Bar, Eye, Seven, Bell };

    private static readonly Key[] PredictKeys =
    {
        Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5,
        Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5,
        Key.Space
    };

    private const float LeverBaseY = -110.0f;
    private const float LeverUp = 170.0f;
    private const float LeverDown = 50.0f;

    private class Reel
    {
        public RectTransform[] Symbols = new RectTransform[SymbolCount];

        public void Show(int symbol)
        {
            for (var i = 0; i < Symbols.Length; i++)
                Symbols[i].gameObject.SetActive(i == symbol);
        }
    }

    private readonly Reel[] reels = new Reel[3];
    private readonly RectTransform[][] historySymbols = new RectTransform[HistorySlots][];
    private readonly Image[] buttons = new Image[SymbolCount];
    private readonly List<int> outcomes = new List<int>();

    private RectTransform cabinet;
    private RectTransform leverShaft;
    private RectTransform leverHead;
    private Image flash;
    private TMP_Text status;
    private TMP_Text progress;

    private int phase;
    private int phaseSpin;
    private int correctCalls;
    private int selection = -1;

    public override void Build(RectTransform root)
    {
        cabinet = MinigameUI.Box(root, "CabinetFrame", new Vector2(900.0f, 680.0f), new Vector2(-120.0f, -10.0f), MinigameUI.Accent).rectTransform;
        MinigameUI.Box(cabinet, "Cabinet", new Vector2(884.0f, 664.0f), Vector2.zero, MinigameUI.Deep);

        // Reels. Only the middle one is rigged, so it gets the bright frame.
        MinigameUI.Box(cabinet, "MiddleFrame", new Vector2(216.0f, 236.0f), new Vector2(0.0f, 200.0f), MinigameUI.Amber);
        for (var r = 0; r < reels.Length; r++)
        {
            var position = new Vector2((r - 1) * 240.0f, 200.0f);
            MinigameUI.Box(cabinet, $"Reel{r}", new Vector2(200.0f, 220.0f), position, MinigameUI.Panel);

            reels[r] = new Reel();
            for (var s = 0; s < SymbolCount; s++)
                reels[r].Symbols[s] = BuildSymbol(cabinet, s, position, 140.0f);

            reels[r].Show(Random.Range(0, SymbolCount));
        }

        MinigameUI.Label(cabinet, "HistoryTitle", "MIDDLE REEL HISTORY", 26.0f, new Vector2(0.0f, 62.0f),
            new Vector2(600.0f, 36.0f), MinigameUI.Text);
        for (var i = 0; i < HistorySlots; i++)
        {
            var slot = new Vector2((i - (HistorySlots - 1) * 0.5f) * 90.0f, 5.0f);
            MinigameUI.Box(cabinet, $"History{i}", new Vector2(74.0f, 74.0f), slot, MinigameUI.Mid);

            historySymbols[i] = new RectTransform[SymbolCount];
            for (var s = 0; s < SymbolCount; s++)
                historySymbols[i][s] = BuildSymbol(cabinet, s, slot, 54.0f);
        }

        for (var i = 0; i < SymbolCount; i++)
        {
            var position = new Vector2((i - 2) * 150.0f, -125.0f);
            buttons[i] = MinigameUI.Box(cabinet, $"Predict{i}", new Vector2(120.0f, 120.0f), position, MinigameUI.Mid);
            BuildSymbol(cabinet, i, position, 78.0f);
            MinigameUI.Label(cabinet, $"PredictKey{i}", $"[{i + 1}]", 32.0f, new Vector2(position.x, -208.0f),
                new Vector2(120.0f, 40.0f), MinigameUI.Text);
        }

        status = MinigameUI.Label(cabinet, "Status", "", 40.0f, new Vector2(0.0f, -282.0f),
            new Vector2(860.0f, 60.0f), MinigameUI.Success);

        // Last child so it draws over the whole cabinet.
        flash = MinigameUI.Box(cabinet, "Flash", new Vector2(884.0f, 664.0f), Vector2.zero,
            MinigameUI.Success, MinigameUI.Shape.Rect);
        flash.color = new Color(1.0f, 1.0f, 1.0f, 0.0f);

        BuildLever(root);

        progress = MinigameUI.Label(root, "Progress", "", 32.0f, new Vector2(540.0f, 335.0f),
            new Vector2(340.0f, 44.0f), MinigameUI.Text, TextAlignmentOptions.Right);

        UpdateProgress();
        RefreshHistory();
        RefreshButtons(-1);
    }

    public override IEnumerator Play()
    {
        // Also swallows the interact press that opened the game.
        yield return new WaitForSeconds(0.5f);

        status.text = "EVA SAYS THE MACHINE IS PURE LUCK.";
        yield return new WaitForSeconds(2.0f);
        status.text = "IT IS LYING. WATCH THE MIDDLE REEL.";
        yield return new WaitForSeconds(2.0f);

        for (var i = 0; i < 4; i++) yield return ObserveSpin(i, 4);
        yield return PredictionRound(2);

        yield return Shift();

        for (var i = 0; i < 6; i++) yield return ObserveSpin(i, 6);
        yield return PredictionRound(2);

        status.color = MinigameUI.Success;
        status.text = "THE MACHINE JAMS. THE EYE CLOSES.";
        if (Fog != null) Fog.PulseClarity(0.3f);
        yield return new WaitForSeconds(2.2f);

        Solved = true;
    }

    // ---- Phases --------------------------------------------------------

    private IEnumerator ObserveSpin(int index, int total)
    {
        status.color = MinigameUI.Success;
        status.text = $"WATCH  {index + 1} / {total}  —  the machine is rigged, learn its pattern";
        yield return new WaitForSeconds(1.5f);

        var outcome = NextOutcome();
        yield return SpinReels(outcome);
        Log(outcome);

        status.text = SymbolNames[outcome];
        yield return new WaitForSeconds(0.6f);
    }

    private IEnumerator PredictionRound(int needed)
    {
        var done = 0;

        while (done < needed)
        {
            selection = -1;
            RefreshButtons(-1);
            status.color = MinigameUI.Success;
            status.text = "PREDICT THE NEXT MIDDLE SYMBOL: press 1\u20135";

            while (true)
            {
                yield return WaitForAnyKey(PredictKeys);

                var digit = DigitOf(PressedKey);
                if (digit >= 1 && digit <= SymbolCount)
                {
                    selection = digit - 1;
                    RefreshButtons(selection);
                    status.text = $"{SymbolNames[selection]}?   [SPACE] PULL THE LEVER";
                }
                else if (PressedKey == Key.Space && selection >= 0)
                {
                    break;
                }
            }

            var outcome = NextOutcome();
            yield return SpinReels(outcome);
            Log(outcome);

            var correct = outcome == selection;
            buttons[outcome].color = MinigameUI.Success;
            if (!correct) buttons[selection].color = MinigameUI.Red;

            if (correct)
            {
                done++;
                correctCalls++;
                UpdateProgress();
                CasinoSfxBank.Play(CasinoSfxBank.Sfx.Payout);
                if (Fog != null) Fog.PulseClarity(0.35f);
                status.color = MinigameUI.Success;
                status.text = "CORRECT";
            }
            else
            {
                Mistake();
                CasinoSfxBank.Play(CasinoSfxBank.Sfx.Buzzer);
                status.color = MinigameUI.Red;
                status.text = $"IT WAS {SymbolNames[outcome]}. AGAIN.";
            }

            yield return new WaitForSeconds(1.2f);
        }
    }

    private IEnumerator Shift()
    {
        status.color = MinigameUI.Red;
        status.text = "THE MACHINE SHIFTS";
        if (Fog != null) Fog.PulseClarity(-0.5f);

        // Three quick glitch flashes.
        for (var i = 0; i < 3; i++)
        {
            yield return Tween(0.4f, t =>
                flash.color = new Color(1.0f, 1.0f, 1.0f, 0.55f * (1.0f - t)));
        }

        outcomes.Clear();
        RefreshHistory();

        phase = 1;
        phaseSpin = 0;

        status.color = MinigameUI.Success;
        status.text = "IT HAS A NEW PATTERN. WATCH AGAIN.";
        yield return new WaitForSeconds(1.6f);
    }

    // ---- Machine -------------------------------------------------------

    private int NextOutcome()
    {
        var step = phaseSpin++;
        return phase == 0 ? CycleA[step % CycleA.Length] : CycleB[step % CycleB.Length];
    }

    private IEnumerator SpinReels(int middleResult)
    {
        if (Fog != null) Fog.PulseClarity(-0.25f);
        CasinoSfxBank.Play(CasinoSfxBank.Sfx.SlotCrank);

        var stopAt = new[] { 0.75f, 1.30f, 1.00f };
        var final = new[] { Random.Range(0, SymbolCount), middleResult, Random.Range(0, SymbolCount) };
        var landed = new bool[3];
        var flip = 0.0f;

        for (var t = 0.0f; t < 1.4f; t += Time.deltaTime)
        {
            SetLever(t);
            flip -= Time.deltaTime;

            for (var r = 0; r < reels.Length; r++)
            {
                if (t >= stopAt[r])
                {
                    if (landed[r]) continue;
                    landed[r] = true;
                    reels[r].Show(final[r]);
                }
                else if (flip <= 0.0f)
                {
                    reels[r].Show(Random.Range(0, SymbolCount));
                }
            }

            if (flip <= 0.0f) flip = 0.07f;
            yield return null;
        }

        SetLever(1.0f);
        for (var r = 0; r < reels.Length; r++) reels[r].Show(final[r]);

        var landedSymbol = reels[1].Symbols[middleResult];
        yield return Tween(0.25f, t => landedSymbol.localScale = Vector3.one * (140.0f / 100.0f) * (1.0f + 0.2f * Mathf.Sin(t * Mathf.PI)));
    }

    private void SetLever(float t)
    {
        float pull;
        if (t < 0.18f) pull = t / 0.18f;
        else if (t < 0.45f) pull = 1.0f - (t - 0.18f) / 0.27f;
        else pull = 0.0f;

        var length = Mathf.Lerp(LeverUp, LeverDown, Smooth(Mathf.Clamp01(pull)));
        leverShaft.sizeDelta = new Vector2(24.0f, length);
        leverHead.anchoredPosition = new Vector2(leverHead.anchoredPosition.x, LeverBaseY + length + 12.0f);
    }

    private void Log(int outcome)
    {
        outcomes.Add(outcome);
        RefreshHistory();
    }

    // ---- Visuals -------------------------------------------------------

    private void BuildLever(RectTransform root)
    {
        const float x = 430.0f;

        MinigameUI.Box(root, "LeverBase", new Vector2(90.0f, 34.0f), new Vector2(x, LeverBaseY - 17.0f), MinigameUI.Deep);

        var shaft = MinigameUI.Box(root, "LeverShaft", new Vector2(24.0f, LeverUp), new Vector2(x, LeverBaseY),
            new Color(0.70f, 0.70f, 0.78f), MinigameUI.Shape.Rect);
        leverShaft = shaft.rectTransform;
        leverShaft.pivot = new Vector2(0.5f, 0.0f);

        leverHead = MinigameUI.Box(root, "LeverHead", new Vector2(76.0f, 76.0f),
            new Vector2(x, LeverBaseY + LeverUp + 12.0f), MinigameUI.Red, MinigameUI.Shape.Circle).rectTransform;
    }

    private void UpdateProgress()
    {
        progress.text = $"Correct predictions: {correctCalls} / 4";
    }

    private void RefreshButtons(int selected)
    {
        for (var i = 0; i < buttons.Length; i++)
            buttons[i].color = i == selected ? MinigameUI.Accent : MinigameUI.Mid;
    }

    private void RefreshHistory()
    {
        for (var i = 0; i < HistorySlots; i++)
        {
            var index = outcomes.Count - HistorySlots + i;
            for (var s = 0; s < SymbolCount; s++)
                historySymbols[i][s].gameObject.SetActive(index >= 0 && outcomes[index] == s);
        }
    }

    // Symbols are drawn in a 100x100 box and scaled, all from primitives and
    // colour-first so they stay readable through the fog.
    private static RectTransform BuildSymbol(Transform parent, int symbol, Vector2 position, float size)
    {
        var root = MinigameUI.Group(parent, SymbolNames[symbol], new Vector2(100.0f, 100.0f), position);
        root.localScale = Vector3.one * (size / 100.0f);

        switch (symbol)
        {
            case Seven:
                MinigameUI.Box(root, "Body", new Vector2(100.0f, 100.0f), Vector2.zero, new Color(0.75f, 0.85f, 1.0f));
                MinigameUI.Label(root, "Seven", "7", 88.0f, Vector2.zero, new Vector2(100.0f, 100.0f), MinigameUI.Ink);
                break;

            case Bell:
                MinigameUI.Box(root, "Body", new Vector2(88.0f, 88.0f), new Vector2(0.0f, 4.0f), MinigameUI.Amber, MinigameUI.Shape.Circle);
                MinigameUI.Box(root, "Clapper", new Vector2(28.0f, 28.0f), new Vector2(0.0f, -42.0f), new Color(0.72f, 0.42f, 0.10f), MinigameUI.Shape.Circle);
                MinigameUI.Box(root, "Shine", new Vector2(18.0f, 18.0f), new Vector2(-22.0f, 26.0f), new Color(1.0f, 0.92f, 0.70f), MinigameUI.Shape.Circle);
                break;

            case Cherry:
            {
                var stemColour = new Color(0.30f, 0.68f, 0.34f);
                var left = MinigameUI.Box(root, "StemL", new Vector2(8.0f, 52.0f), new Vector2(-10.0f, 24.0f), stemColour, MinigameUI.Shape.Rect);
                var right = MinigameUI.Box(root, "StemR", new Vector2(8.0f, 52.0f), new Vector2(10.0f, 24.0f), stemColour, MinigameUI.Shape.Rect);
                left.rectTransform.localEulerAngles = new Vector3(0.0f, 0.0f, 20.0f);
                right.rectTransform.localEulerAngles = new Vector3(0.0f, 0.0f, -20.0f);
                MinigameUI.Box(root, "CherryL", new Vector2(52.0f, 52.0f), new Vector2(-24.0f, -16.0f), MinigameUI.Red, MinigameUI.Shape.Circle);
                MinigameUI.Box(root, "CherryR", new Vector2(52.0f, 52.0f), new Vector2(24.0f, -16.0f), MinigameUI.Red, MinigameUI.Shape.Circle);
                break;
            }

            case Bar:
                MinigameUI.Box(root, "Body", new Vector2(100.0f, 38.0f), Vector2.zero, MinigameUI.CardFace);
                MinigameUI.Box(root, "Line", new Vector2(84.0f, 8.0f), Vector2.zero, MinigameUI.Ink, MinigameUI.Shape.Rect);
                break;

            default:
                MinigameUI.Box(root, "Iris", new Vector2(96.0f, 96.0f), Vector2.zero, MinigameUI.Accent, MinigameUI.Shape.Circle);
                MinigameUI.Box(root, "Pupil", new Vector2(50.0f, 50.0f), Vector2.zero, MinigameUI.Ink, MinigameUI.Shape.Circle);
                MinigameUI.Box(root, "Glint", new Vector2(14.0f, 14.0f), new Vector2(8.0f, 10.0f), Color.white, MinigameUI.Shape.Circle);
                break;
        }

        return root;
    }
}
