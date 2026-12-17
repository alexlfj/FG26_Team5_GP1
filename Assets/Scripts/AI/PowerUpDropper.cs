using UnityEngine;

public class PowerUpDropper : MonoBehaviour
{
    [SerializeField] private GameObject powerUpPrefab;
    [Range(0f, 1f)]
    [SerializeField] private float dropChance = 0.1f;
    [SerializeField] private float despawnDelay = 2f;

    private PlayerMeleeCombat playerMeleeCombat;
    private GameObject currentDrop;

    private void Awake()
    {
        playerMeleeCombat = FindFirstObjectByType<PlayerMeleeCombat>();
    }

    // Called by the EnemyManager when an enemy is defeated
    public void TryDrop(Vector3 dropPosition)
    {
        if (playerMeleeCombat.HasPowerUp) return;

        if (currentDrop != null && currentDrop.activeInHierarchy) return;

        if (Random.value > dropChance) return;

        currentDrop = Instantiate(powerUpPrefab, dropPosition, Quaternion.identity);
        if (despawnDelay > 0f)
        {
            Destroy(currentDrop, despawnDelay);
        }
    }
}
