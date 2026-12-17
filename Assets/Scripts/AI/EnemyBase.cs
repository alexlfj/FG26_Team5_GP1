using UnityEngine;

// Shared base for all enemy types
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    public int killScore = 200;
    public int perfectKillScore = 500;
    public int contactScoreLoss = 100;
    [SerializeField] private SoundType deathSound;
    public SoundType DeathSound => deathSound;

    protected EnemyMovement movement;
    private bool hasHitPlayer;

    protected virtual void Awake()
    {
        movement = GetComponent<EnemyMovement>();
    }

    protected virtual void OnEnable()
    {
        hasHitPlayer = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHitPlayer || !other.CompareTag(playerTag)) return;

        hasHitPlayer = true;
        OnPlayerContact();
    }

    // What happens when this enemy touches the player
    protected abstract void OnPlayerContact();
}