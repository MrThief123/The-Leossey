// COMP30019 - Graphics and Interaction
//
// Station 2 - The Dealer's Deck (~60s). Blackjack against EVA, with a twist:
// the shoe shows the next cards on the right, dimmed so the fog half-swallows
// them. Win three hands to solve. A lost hand counts as a mistake.
//
// The ramp: the dealer keeps drawing to a higher total each hand (17, 18,
// then 19) and the preview shrinks from two cards to one, so later hands
// have to be committed to on thinner information.

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DealersDeckMinigame : CasinoMinigame
{
    public override string Title => "THE DEALER'S DECK";
    public override string Subtitle => "Read the shoe. Beat the house three times.";
    public override string ControlHint => "[H] Hit   [S] Stand   [Space] Next hand";

    private const int HandsToWin = 3;
    private const int ShoeSize = 16;

    // From this hand on, a player who is still short gets a stacked deal so
    // bad luck can never blow out the time budget.
    private const int SafetyValveHand = 7;

    private struct Card
    {
        public int Rank;   // 1 = ace, 11-13 = J Q K
        public int Suit;   // 0 red circle, 1 red diamond, 2 dark circle, 3 dark square

        public Card(int rank, int suit)
        {
            Rank = rank;
            Suit = suit;
        }
    }

    private class CardView
    {
        public RectTransform Root;
        public TMP_Text Rank;
        public Image PipCircle;
        public Image PipRect;
        public GameObject Back;
        public float Scale;
    }

    private readonly List<Card> shoe = new List<Card>();
    private readonly List<Card> playerHand = new List<Card>();
    private readonly List<Card> dealerHand = new List<Card>();
    private readonly List<CardView> playerViews = new List<CardView>();
    private readonly List<CardView> dealerViews = new List<CardView>();
    private readonly CardView[] previewViews = new CardView[2];

    private RectTransform felt;
    private TMP_Text playerTotal;
    private TMP_Text dealerTotal;
    private TMP_Text status;
    private TMP_Text tally;
    private TMP_Text rule;
    private TMP_Text shoeCount;

    private const float PlayerRowY = -165.0f;
    private const float DealerRowY = 165.0f;

    private int handNumber;
    private int wins;
    private int threshold = 17;
    private int previewCount = 2;
    private bool dealerHoleHidden;

    public override void Build(RectTransform root)
    {
        felt = MinigameUI.Box(root, "Felt", new Vector2(1100.0f, 620.0f), new Vector2(-110.0f, -10.0f), MinigameUI.Mid).rectTransform;

        dealerTotal = MinigameUI.Label(felt, "DealerTotal", "", 40.0f, new Vector2(-450.0f, DealerRowY),
            new Vector2(190.0f, 120.0f), MinigameUI.Text);
        playerTotal = MinigameUI.Label(felt, "PlayerTotal", "", 40.0f, new Vector2(-450.0f, PlayerRowY),
            new Vector2(190.0f, 120.0f), MinigameUI.Text);
        status = MinigameUI.Label(felt, "Status", "", 44.0f, Vector2.zero,
            new Vector2(1040.0f, 80.0f), MinigameUI.Success);

        var shoePanel = MinigameUI.Box(root, "Shoe", new Vector2(220.0f, 620.0f), new Vector2(560.0f, -10.0f), MinigameUI.Deep).rectTransform;
        MinigameUI.Label(shoePanel, "ShoeTitle", "SHOE", 32.0f, new Vector2(0.0f, 270.0f),
            new Vector2(200.0f, 44.0f), MinigameUI.Accent);
        shoeCount = MinigameUI.Label(shoePanel, "ShoeCount", "", 26.0f, new Vector2(0.0f, -268.0f),
            new Vector2(200.0f, 40.0f), MinigameUI.Text);

        // Dimmed as a group so the fog has to do the rest.
        var previews = MinigameUI.Group(shoePanel, "Previews", new Vector2(220.0f, 620.0f), Vector2.zero);
        previews.gameObject.AddComponent<CanvasGroup>().alpha = 0.4f;
        previewViews[0] = MakeCard(previews, new Vector2(0.0f, 85.0f), 0.75f);
        previewViews[1] = MakeCard(previews, new Vector2(0.0f, -125.0f), 0.75f);

        tally = MinigameUI.Label(root, "Tally", "", 32.0f, new Vector2(560.0f, 335.0f),
            new Vector2(300.0f, 44.0f), MinigameUI.Text, TextAlignmentOptions.Right);
        rule = MinigameUI.Label(root, "Rule", "", 26.0f, new Vector2(-110.0f, 335.0f),
            new Vector2(900.0f, 40.0f), MinigameUI.Text);

        UpdateTally();
        SetCard(previewViews[0], default, false);
        SetCard(previewViews[1], default, false);
    }

    public override IEnumerator Play()
    {
        // Also swallows the interact press that opened the game.
        yield return new WaitForSeconds(0.5f);

        status.color = MinigameUI.Success;
        status.text = "WIN THREE HANDS. THE SHOE SHOWS WHAT COMES NEXT.";
        CasinoSfxBank.PlayTrimmed(CasinoSfxBank.Sfx.ShuffleLong, 3.0f);
        yield return new WaitForSeconds(2.6f);

        while (wins < HandsToWin)
        {
            handNumber++;
            yield return PlayHand();
        }

        status.color = MinigameUI.Success;
        status.text = "THE HOUSE FOLDS";
        CasinoSfxBank.Play(CasinoSfxBank.Sfx.CongratsVoice);
        yield return new WaitForSeconds(1.2f);

        Solved = true;
    }

    private IEnumerator PlayHand()
    {
        ClearTable();

        threshold = handNumber == 1 ? 17 : handNumber == 2 ? 18 : 19;
        previewCount = handNumber <= 2 ? 2 : 1;
        rule.text = $"DEALER DRAWS UNTIL {threshold}";

        PrepareShoe();
        RefreshShoe();
        status.text = "";

        dealerHoleHidden = true;
        yield return Deal(true, true);
        yield return Deal(false, true);
        yield return Deal(true, true);
        yield return Deal(false, false);
        UpdateTotals();

        var bust = false;

        if (Total(playerHand) == 21)
        {
            status.color = MinigameUI.Success;
            status.text = "TWENTY-ONE";
            yield return new WaitForSeconds(0.8f);
        }
        else
        {
            while (true)
            {
                status.color = MinigameUI.Success;
                status.text = "[H] HIT     [S] STAND";
                yield return WaitForAnyKey(Key.H, Key.S);

                if (PressedKey == Key.S) break;

                yield return Deal(true, true);
                UpdateTotals();

                var total = Total(playerHand);
                if (total > 21)
                {
                    bust = true;
                    break;
                }

                if (total == 21) break;
            }
        }

        var win = false;
        var push = false;
        var headline = "BUST";

        if (!bust)
        {
            status.text = "";
            yield return RevealHole();
            UpdateTotals();
            yield return new WaitForSeconds(0.6f);

            while (Total(dealerHand) < threshold)
            {
                status.color = MinigameUI.Text;
                status.text = "DEALER DRAWS";
                yield return new WaitForSeconds(0.5f);
                yield return Deal(false, true);
                UpdateTotals();
            }

            var mine = Total(playerHand);
            var theirs = Total(dealerHand);

            if (theirs > 21) { win = true; headline = "DEALER BUSTS"; }
            else if (mine > theirs) { win = true; headline = "YOU WIN"; }
            else if (mine == theirs) { push = true; headline = "PUSH"; }
            else headline = "THE HOUSE TAKES IT";
        }

        status.color = win ? MinigameUI.Success : push ? MinigameUI.Text : MinigameUI.Red;
        status.text = headline;

        if (win)
        {
            wins++;
            CasinoSfxBank.Play(CasinoSfxBank.Sfx.HandWin);
            if (Fog != null) Fog.PulseClarity(0.2f);
        }
        else if (!push)
        {
            CasinoSfxBank.Play(CasinoSfxBank.Sfx.HandLose);
            Mistake();
        }

        UpdateTally();

        if (wins < HandsToWin)
            yield return WaitForAnyKeyOrTime(2.4f, Key.Space);
        else
            yield return new WaitForSeconds(1.2f);
    }

    // ---- Shoe ----------------------------------------------------------

    private void PrepareShoe()
    {
        if (shoe.Count < 10)
        {
            NewShoe();

            // The opening shuffle already played over the intro text.
            if (handNumber > 1)
                CasinoSfxBank.PlayTrimmed(CasinoSfxBank.Sfx.ShuffleLong, 2.0f);
        }
        else if (handNumber > 1)
        {
            CasinoSfxBank.Play(CasinoSfxBank.Sfx.ShuffleShort);
        }

        // Deal order is player, dealer, player, dealer(hole), then draws.
        if (handNumber == 1)
        {
            // Tutorial hand: 13 vs 16, next card is a 5. Hitting makes 18 and
            // the dealer's 16 then draws a king and busts; standing loses.
            Stack(9, 6, 4, 10, 5, 13, 13);
        }
        else if (handNumber >= SafetyValveHand && wins < HandsToWin)
        {
            // 19 vs 16 with kings to follow: standing wins.
            Stack(10, 6, 9, 10, 13, 13, 13);
        }
    }

    private void Stack(params int[] ranks)
    {
        for (var i = ranks.Length - 1; i >= 0; i--)
            shoe.Insert(0, new Card(ranks[i], Random.Range(0, 4)));
    }

    private void NewShoe()
    {
        shoe.Clear();
        for (var i = 0; i < ShoeSize; i++)
            shoe.Add(new Card(Random.Range(1, 14), Random.Range(0, 4)));
    }

    private Card Draw()
    {
        if (shoe.Count == 0) NewShoe();

        var card = shoe[0];
        shoe.RemoveAt(0);
        return card;
    }

    private void RefreshShoe()
    {
        for (var i = 0; i < previewViews.Length; i++)
        {
            var known = i < previewCount && i < shoe.Count;
            SetCard(previewViews[i], known ? shoe[i] : default, known);
        }

        shoeCount.text = $"{shoe.Count} LEFT";
    }

    // ---- Table ---------------------------------------------------------

    private IEnumerator Deal(bool toPlayer, bool faceUp)
    {
        var card = Draw();
        RefreshShoe();

        var hand = toPlayer ? playerHand : dealerHand;
        var views = toPlayer ? playerViews : dealerViews;

        var view = MakeCard(felt, Vector2.zero, 1.0f);
        SetCard(view, card, faceUp);

        hand.Add(card);
        views.Add(view);
        Layout(views, toPlayer ? PlayerRowY : DealerRowY);
        CasinoSfxBank.Play(CasinoSfxBank.Sfx.Flip);

        yield return Tween(0.15f, t => view.Root.localScale = Vector3.one * (view.Scale * Smooth(t)));
        yield return new WaitForSeconds(0.15f);
    }

    private static void Layout(List<CardView> views, float y)
    {
        var spacing = views.Count <= 4 ? 115.0f : 90.0f;

        for (var i = 0; i < views.Count; i++)
            views[i].Root.anchoredPosition = new Vector2((i - (views.Count - 1) * 0.5f) * spacing, y);
    }

    private IEnumerator RevealHole()
    {
        var view = dealerViews[1];

        CasinoSfxBank.Play(CasinoSfxBank.Sfx.Flip);
        yield return Tween(0.12f, t =>
            view.Root.localScale = new Vector3(view.Scale * (1.0f - t), view.Scale, view.Scale));

        dealerHoleHidden = false;
        view.Back.SetActive(false);

        yield return Tween(0.12f, t =>
            view.Root.localScale = new Vector3(view.Scale * t, view.Scale, view.Scale));
    }

    private void ClearTable()
    {
        foreach (var view in playerViews) Destroy(view.Root.gameObject);
        foreach (var view in dealerViews) Destroy(view.Root.gameObject);

        playerViews.Clear();
        dealerViews.Clear();
        playerHand.Clear();
        dealerHand.Clear();

        playerTotal.text = "";
        dealerTotal.text = "";
    }

    private void UpdateTotals()
    {
        playerTotal.text = $"YOU\n{Total(playerHand)}";

        if (dealerHoleHidden)
            dealerTotal.text = "DEALER\n?";
        else
            dealerTotal.text = $"DEALER\n{Total(dealerHand)}";
    }

    private void UpdateTally()
    {
        tally.text = $"HANDS WON {wins} / {HandsToWin}";
    }

    private static int Total(List<Card> hand)
    {
        var sum = 0;
        var aces = 0;

        foreach (var card in hand)
        {
            if (card.Rank == 1) aces++;
            sum += card.Rank >= 10 ? 10 : card.Rank;
        }

        // One ace can count as 11 if it doesn't bust the hand.
        if (aces > 0 && sum + 10 <= 21) sum += 10;

        return sum;
    }

    // ---- Card visuals --------------------------------------------------

    private static CardView MakeCard(Transform parent, Vector2 position, float scale)
    {
        var view = new CardView { Scale = scale };

        view.Root = MinigameUI.Group(parent, "Card", new Vector2(160.0f, 230.0f), position);
        view.Root.localScale = Vector3.one * scale;

        MinigameUI.Box(view.Root, "Face", new Vector2(160.0f, 230.0f), Vector2.zero, MinigameUI.CardFace);

        view.Rank = MinigameUI.Label(view.Root, "Rank", "", 64.0f, new Vector2(-40.0f, 72.0f),
            new Vector2(80.0f, 80.0f), MinigameUI.Ink, TextAlignmentOptions.Left);

        view.PipCircle = MinigameUI.Box(view.Root, "PipCircle", new Vector2(44.0f, 44.0f),
            new Vector2(0.0f, -55.0f), MinigameUI.Ink, MinigameUI.Shape.Circle);
        view.PipRect = MinigameUI.Box(view.Root, "PipRect", new Vector2(36.0f, 36.0f),
            new Vector2(0.0f, -55.0f), MinigameUI.Ink, MinigameUI.Shape.Rounded);

        var back = MinigameUI.Group(view.Root, "Back", new Vector2(160.0f, 230.0f), Vector2.zero);
        MinigameUI.Box(back, "Base", new Vector2(160.0f, 230.0f), Vector2.zero, MinigameUI.Deep);
        MinigameUI.Box(back, "Border", new Vector2(136.0f, 206.0f), Vector2.zero, MinigameUI.Accent);
        MinigameUI.Box(back, "Inner", new Vector2(126.0f, 196.0f), Vector2.zero, MinigameUI.Deep);
        MinigameUI.Box(back, "Eye", new Vector2(60.0f, 60.0f), Vector2.zero, MinigameUI.Accent, MinigameUI.Shape.Circle);
        view.Back = back.gameObject;

        return view;
    }

    private static void SetCard(CardView view, Card card, bool faceUp)
    {
        view.Back.SetActive(!faceUp);
        if (!faceUp) return;

        view.Rank.text = RankText(card.Rank);

        var red = card.Suit < 2;
        var colour = red ? MinigameUI.Red : MinigameUI.Ink;
        var circle = card.Suit == 0 || card.Suit == 2;

        view.Rank.color = colour;
        view.PipCircle.color = colour;
        view.PipRect.color = colour;
        view.PipCircle.gameObject.SetActive(circle);
        view.PipRect.gameObject.SetActive(!circle);

        // Diamond = the square turned on its corner.
        view.PipRect.rectTransform.localEulerAngles = new Vector3(0.0f, 0.0f, card.Suit == 1 ? 45.0f : 0.0f);
    }

    private static string RankText(int rank)
    {
        switch (rank)
        {
            case 1: return "A";
            case 11: return "J";
            case 12: return "Q";
            case 13: return "K";
            default: return rank.ToString();
        }
    }
}
