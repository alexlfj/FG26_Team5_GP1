using UnityEngine;

public class EnemyPerfectZone : MonoBehaviour
{
    public EnemyBase Owner { get; private set; }

    private void Awake()
    {
        Owner = GetComponentInParent<EnemyBase>();
    }

    private void OnDrawGizmos()
    {
        if (!TryGetComponent(out BoxCollider box)) return;

        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(box.center, box.size);
    }
}