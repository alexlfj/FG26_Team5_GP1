using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private AttackerEnemy attacker;

    private void Awake()
    {
        attacker = GetComponentInParent<AttackerEnemy>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        attacker.OnAttackHit();
    }
}