using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float normal_moveSpeed = 6f;
    [SerializeField] private float hard_moveSpeed = 8f;
    [SerializeField] private float hardest_moveSpeed = 10f;
    private float moveSpeed;

    [Header("Lane Switching")]
    [SerializeField] private float normal_laneSwitchSpeed = 12.5f;
    [SerializeField] private float hard_laneSwitchSpeed = 15f;
    [SerializeField] private float hardest_laneSwitchSpeed = 17.5f;
    private float laneSwitchSpeed;

    private EnemyManager manager;
    private bool initialized;

    // All these values are to be set within the perspective of the player (i.e. enemy's forward is opposite the player's forward, etc.)
    private Vector3 trackCenterPos;
    private Vector3 runDirection;
    private Vector3 trackRight;
    private int currentLane;
    private float currentLaneOffset;
    private bool laneLocked;

    public int CurrentLane => currentLane;
    public bool LaneLocked => laneLocked;

    // True while the enemy is still sliding sideways into a new lane
    public bool IsSwitching =>
        initialized &&
        !Mathf.Approximately(currentLaneOffset, manager.GetLaneOffset(currentLane));
    
    private GameDifficulty _difficulty;

    // Called by the EnemyManager right after the enemy is spawned or taken out of the pool
    public void Initialize(EnemyManager enemyManager, Vector3 centerPos, Vector3 trackForward, int startLane)
    {
        manager = enemyManager;
        trackCenterPos = centerPos;
        runDirection = -trackForward;
        trackRight = EnemyManager.GetTrackRight(trackForward);
        currentLane = startLane;
        currentLaneOffset = manager.GetLaneOffset(startLane);
        laneLocked = false;
        initialized = true;
    }

    public void LockLane()
    {
        laneLocked = true;
    }

    public bool TrySwitchLane(int direction)
    {
        if (!initialized || laneLocked || IsSwitching) return false;

        int targetLane = currentLane + direction;
        if (targetLane < EnemyManager.LeftLane || targetLane > EnemyManager.RightLane) return false;

        currentLane = targetLane;
        return true;
    }

    private void OnEnable()
    {      
        _difficulty = MainMenu.difficulty;
    }

    private void Update()
    {
        
        switch (_difficulty)
        {
            case GameDifficulty.Normal:
                moveSpeed = normal_moveSpeed;
                laneSwitchSpeed = normal_laneSwitchSpeed;
                break;
            
            case GameDifficulty.Hard:
                moveSpeed = hard_moveSpeed;
                laneSwitchSpeed = hard_laneSwitchSpeed;
                break;
            
            case  GameDifficulty.Hardest:
                moveSpeed = hardest_moveSpeed;
                laneSwitchSpeed = hardest_laneSwitchSpeed;
                break;
        }
        
        if (!initialized) return;

        // Run down the hallway toward the player
        trackCenterPos += runDirection * (moveSpeed * Time.deltaTime);

        // Slide sideways toward the current lane (does nothing if we're already in it)
        float targetOffset = manager.GetLaneOffset(currentLane);
        currentLaneOffset = Mathf.MoveTowards(currentLaneOffset, targetOffset, laneSwitchSpeed * Time.deltaTime);

        transform.position = trackCenterPos + trackRight * currentLaneOffset;
    }
}