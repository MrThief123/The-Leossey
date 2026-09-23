using UnityEngine;

public class SpearPiece : MonoBehaviour
{
    private bool collected = false;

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