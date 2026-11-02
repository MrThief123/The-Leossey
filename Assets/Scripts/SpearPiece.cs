using System.Collections.Generic;
using UnityEngine;

public class SpearPiece : MonoBehaviour
{
    // Lets the hint arrow find whichever pieces are still out there without
    // every episode having to keep its own list.
    public static readonly List<SpearPiece> Active = new List<SpearPiece>();

    private const float PulseSpeed = 3.0f;
    private const float PulseScaleAmount = 0.12f;

    private bool collected = false;
    private Vector3 baseScale;

    private void OnEnable()
    {
        Active.Add(this);
        this.baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }

    private void Update()
    {
        // A slow breathing scale so an uncollected piece reads as "pick me
        // up" even from a distance, without needing a new shader or material.
        var pulse = 1.0f + Mathf.Sin(Time.time * PulseSpeed) * PulseScaleAmount;
        transform.localScale = this.baseScale * pulse;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        collected = true;

        Episode1HUD.CollectSpearPiece();

        Destroy(gameObject);
    }
}