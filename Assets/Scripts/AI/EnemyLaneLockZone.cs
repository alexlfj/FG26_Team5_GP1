using UnityEngine;

public class EnemyLaneLockZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.TryGetComponent(out EnemyMovement movement))
        {
            movement.LockLane();

            if (other.TryGetComponent(out ObstacleEnemy obstacleEnemy))
            {
                obstacleEnemy.SetProximityLock(true);
            }
        }
    }
}