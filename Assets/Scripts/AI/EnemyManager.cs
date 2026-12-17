using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    public const int LeftLane = -1;
    public const int RightLane = 1;

    private PlayerMovement player;
    private PowerUpDropper powerUpDropper;

    private float laneDistance => player.laneDistance;
    public int PlayerLane => player.currentLane;

    private readonly Dictionary<GameObject, Stack<GameObject>> pools = new Dictionary<GameObject, Stack<GameObject>>(); // Pooling
    private readonly Dictionary<GameObject, GameObject> prefabOfEnemy = new Dictionary<GameObject, GameObject>(); // Pooled prefab memory
    private Transform poolRoot;
    //_________________________VFX
    [SerializeField] private GameObject killVfxPrefab;
    [SerializeField] private float vfxLifetime = 2f;
    private void Awake()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        powerUpDropper = FindFirstObjectByType<PowerUpDropper>();
        Instance = this;
        poolRoot = new GameObject("Enemy Pool").transform;
    }

    // Sideways distance from the track's center line for a lane
    public float GetLaneOffset(int lane)
    {
        return lane * laneDistance;
    }

    // Closest lane to a sideways offset from the track's center line
    public int GetNearestLane(float sideOffset)
    {
        return Mathf.Clamp(Mathf.RoundToInt(sideOffset / laneDistance), LeftLane, RightLane);
    }

    // Track direction flattened onto the ground plane
    public static Vector3 FlattenForward(Vector3 forward)
    {
        forward.y = 0f;
        return forward.normalized;
    }

    // The player's right for a given track direction
    public static Vector3 GetTrackRight(Vector3 trackForward)
    {
        return Vector3.Cross(Vector3.up, trackForward).normalized;
    }

    public GameObject SpawnEnemy(GameObject prefab, Vector3 trackCenterPos, Vector3 trackForward, int lane)
    {
        lane = Mathf.Clamp(lane, LeftLane, RightLane);
        trackForward = FlattenForward(trackForward);

        Vector3 spawnPosition = trackCenterPos + GetTrackRight(trackForward) * GetLaneOffset(lane);
        Quaternion rotation = Quaternion.LookRotation(-trackForward); // face the player

        GameObject enemy = GetFromPool(prefab, spawnPosition, rotation);

        enemy.TryGetComponent(out EnemyMovement movement);
        movement.Initialize(this, trackCenterPos, trackForward, lane);

        return enemy;
    }

    // Sends an enemy back to its pool
    public void ReturnEnemy(GameObject enemy)
    {
        // Find enemy's root in case we were given a child object (like the hitbox for the AttackerEnemy)
        EnemyBase root = enemy.GetComponentInParent<EnemyBase>();
        if (root == null) return;
        enemy = root.gameObject;

        if (!enemy.activeSelf) return;

        if (prefabOfEnemy.TryGetValue(enemy, out GameObject prefab))
        {
            enemy.SetActive(false);
            pools[prefab].Push(enemy);
        }
        else
        {
            Destroy(enemy);
        }
    }

    // Reuses an inactive enemy of this prefab if there is one, otherwise creates a new one
    private GameObject GetFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out Stack<GameObject> pool))
        {
            pool = new Stack<GameObject>();
            pools[prefab] = pool;
        }

        if (pool.Count > 0)
        {
            GameObject pooled = pool.Pop();
            pooled.transform.SetPositionAndRotation(position, rotation);
            pooled.SetActive(true); // OnEnable resets the enemy's state
            return pooled;
        }

        GameObject enemy = Instantiate(prefab, position, rotation, poolRoot);
        prefabOfEnemy[enemy] = prefab;
        return enemy;
    }

    // Called when the player kills an enemy
    // Called when the player kills an enemy
    public void KillEnemy(GameObject enemy)
    {
        EnemyBase root = enemy.GetComponentInParent<EnemyBase>();
        if (root == null || !root.gameObject.activeSelf) return;

        if (powerUpDropper != null) powerUpDropper.TryDrop(root.transform.position);

        if (killVfxPrefab != null)
        {
            GameObject vfx = Instantiate(killVfxPrefab, root.transform.position, Quaternion.Euler(-90f, 0f, 0f)); Debug.Log("shit is happpening");

            Destroy(vfx, vfxLifetime);
        }

        ReturnEnemy(root.gameObject);
    }
}