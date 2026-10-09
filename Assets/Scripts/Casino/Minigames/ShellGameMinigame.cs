// COMP30019 - Graphics and Interaction
//
// Station 1 - Shell Game (~30s). Three cups, one chip. Watch the chip get
// covered, follow the shuffle through the fog, press 1/2/3 for the cup you
// think hides it. A wrong pick counts as a mistake and replays the round.

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShellGameMinigame : CasinoMinigame
{
    public override string Title => "SHELL GAME";
    public override string Subtitle => "Keep your eye on the chip.";
    public override string ControlHint => "[1] [2] [3] Pick a cup";

    private static readonly int[] SwapsPerRound = { 3, 5, 7 };
    private static readonly float[] SecondsPerSwap = { 0.45f, 0.36f, 0.28f };

    private const float SlotSpacing = 380.0f;
    private const float CupRestY = -10.0f;
    private const float CupLift = 100.0f;
    private const float ChipY = -105.0f;

    private readonly RectTransform[] cups = new RectTransform[3];
    // Which of the three fixed slots (0 left, 1 middle, 2 right) each cup is in.
    private readonly int[] slotOfCup = new int[3];
    private RectTransform chip;
    private int chipCup;

    private TMP_Text roundLabel;
    private TMP_Text feedback;

    public override void Build(RectTransform root)
    {
        MinigameUI.Box(root, "Table", new Vector2(1100.0f, 260.0f), new Vector2(0.0f, -100.0f), MinigameUI.Mid);

        // Chip is created before the cups so they draw over it.
        chip = MinigameUI.Box(root, "Chip", new Vector2(90.0f, 90.0f), new Vector2(0.0f, ChipY),
            MinigameUI.Success, MinigameUI.Shape.Circle).rectTransform;
        MinigameUI.Box(chip, "Ring", new Vector2(58.0f, 58.0f), Vector2.zero, MinigameUI.Amber, MinigameUI.Shape.Circle);

        for (var i = 0; i < cups.Length; i++)
        {
            var cup = MinigameUI.Group(root, $"Cup{i}", new Vector2(240.0f, 300.0f), Vector2.zero);
            MinigameUI.Box(cup, "Body", new Vector2(240.0f, 300.0f), Vector2.zero, MinigameUI.Deep);
            MinigameUI.Box(cup, "Rim", new Vector2(240.0f, 28.0f), new Vector2(0.0f, 136.0f), MinigameUI.Accent);
            cups[i] = cup;
            slotOfCup[i] = i;

            MinigameUI.Label(root, $"Key{i}", $"[{i + 1}]", 40.0f, new Vector2(SlotX(i), -275.0f),
                new Vector2(200.0f, 50.0f), MinigameUI.Text);
        }

        roundLabel = MinigameUI.Label(root, "Round", "", 32.0f, new Vector2(560.0f, 330.0f),
            new Vector2(300.0f, 44.0f), MinigameUI.Text, TextAlignmentOptions.Right);
        feedback = MinigameUI.Label(root, "Feedback", "", 56.0f, new Vector2(0.0f, 305.0f),
            new Vector2(900.0f, 80.0f), MinigameUI.Success);

        ResetCups();
    }

    public override IEnumerator Play()
    {
        // Also swallows the interact press that opened the game.
        yield return new WaitForSeconds(0.5f);

        for (var round = 0; round < SwapsPerRound.Length; round++)
        {
            var won = false;
            while (!won)
            {
                roundLabel.text = $"ROUND {round + 1} / {SwapsPerRound.Length}";
                feedback.color = MinigameUI.Success;
                feedback.text = $"ROUND {round + 1}";
                yield return new WaitForSeconds(0.6f);

                ResetCups();
                chipCup = Random.Range(0, cups.Length);
                SyncChip();

                feedback.text = "WATCH";
                CasinoSfxBank.Play(CasinoSfxBank.Sfx.ShellStart);
                yield return LiftAll(true, 0.3f);
                yield return new WaitForSeconds(0.9f);
                yield return LiftAll(false, 0.4f);

                feedback.text = "";
                CasinoSfxBank.Play(CasinoSfxBank.Sfx.ShellShuffle);
                yield return Shuffle(SwapsPerRound[round], SecondsPerSwap[round]);
                yield return new WaitForSeconds(0.3f);

                feedback.text = "WHERE IS IT?";
                yield return WaitForDigit(cups.Length);
                var pickedSlot = Digit - 1;

                var pickedCup = CupInSlot(pickedSlot);
                won = pickedCup == chipCup;

                feedback.text = "";
                yield return LiftCup(pickedCup, true, 0.25f);
                if (!won) yield return LiftCup(chipCup, true, 0.25f);

                if (!won) Mistake();

                CasinoSfxBank.Play(won ? CasinoSfxBank.Sfx.Chaching : CasinoSfxBank.Sfx.Buzzer);

                feedback.color = won ? MinigameUI.Success : MinigameUI.Red;
                feedback.text = won ? "CORRECT" : "AGAIN";
                yield return new WaitForSeconds(1.1f);
            }
        }

        feedback.color = MinigameUI.Success;
        feedback.text = "THE CON IS BROKEN";
        CasinoSfxBank.Play(CasinoSfxBank.Sfx.GoodJobVoice);
        yield return new WaitForSeconds(1.2f);

        Solved = true;
    }

    private static float SlotX(int slot)
    {
        return (slot - 1) * SlotSpacing;
    }

    private int CupInSlot(int slot)
    {
        for (var i = 0; i < cups.Length; i++)
        {
            if (slotOfCup[i] == slot) return i;
        }

        return 0;
    }

    private void ResetCups()
    {
        for (var i = 0; i < cups.Length; i++)
        {
            slotOfCup[i] = i;
            cups[i].anchoredPosition = new Vector2(SlotX(i), CupRestY);
        }
    }

    // The chip follows whichever cup covers it, including the arc a cup takes
    // while swapping, so it never peeks out from under a raised cup.
    private void SyncChip()
    {
        var cup = cups[chipCup].anchoredPosition;
        chip.anchoredPosition = new Vector2(cup.x, ChipY + (cup.y - CupRestY));
    }

    private IEnumerator LiftAll(bool up, float seconds)
    {
        var from = cups[0].anchoredPosition.y;
        var to = up ? CupRestY + CupLift : CupRestY;

        yield return Tween(seconds, t =>
        {
            var y = Mathf.Lerp(from, to, Smooth(t));
            foreach (var cup in cups)
                cup.anchoredPosition = new Vector2(cup.anchoredPosition.x, y);
        });
    }

    private IEnumerator LiftCup(int index, bool up, float seconds)
    {
        var cup = cups[index];
        var from = cup.anchoredPosition.y;
        var to = up ? CupRestY + CupLift : CupRestY;

        yield return Tween(seconds, t =>
            cup.anchoredPosition = new Vector2(cup.anchoredPosition.x, Mathf.Lerp(from, to, Smooth(t))));
    }

    private IEnumerator Shuffle(int swaps, float secondsPerSwap)
    {
        var lastA = -1;
        var lastB = -1;

        for (var s = 0; s < swaps; s++)
        {
            // Two different slots, and never the identical pair twice running.
            int a, b;
            do
            {
                a = Random.Range(0, cups.Length);
                b = Random.Range(0, cups.Length);
            }
            while (a == b || (a == lastA && b == lastB) || (a == lastB && b == lastA));

            lastA = a;
            lastB = b;

            var cupA = CupInSlot(a);
            var cupB = CupInSlot(b);
            slotOfCup[cupA] = b;
            slotOfCup[cupB] = a;

            var fromA = SlotX(a);
            var toA = SlotX(b);

            // A passes in front (lifted), B passes behind (dipped), so they
            // arc past each other instead of sliding through.
            cups[cupA].SetAsLastSibling();

            yield return Tween(secondsPerSwap, t =>
            {
                var e = Smooth(t);
                var arc = Mathf.Sin(t * Mathf.PI);
                cups[cupA].anchoredPosition = new Vector2(Mathf.Lerp(fromA, toA, e), CupRestY + arc * 45.0f);
                cups[cupB].anchoredPosition = new Vector2(Mathf.Lerp(toA, fromA, e), CupRestY - arc * 25.0f);
                SyncChip();
            });
        }
    }
}
