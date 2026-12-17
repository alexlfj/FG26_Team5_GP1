using UnityEngine;

public class PlayerHitVFX : MonoBehaviour
{

    [SerializeField] private GameObject hitVfxPrefab;
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f);
    [SerializeField] private float lifetime = 1f;

    public void Play()
    {
        if (hitVfxPrefab == null) return;

        // Parented to the player so it isn't left behind while running
        GameObject vfx = Instantiate(hitVfxPrefab, transform.position + offset,
                                     hitVfxPrefab.transform.rotation, transform);
        Destroy(vfx, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle")) Play();
    }
}

