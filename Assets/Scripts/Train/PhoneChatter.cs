// COMP30019 - Graphics and Interaction
// The Leossey - Episode 2 (Train), GRA-52

using UnityEngine;

// The phone a passenger is staring at.
//
// Two jobs. Mostly it is texture: a carriage of people half-watching something
// on a screen, which is the Sirens idea the GDD is built on. But it also fires
// on the rising edge of ContactHazard.Telegraphing, so a notification goes off
// a moment before that passenger reaches for Leo.
//
// That second part matters now that a grab ends the run rather than costing
// seconds. The hazard already telegraphs visually by leaning, but the camera is
// behind Leo and a passenger can lean at him from off to the side where it is
// easy to miss. Sound has no such blind spot.
[RequireComponent(typeof(AudioSource))]
public class PhoneChatter : MonoBehaviour
{
    [SerializeField] private AudioClip ping;

    // Idle pings, so the carriage is not silent between lunges. Staggered per
    // passenger or the whole crowd chimes together.
    [SerializeField] private float idleMin = 7.0f;
    [SerializeField] private float idleMax = 16.0f;

    private AudioSource source;
    private ContactHazard hazard;
    private bool wasTelegraphing;
    private float nextIdle;

    private void Start()
    {
        this.source = GetComponent<AudioSource>();
        this.hazard = GetComponent<ContactHazard>();

        this.nextIdle = Time.time + Random.Range(0.0f, this.idleMax);
    }

    private void Update()
    {
        // Scaled time, so a paused game is a silent one.
        if (Time.timeScale <= 0.0f) return;

        if (this.hazard != null)
        {
            // Rising edge only. Holding through the whole telegraph would
            // retrigger every frame.
            if (this.hazard.Telegraphing && !this.wasTelegraphing)
            {
                Play(1.0f);
                this.nextIdle = Time.time + Random.Range(this.idleMin, this.idleMax);
            }

            this.wasTelegraphing = this.hazard.Telegraphing;
        }

        if (Time.time < this.nextIdle) return;

        // Quieter than the warning, so the two are tellable apart.
        Play(0.45f);
        this.nextIdle = Time.time + Random.Range(this.idleMin, this.idleMax);
    }

    private void Play(float volume)
    {
        if (this.source == null || this.ping == null) return;

        // A little pitch variation, or 26 identical phones read as one phone.
        this.source.pitch = Random.Range(0.92f, 1.10f);
        this.source.PlayOneShot(this.ping, volume);
    }
}
