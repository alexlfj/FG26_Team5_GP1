using UnityEngine;
using System.Collections.Generic;

    public class UltiProjectileHitBox : MonoBehaviour
{
    [Header("Movement projectile Start Speed")]
    [SerializeField] private float projectileSpeed = 10f;

    [Header("Hit detection and Score")]
    [SerializeField] private int scoreGain = 100;
    [SerializeField] private LayerMask enemyLayers;

    private HashSet<GameObject> hitEnemies = new HashSet<GameObject>();

    private void Update()
    {
        // Move the projectile forward
        transform.Translate(Vector3.forward * projectileSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the collided object is in the enemy layers
        if (((1 << other.gameObject.layer) & enemyLayers) != 0)
        {
            // Check if the enemy has already been hit
            if (!hitEnemies.Contains(other.gameObject))
            {
                // Add the enemy to the hit list
                hitEnemies.Add(other.gameObject);
                // Increase score
                GameManager.instance?.AddScore(scoreGain);
                EnemyManager.Instance?.KillEnemy(other.gameObject);
                // Optionally, you can destroy the projectile after hitting an enemy
               
            }
        }
    }
}



