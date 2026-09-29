using UnityEngine;

// Plays a random footstep every stepTime seconds while Leo is walking.
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class Footsteps : MonoBehaviour
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField] private float stepTime = 0.35f;

    private CharacterController controller;
    private AudioSource source;
    private float timer;

    private void Start()
    {
        this.controller = GetComponent<CharacterController>();
        this.source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        var velocity = this.controller.velocity;
        var speed = new Vector3(velocity.x, 0.0f, velocity.z).magnitude;

        // Reset when standing still so the first step plays straight away.
        if (speed < 0.1f || !this.controller.isGrounded)
        {
            this.timer = 0.0f;
            return;
        }

        this.timer -= Time.deltaTime;
        if (this.timer > 0.0f) return;

        this.source.PlayOneShot(this.clips[Random.Range(0, this.clips.Length)]);
        this.timer = this.stepTime;
    }
}
