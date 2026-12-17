using UnityEngine;

public class AttackVFX : MonoBehaviour
{
    [SerializeField] private GameObject vfxPrefab;
    [SerializeField] private GameObject ultimatePrefab;

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float lifetime = 1f;
    [SerializeField] private bool followPlayer = false;
    [SerializeField] private GameObject shockwavePrefab;
    [SerializeField] private Transform shockwaveSpawnPoint;

    // Called by an Animation Event
    public void PlayAttackVFX()
    {
        GameObject vfx = Instantiate(vfxPrefab, spawnPoint.position, vfxPrefab.transform.rotation);

        // Keep world position and scale, but move with the player
        if (followPlayer)
            vfx.transform.SetParent(spawnPoint, true);

        Destroy(vfx, lifetime);
    }

    public void PlayUltimateVFX()
    {
        GameObject vfx = Instantiate(ultimatePrefab, spawnPoint.position, spawnPoint.rotation);

        // Keep world position and scale, but move with the player
        if (followPlayer)
            vfx.transform.SetParent(spawnPoint, true);

        Destroy(vfx, lifetime);

        if (shockwavePrefab != null && shockwaveSpawnPoint != null)
        {
            GameObject wave = Instantiate(shockwavePrefab, shockwaveSpawnPoint.position,
                                          shockwaveSpawnPoint.rotation * shockwavePrefab.transform.rotation);

            if (wave.TryGetComponent(out Shockwave mover))
                mover.Launch(shockwaveSpawnPoint.forward);
        }
    }
}