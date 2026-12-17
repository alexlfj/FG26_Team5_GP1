using UnityEngine;

public class UltiProjectile : MonoBehaviour
{
    [Header("Ulti Projectile Settings")]
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private LayerMask enemyLayers;

    private Vector3 moveDirection;

    public void Launch(Vector3 direction)
    {
        moveDirection = direction.normalized;
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        // Fly straight forward down the current track direction
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignore the player and invisible corner triggers
        if (other.CompareTag("Player") || other.isTrigger) return;

        // Check if the object hit is on the Enemy layer
        if (((1 << other.gameObject.layer) & enemyLayers) != 0)
        {
            // Defeat enemy and keep flying through to clear the rest of the section!
            Destroy(other.gameObject);
        }
    }
}
