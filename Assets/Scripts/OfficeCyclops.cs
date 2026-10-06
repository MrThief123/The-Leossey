// COMP30019 - Graphics and Interaction

using UnityEngine;
using UnityEngine.InputSystem;

// The Episode 1 camera-Cyclops. It sweeps side to side, and if Leo is inside
// its cone with nothing in the way, the episode restarts. Once Leo has all
// three spear pieces he can throw the spear at it from close range, which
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

    [Header("Exit")]
    [SerializeField] private GameObject exitMarker;
    [SerializeField] private float exitRadius = 1.5f;

    private GameFlow flow;
    private Transform player;
    private float baseYaw;
    private bool destroyed;
    private bool over;

    private GameObject spear;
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

        if (this.destroyed)
        {
            CheckExit();
            return;
        }

        var yaw = this.baseYaw + this.sweepAngle * Mathf.Sin(Time.time * this.sweepSpeed);
        this.head.rotation = Quaternion.Euler(0.0f, yaw, 0.0f);

        if (Episode1HUD.HasSpear && ThrowPressed() && InRange(this.throwRange) && CanSee())
        {
            ThrowSpear();
            return;
        }

        if (InCone() && CanSee())
        {
            this.over = true;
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

    private void ThrowSpear()
    {
        this.spear = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        this.spear.name = "ThrownSpear";
        Destroy(this.spear.GetComponent<Collider>());
        this.spear.transform.localScale = new Vector3(0.12f, 0.6f, 0.12f);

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

        this.head.gameObject.SetActive(false);
        if (this.coneLight != null) this.coneLight.enabled = false;
        if (this.exitMarker != null) this.exitMarker.SetActive(true);

        // The eye is down: one card for the walk out, frozen so nothing moves
        // behind it, then the objective points at the platform.
        Time.timeScale = 0.0f;
        StoryCard.Play(new[] { StoryCard.JourneyBegins }, () =>
        {
            Time.timeScale = 1.0f;
            HUD.SetObjective("Reach the train station");
        });
    }

    private void CheckExit()
    {
        if (this.exitMarker == null) return;

        var offset = this.player.position - this.exitMarker.transform.position;
        offset.y = 0.0f;
        if (offset.magnitude > this.exitRadius) return;

        this.over = true;
        if (this.flow != null) this.flow.CompleteEpisode();
    }
}
