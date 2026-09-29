// COMP30019 - Graphics and Interaction
//
// Play-mode shortcuts to launch a single casino minigame without walking Leo
// to the station. Enter play mode in Ep3_Casino, then pick one from
// COMP30019 > Test Minigame. Solving one here only logs; it does not advance
// the station order.

using UnityEditor;
using UnityEngine;

public static class CasinoMinigameTester
{
    [MenuItem("COMP30019/Test Minigame/1 - Shell Game")]
    private static void ShellGame() => Launch(0);

    [MenuItem("COMP30019/Test Minigame/2 - Dealer's Deck")]
    private static void DealersDeck() => Launch(1);

    [MenuItem("COMP30019/Test Minigame/3 - Rigged Slot")]
    private static void RiggedSlot() => Launch(2);

    [MenuItem("COMP30019/Test Minigame/1 - Shell Game", true)]
    private static bool ShellGameValid() => Application.isPlaying;

    [MenuItem("COMP30019/Test Minigame/2 - Dealer's Deck", true)]
    private static bool DealersDeckValid() => Application.isPlaying;

    [MenuItem("COMP30019/Test Minigame/3 - Rigged Slot", true)]
    private static bool RiggedSlotValid() => Application.isPlaying;

    private static void Launch(int index)
    {
        var fog = Object.FindFirstObjectByType<CasinoFogController>();
        CasinoMinigameHost.Open(index, fog, () => Debug.Log($"Minigame {index + 1} solved (test)."));
    }
}
