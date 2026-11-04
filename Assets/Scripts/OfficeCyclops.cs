// COMP30019 - Graphics and Interaction

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The Episode 1 camera-Cyclops. It sweeps side to side, and if Leo is inside
// its cone with nothing in the way, the episode restarts. Once Leo has all
// four spear pieces he can throw the spear at it from close range, which
// destroys it and opens the exit.
public class OfficeCyclops : MonoBehaviour
{
    [Header("Sweep")]
    [SerializeField] private Transform head;
    [SerializeField] private float sweepAngle = 55.0f;
    [SerializeField] private float sweepSpeed = 0.7f;

    [Header("Vision")]
    [SerializeField] private float range = 12.0f;
    [SerializeField] private float coneAngle = 18.0f;
    [SerializeField] private Light coneLight;

    [Header("Throw")]
    [SerializeField] private float throwRange = 16.0f;
    [SerializeField] private float throwTime = 0.35f;

    [Header("Spear")]
    [SerializeField] private GameObject spearPrefab;

    [Header("Sounds")]
    [SerializeField] private AudioSource sfx;
    [SerializeField] private AudioClip spottedClip;
    [SerializeField] private AudioClip throwClip;
    [SerializeField] private AudioClip destroyedClip;

    [Header("Exit")]
    [SerializeField] private GameObject exitMarker;
    [SerializeField] private float exitRadius = 1.5f;

    // How long Leo keeps walking forward through the checkpoint, and how
    // fast, before the screen fades out for the chapter card.
    private const float BoardDuration = 1.4f;
    private const float BoardSpeed = 2.0f;
    private const float BoardFadeTime = 0.5f;

    private GameFlow flow;
    private Transform player;
    private float baseYaw;
    private bool destroyed;
    private bool over;

    private GameObject spear;
    private GameObject heldSpear;
    private Vector3 spearStart;
    private float spearTimer;

    private void Start()
    {
        this.flow = Object.FindFirstObjectByType<GameFlow>();

        var leo = GameObject.FindGameObjectWithTag("Player");
        if (leo != null) this.player = leo.transform;

        this.baseYaw = this.head.eulerAngles.y;
        if (this.exitMarker != null) this.exitMarker.SetActive(false);
    }

    private void Update()
    {
        if (this.player == null || this.over || Time.timeScale <= 0.0f) return;

        if (this.spear != null)
        {
            FlySpear();
            return;
        }

        UpdateHeldSpear();

        if (this.destroyed)
        {
            CheckExit();
            return;
        }

        var yaw = this.baseYaw + this.sweepAngle * Mathf.Sin(Time.time * this.sweepSpeed);
        this.head.rotation = Quaternion.Euler(0.0f, yaw, 0.0f);

        // Spear's assembled: point Leo at the camera rather than its sweeping
        // head, or the arrow would wobble side to side with every sweep.
        if (Episode1HUD.HasSpear) FollowArrow.PointTo(this.transform);

        if (Episode1HUD.HasSpear && ThrowPressed())
        {
            if (InRange(this.throwRange) && CanSee())
            {
                ThrowSpear();
                return;
            }

            // Pressing throw out of range or behind a wall used to do nothing,
            // so the button felt broken. Say which one it is.
            if (!InRange(this.throwRange)) HUD.ShowHint("Too far. I need to get closer to the camera.");
            else HUD.ShowHint("I can't see the camera from here.");
        }

        // Tried to throw within range but the spear isn't assembled yet --
        // tell him why nothing happened rather than leaving the button feel
        // broken.
        if (!Episode1HUD.HasSpear && ThrowPressed() && InRange(this.throwRange) && CanSee())
        {
            HUD.ShowHint("Hmm... I need to collect all the pieces first.");
        }

        if (InCone() && CanSee())
        {
            this.over = true;
            Play(this.spottedClip);
            if (this.flow != null) this.flow.RestartEpisode("The camera saw you.");
        }
    }

    private static bool ThrowPressed()
    {
        var keyboard = Keyboard.current;
        var clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return clicked || (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame));
    }

    private Vector3 Chest => this.player.position + Vector3.up * 1.0f;

    private bool InRange(float distance)
    {
        return Vector3.Distance(this.head.position, Chest) <= distance;
    }

    private bool InCone()
    {
        if (!InRange(this.range)) return false;

        var forward = Vector3.ProjectOnPlane(this.head.forward, Vector3.up);
        var toPlayer = Vector3.ProjectOnPlane(Chest - this.head.position, Vector3.up);
        return Vector3.Angle(forward, toPlayer) <= this.coneAngle;
    }

    // Walls block the view; the first thing the ray hits has to be Leo.
    private bool CanSee()
    {
        var toPlayer = Chest - this.head.position;
        if (!Physics.Raycast(this.head.position, toPlayer.normalized, out var hit, toPlayer.magnitude + 0.5f,
                ~0, QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        return hit.transform == this.player || hit.transform.IsChildOf(this.player);
    }

    // Leo carries the finished spear in his right hand until he throws it.
    private void UpdateHeldSpear()
    {
        if (Episode1HUD.HasSpear && this.heldSpear == null)
        {
            var hand = FindChild(this.player, "Wrist.R");
            if (hand == null) return;

            this.heldSpear = Instantiate(this.spearPrefab, hand);
            this.heldSpear.transform.localPosition = Vector3.zero;
            // Leo's rig is imported at 100x, so undo the hand's scale or the
            // spear comes out a hundred times too big.
            this.heldSpear.transform.localScale = Vector3.one / hand.lossyScale.x;
            // Held upright at his side, then it moves with the hand.
            this.heldSpear.transform.rotation = Quaternion.LookRotation(this.player.forward, Vector3.up);
        }
    }

    private static Transform FindChild(Transform parent, string childName)
    {
        foreach (var t in parent.GetComponentsInChildren<Transform>())
        {
            if (t.name == childName) return t;
        }
        return null;
    }

    private void ThrowSpear()
    {
        Destroy(this.heldSpear);
        this.spear = Instantiate(this.spearPrefab);
        this.spear.name = "ThrownSpear";
        Play(this.throwClip);

        // The spear has left Leo's hands, so the corner slot empties now
        // rather than when it lands.
        Episode1HUD.ConsumeSpear();
        this.player.GetComponent<PlayerController>().Throw(this.head.position);

        this.spearStart = Chest;
        this.spearTimer = 0.0f;
        this.spear.transform.position = this.spearStart;
        this.spear.transform.rotation = Quaternion.FromToRotation(Vector3.up, this.head.position - this.spearStart);
    }

    private void FlySpear()
    {
        this.spearTimer += Time.deltaTime;
        var t = Mathf.Clamp01(this.spearTimer / this.throwTime);
        this.spear.transform.position = Vector3.Lerp(this.spearStart, this.head.position, t);

        if (t < 1.0f) return;

        Destroy(this.spear);
        this.spear = null;
        this.destroyed = true;
        Play(this.destroyedClip);

        this.head.gameObject.SetActive(false);
        if (this.coneLight != null) this.coneLight.enabled = false;
        if (this.exitMarker != null)
        {
            this.exitMarker.SetActive(true);
            // Camera's down -- same arrow, new destination: the train platform.
            FollowArrow.PointTo(this.exitMarker.transform);
        }

        // The eye is down: a short cutscene of it dying, frozen so nothing
        // moves behind it, then the objective points at the platform.
        Time.timeScale = 0.0f;
        IntroCutscene.PlayOver(IntroCutscene.EyeDown, () =>
        {
            Time.timeScale = 1.0f;
            HUD.SetObjective("Reach the train station");
        });
    }

    private void Play(AudioClip clip)
    {
        if (this.sfx != null && clip != null) this.sfx.PlayOneShot(clip);
    }

    private void CheckExit()
    {
        if (this.exitMarker == null) return;

        var offset = this.player.position - this.exitMarker.transform.position;
        offset.y = 0.0f;
        if (offset.magnitude > this.exitRadius) return;

        this.over = true;
        FollowArrow.Hide();
        StartCoroutine(BoardTrain());
    }

    // A short scripted walk through the checkpoint rather than an instant
    // cut: Leo keeps walking forward into the train and the screen fades to
    // black around him before GameFlow's own chapter card takes over.
    private IEnumerator BoardTrain()
    {
        PlayerController.InputSuspended = true;

        var controller = this.player.GetComponent<PlayerController>();
        var forward = this.player.forward;

        var elapsed = 0.0f;
        while (elapsed < BoardDuration)
        {
            if (controller != null) controller.MoveStep(forward * (BoardSpeed * Time.deltaTime));
            elapsed += Time.deltaTime;
            yield return null;
        }

        yield return Fade(BuildScrim(), BoardFadeTime);

        // Input stays suspended -- Ep1 is over and the next scene load
        // (triggered below) will tear this player down anyway.
        if (this.flow != null) this.flow.CompleteEpisode();
    }

    // A plain black full-screen CanvasGroup, built fresh each time so this
    // doesn't need a scene-wired overlay just for one short fade.
    private static CanvasGroup BuildScrim()
    {
        var root = new GameObject("BoardingFade", typeof(RectTransform));
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        var rect = (RectTransform)root.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        root.AddComponent<Image>().color = Color.black;

        var group = root.AddComponent<CanvasGroup>();
        group.alpha = 0.0f;
        return group;
    }

    private static IEnumerator Fade(CanvasGroup group, float duration)
    {
        for (var t = 0.0f; t < duration; t += Time.deltaTime)
        {
            group.alpha = Mathf.Clamp01(t / duration);
            yield return null;
        }

        group.alpha = 1.0f;
    }
}
