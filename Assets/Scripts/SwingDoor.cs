// COMP30019 - Graphics and Interaction

using UnityEngine;

// A push-through door leaf: swings open away from whichever side Leo
// approaches from, and eases itself shut again once he steps clear.
//
// Deliberately distance-driven rather than a HingeJoint + Rigidbody:
// CharacterController does not impart physical forces of its own, so a
// physics-based door would just sit there while Leo walked into it. Reading
// his position directly sidesteps that.
//
// Whatever rotation this prefab instance is placed at becomes the door's
// "closed" pose, and the swing is applied on top of that -- so the same
// prefab drops into any doorway, at any wall orientation, unmodified.
public class SwingDoor : MonoBehaviour
{
    [Header("Swing")]
    [SerializeField] private float openAngle = 100.0f;
    [SerializeField] private float openSpeed = 220.0f;
    [SerializeField] private float closeSpeed = 110.0f;

    [Header("Detection")]
    [SerializeField] private float detectionRadius = 1.8f;
    [SerializeField] private string playerTag = "Player";

    [Header("Audio")]
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    private Quaternion closedRotation;
    private float currentAngle;
    private float targetAngle;
    private Transform player;
    private AudioSource audioSource;

    private void Start()
    {
        this.closedRotation = transform.localRotation;

        this.audioSource = GetComponent<AudioSource>();
        if (this.audioSource == null)
        {
            this.audioSource = gameObject.AddComponent<AudioSource>();
            this.audioSource.playOnAwake = false;
            this.audioSource.spatialBlend = 1.0f;
        }
    }

    private void Update()
    {
        if (this.player == null)
        {
            var found = GameObject.FindGameObjectWithTag(this.playerTag);
            if (found == null) return;
            this.player = found.transform;
        }

        var toPlayer = this.player.position - transform.position;

        if (toPlayer.magnitude <= this.detectionRadius)
        {
            // Measured against the closed pose, not the live (possibly
            // swung) one, so which way it opens doesn't flicker mid-swing.
            var local = Quaternion.Inverse(this.closedRotation) * toPlayer;
            var side = local.z >= 0.0f ? -1.0f : 1.0f;
            this.targetAngle = side * this.openAngle;
        }
        else
        {
            this.targetAngle = 0.0f;
        }

        // currentAngle, not targetAngle, drives the sounds: that's what
        // actually leaves/reaches the closed pose, so a sound fires exactly
        // once per swing even if the player loiters at the detection edge.
        var wasClosed = Mathf.Approximately(this.currentAngle, 0.0f);

        if (wasClosed && this.targetAngle != 0.0f)
        {
            this.PlayClip(this.openClip);
        }

        var speed = this.targetAngle == 0.0f ? this.closeSpeed : this.openSpeed;
        this.currentAngle = Mathf.MoveTowards(this.currentAngle, this.targetAngle, speed * Time.deltaTime);
        transform.localRotation = this.closedRotation * Quaternion.Euler(0.0f, this.currentAngle, 0.0f);

        if (!wasClosed && Mathf.Approximately(this.currentAngle, 0.0f))
        {
            this.PlayClip(this.closeClip);
        }
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null || this.audioSource == null) return;
        this.audioSource.PlayOneShot(clip);
    }
}
