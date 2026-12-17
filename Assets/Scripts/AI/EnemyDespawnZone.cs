using UnityEngine;

public class EnemyDespawnZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.TryGetComponent<EnemyBase>(out _))
        {
            EnemyManager.Instance.ReturnEnemy(body.gameObject);
        }
    }
}