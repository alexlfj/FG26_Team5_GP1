
using UnityEngine;
using System.Collections;

public class PlayerFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private float flashDuration = 0.4f;
    [SerializeField] private float flashInterval = 0.1f;
    [SerializeField] private float flashDelay = 0.25f;

    private Renderer[] playerRenderers;
    private bool isFlashing;

    public static PlayerFlash Instance { get; private set; }

    private void Awake()
    {
        playerRenderers = GetComponentsInChildren<Renderer>();
        Instance = this;
    }

    public void FlashOnHit()
    {
        if (!isFlashing)
        {
            StartCoroutine(FlashRoutine());
        }
    }

    private IEnumerator FlashRoutine()
    {
        isFlashing = true;

        float elapsed = 0f;

        yield return new WaitForSeconds(flashDelay);

        while (elapsed < flashDuration)
        {
            // Toggle visibility
            foreach (Renderer renderer in playerRenderers)
            {
                renderer.enabled = !renderer.enabled;
            }

            yield return new WaitForSeconds(flashInterval);
            elapsed += flashInterval;
        }

        // Ensure the player is visible when finished
        foreach (Renderer renderer in playerRenderers)
        {
            renderer.enabled = true;
        }

        isFlashing = false;
    }
}
