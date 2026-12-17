using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{ //Perforce edits
    [Header("Auto-Run Settings")]
    [SerializeField] private float normal_forwardSpeed = 10f;
    [SerializeField] private float hard_forwardSpeed = 15f;
    [SerializeField] private float hardest_forwardSpeed = 20f;
    [SerializeField] private float turnDuration = 0.25f;
    private float forwardSpeed;

    [Header("3-Lane Settings")]
    public float laneDistance = 2.5f;
    [SerializeField] private float normal_laneSwitchSpeed = 12.5f;
    [SerializeField] private float hard_laneSwitchSpeed = 15f;
    [SerializeField] private float hardest_laneSwitchSpeed = 17.5f;
    private float laneSwitchSpeed;
    
    [Header("Jump & Fast-Fall Settings")]
    [SerializeField] private float jumpForce = 13f;
    [SerializeField] private float gravityMultiplier = 2.8f;
    [SerializeField] private float fastFallForce = 20f;
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private InputSystem_Actions controls;
    
    private GameDifficulty _difficulty;

    // -1 = Left Lane, 0 = Center Lane, 1 = Right Lane
    public int currentLane = 0;
    private bool canSwitchLane = true;
    private float jumpBufferCounter;
    private bool isGrounded;

    // Center of the hallway, advanced every physics step
    private Vector3 trackCenterPos;
    private float currentLaneOffset = 0f;
    private Coroutine turnCoroutine;

    // Logical direction of the track. Changes instantly and is always an exact axis,
    // so movement and lanes stay aligned while the visual rotation eases smoothly.
    private Vector3 trackForward = Vector3.forward;
    private Vector3 TrackRight => Vector3.Cross(Vector3.up, trackForward);

    public Vector3 FacingDirection => trackForward;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controls = new InputSystem_Actions();

        // Listen for Left, Right, or Down presses
        controls.Player.Move.performed += ctx =>
        {
            Vector2 input = ctx.ReadValue<Vector2>();

            // Move 1 lane Left or Right
            if (canSwitchLane && Mathf.Abs(input.x) > 0.5f)
            {
                if (input.x > 0.5f) ChangeLane(1);
                else if (input.x < -0.5f) ChangeLane(-1);
                canSwitchLane = false;
            }

            // Slam down fast if pressing Down while in the air
            if (input.y < -0.5f && !isGrounded)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, -fastFallForce, rb.linearVelocity.z);
            }
        };

        // Allow another lane switch once the button is released
        controls.Player.Move.canceled += ctx => canSwitchLane = true;

        // Listen for Jump Pad / Spacebar
        controls.Player.Jump.performed += ctx => jumpBufferCounter = jumpBufferTime;
    }

    private void Start()
    {
        trackCenterPos = rb.position;

        // Snap the starting direction to an exact axis
        Vector3 f = transform.forward;
        trackForward = new Vector3(Mathf.Round(f.x), 0f, Mathf.Round(f.z)).normalized;
        if (trackForward == Vector3.zero) trackForward = Vector3.forward;


        _difficulty = GameManager.instance != null ? MainMenu.difficulty : GameDifficulty.Normal;

        SoundManager.instance.StartRunning();
        


    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    private void ChangeLane(int direction)
    {
        // Keep currentLane strictly between -1 (Left), 0 (Center), and 1 (Right)
        currentLane = Mathf.Clamp(currentLane + direction, -1, 1);
        SoundManager.instance.Play(SoundType.LaneSwitch); //Sound for switching lanes.
    }

    // Called automatically when the player touches a LevelCorner trigger
    public void TurnCorner(float angle, Vector3 cornerCenter)
    {
        // Snap the track center onto the corner's center line
        trackCenterPos = new Vector3(cornerCenter.x, rb.position.y, cornerCenter.z);

        // Instantly change the logical direction and snap it to an exact axis
        // so float error never accumulates over many turns
        trackForward = Quaternion.Euler(0f, angle, 0f) * trackForward;
        trackForward = new Vector3(Mathf.Round(trackForward.x), 0f, Mathf.Round(trackForward.z)).normalized;

        if (turnCoroutine != null)
        {
            StopCoroutine(turnCoroutine);
        }

        turnCoroutine = StartCoroutine(SmoothTurnRoutine());
        SoundManager.instance.Play(SoundType.Turn); //Sound for turning a corner.
    }

    // Only the visual rotation is eased. Movement already uses trackForward.
    private System.Collections.IEnumerator SmoothTurnRoutine()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = Quaternion.LookRotation(trackForward, Vector3.up);
        float elapsed = 0f;

        while (elapsed < turnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / turnDuration);

            // Ease in (slow start) and ease out (slow finish)
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, easedT);
            yield return null;
        }

        transform.rotation = targetRotation;
        turnCoroutine = null;
    }

    private void Update()
    {
        switch (_difficulty)
        {
            case GameDifficulty.Normal:
                forwardSpeed = normal_forwardSpeed;
                laneSwitchSpeed = normal_laneSwitchSpeed;
                break;
            
            case GameDifficulty.Hard:
                forwardSpeed = hard_forwardSpeed;
                laneSwitchSpeed = hard_laneSwitchSpeed;
                break;
            
            case  GameDifficulty.Hardest:
                forwardSpeed = hardest_forwardSpeed;
                laneSwitchSpeed = hardest_laneSwitchSpeed;
                break;
        }
        
        // Check if feet are touching the ground
        isGrounded = groundCheck != null && Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);

        if (jumpBufferCounter > 0f)
            jumpBufferCounter -= Time.deltaTime;

        // Jump when on the ground
        if (jumpBufferCounter > 0f && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpBufferCounter = 0f;
        }
    }

    private void FixedUpdate()
    {
        // 1. Move the center point of the track forward along the logical direction
        trackCenterPos += trackForward * (forwardSpeed * Time.fixedDeltaTime);

        // 2. Smoothly slide our lane offset (-laneDistance, 0, or +laneDistance)
        float targetOffset = currentLane * laneDistance;
        currentLaneOffset = Mathf.MoveTowards(currentLaneOffset, targetOffset, laneSwitchSpeed * Time.fixedDeltaTime);

        // 3. Combine forward position + lane offset + current Y height
        Vector3 finalPos = trackCenterPos + (TrackRight * currentLaneOffset);
        finalPos.y = rb.position.y;

        rb.MovePosition(finalPos);
        

        // Extra gravity so jumps feel snappy and not floaty
        if (!isGrounded)
        {
            rb.linearVelocity += Vector3.up * (Physics.gravity.y * (gravityMultiplier - 1f) * Time.fixedDeltaTime);
        }
    }
    
    public void EnableControls()
    {
        controls.Enable();
    }

    public void DisableControls()
    {
        controls.Disable();
    }
}