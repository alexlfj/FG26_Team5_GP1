using UnityEngine;

public class ObstacleEnemy : EnemyBase
{
    [Header("Trap Settings")]
    [SerializeField] private GameObject trapPrefab;

    [Header("Trap Spawn Timing")]
    [SerializeField] private float minInitialTrapSpawnDelay = 0.1f;
    [SerializeField] private float maxInitialTrapSpawnDelay = 1f;

    private bool proximityLock = false;

    protected override void OnEnable()
    {
        base.OnEnable();
        proximityLock = false;

        // Spawns one trap after a random delay, then stops
        float initialDelay = Random.Range(minInitialTrapSpawnDelay, maxInitialTrapSpawnDelay);
        Invoke(nameof(SpawnTrap), initialDelay);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(SpawnTrap));
    }

    public void SetProximityLock(bool isLocked)
    {
        proximityLock = isLocked;
    }

    private void SpawnTrap()
    {
        if (proximityLock) return;

        Vector3 spawnPosition = transform.position;
        Instantiate (trapPrefab, spawnPosition, Quaternion.identity);
    }

    protected override void OnPlayerContact()
    {
        GameManager.instance.RemoveScore(contactScoreLoss);
        CameraShake.Instance.Shake();
        ScreenFlash.Instance.Flash();
        PlayerFlash.Instance.FlashOnHit();
        SoundManager.instance.Play(SoundType.PlayerHit);
    }
}