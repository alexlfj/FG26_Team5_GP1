using UnityEngine;

public class Shockwave : MonoBehaviour
{
  
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 2f;

    private Vector3 direction;

    // Called by AttackVFX right after spawning
    public void Launch(Vector3 moveDirection)
    {
        direction = moveDirection.normalized;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}