using UnityEngine;

public class EnemySpawnTrigger : MonoBehaviour
{
    [System.Serializable]
    public class SpawnEntry
    {
        public GameObject enemyPrefab;
        public Transform spawnPoint;
    }

    [Header("Enemies this trigger spawns")]
    [SerializeField] private SpawnEntry[] spawns;

    [Header("Settings")]
    [SerializeField] private string playerTag = "Player";

    private Collider triggerCollider;
    private bool triggered;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Awake()
    {
        triggerCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag(playerTag)) return;

        EnemyManager manager = EnemyManager.Instance;

        triggered = true;
        triggerCollider.enabled = false; // one-shot

        Vector3 trackForward = EnemyManager.FlattenForward(transform.forward);

        foreach (SpawnEntry entry in spawns)
        {
            if (entry.enemyPrefab == null || entry.spawnPoint == null) continue;

            GetSpawnData(manager, entry.spawnPoint, out Vector3 trackCenterPos, out int lane);
            manager.SpawnEnemy(entry.enemyPrefab, trackCenterPos, trackForward, lane);
        }
    }

    // Works out which lane a spawn point is in, and the matching point on the hallway's center line
    private void GetSpawnData(EnemyManager manager, Transform spawnPoint, out Vector3 trackCenterPos, out int lane)
    {
        Vector3 right = EnemyManager.GetTrackRight(EnemyManager.FlattenForward(transform.forward));
        float sideOffset = Vector3.Dot(spawnPoint.position - transform.position, right);

        lane = manager.GetNearestLane(sideOffset);
        trackCenterPos = spawnPoint.position - right * sideOffset;
    }

    // Select the trigger to see its run direction (cyan) and where each enemy will really spawn (red)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, transform.forward * 3f);

        if (spawns == null) return;

        Gizmos.color = Color.red;
        foreach (SpawnEntry entry in spawns)
        {
            if (entry.spawnPoint == null) continue;

            Gizmos.DrawLine(transform.position, entry.spawnPoint.position);
            Gizmos.DrawWireSphere(entry.spawnPoint.position, 0.4f);
        }
    }
}