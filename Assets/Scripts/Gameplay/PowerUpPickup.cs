using UnityEngine;

// Remember to set collider to "Is Trigger" on the power up prefab
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayerMeleeCombat combat = other.GetComponentInParent<PlayerMeleeCombat>();
        if (combat == null || combat.HasPowerUp) return;

        combat.CollectPowerUp();
        Destroy(gameObject);
    }
}