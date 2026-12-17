using UnityEngine;

public class PlayerMeleeCombat : MonoBehaviour
{
    [Header("Regular Attack")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private AnimationClip attackClip;
    private float attackCooldown;

    private PlayerMovement _playerMovement;
    private Quaternion _playerRotation;

    private Vector3 attackBox;

    [Header("Perfect Hit")]
    [SerializeField] private LayerMask perfectZoneLayers;
    [SerializeField] private Vector3 perfectZoneOffset = new Vector3(0f, 0f, 0.15f);
    [SerializeField] private Vector3 perfectZoneHalfExtents = new Vector3(1f, 1f, 0.1f);

    private readonly System.Collections.Generic.HashSet<EnemyBase> perfectEnemies = new System.Collections.Generic.HashSet<EnemyBase>();

    [Header("Special Attack")]
    [SerializeField] private float powerAttackRadius = 15f;

    [Header("Weapon Visual Scaling")]
    [SerializeField] private GameObject weaponVisual;
    [SerializeField] private GameObject weaponUltimateVisual;
    //[SerializeField] private Vector3 normalScale = Vector3.one;
    //[SerializeField] private Vector3 powerUpScale = new Vector3(1.5f, 1.5f, 1.5f);

    [Header("Animation")]
    [SerializeField] private Animator animator;

    private InputSystem_Actions controls;
    private float nextAttackTime;
    private bool hasPowerUp = false;

    public bool HasPowerUp => hasPowerUp;

    private void Awake()
    {
        controls = new InputSystem_Actions();

        // Left Pad -> Special Melee Attack
        controls.Player.Attack.performed += ctx => TryPowerAttack();

        // Right Pad -> Regular Melee Attack
        controls.Player.Interact.performed += ctx => TryRegularAttack();

        _playerMovement = GetComponent<PlayerMovement>();
        attackBox = new Vector3(1f, 1f, attackRange / 2f);

        attackCooldown = attackClip.length;
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        /*if (weaponVisual != null)
        {
            weaponVisual.localScale = normalScale;
        }

        // Your friend's collectible script calls this when the player picks up the power-up!
        {
            if (weaponVisual != null)

                weaponVisual.localScale = powerUpScale;
        }*/
    }

    private void Update()
    {
        _playerRotation = Quaternion.LookRotation(_playerMovement.FacingDirection);
    }

    private void OnValidate()
    {
        attackBox = new Vector3(1f, 1f, attackRange / 2f);
    }

    private void TryRegularAttack()
    {
        if (Time.time >= nextAttackTime && attackPoint != null)
        {
            animator.CrossFadeInFixedTime("Attack", 0.1f, 0, 0f);
            SoundManager.instance.Play(SoundType.Attack);
            nextAttackTime = Time.time + attackCooldown - 0.28f; // Number chosen to cut animation short at the optimal time
            StartCoroutine(MeleeSwingWindow());
        }
    }

    private System.Collections.IEnumerator MeleeSwingWindow()
    {
        float endTime = Time.time + attackCooldown - 0.28f;

        while (Time.time < endTime)
        {
            // Work out which enemies have their perfect zone inside our perfect zone this frame
            CollectPerfectEnemies();

            Collider[] hitEnemies = Physics.OverlapBox(attackPoint.position, attackBox, _playerRotation, enemyLayers);

            foreach (Collider enemy in hitEnemies)
            {
                if (enemy != null)
                {
                    EnemyBase root = enemy.GetComponentInParent<EnemyBase>();

                    // Not an enemy, or already defeated earlier in this loop
                    if (root == null || !root.gameObject.activeSelf) continue;

                    DefeatEnemy(root, perfectEnemies.Contains(root));
                }
            }
            yield return null;
        }
    }

    // Fills perfectEnemies with every enemy whose perfect-zone collider overlaps the player's perfect zone
    private void CollectPerfectEnemies()
    {
        perfectEnemies.Clear();

        Vector3 center = attackPoint.position + _playerRotation * perfectZoneOffset;
        Collider[] zones = Physics.OverlapBox(center, perfectZoneHalfExtents, _playerRotation, perfectZoneLayers, QueryTriggerInteraction.Collide);

        foreach (Collider zone in zones)
        {
            if (zone.TryGetComponent(out EnemyPerfectZone perfectZone) && perfectZone.Owner != null)
            {
                perfectEnemies.Add(perfectZone.Owner);
            }
        }
    }

    private void TryPowerAttack()
    {
        // Only works if the player collected a power-up first!
        if (!hasPowerUp)
        {
            Debug.Log("No power-up collected! Cannot perform special attack.");
            return;
        }

        hasPowerUp = false;

        if (weaponVisual != null && weaponUltimateVisual != null)
        {
            weaponUltimateVisual.SetActive(false);
            weaponVisual.SetActive(true);
            //weaponVisual.localScale = normalScale;
        }

        animator.SetTrigger("UltimateAttack");
        SoundManager.instance.Play(SoundType.SpecialAttack);

        Debug.Log("Used special attack!");
    }

    public void CollectPowerUp()
    {
        hasPowerUp = true;
        if (weaponVisual != null && weaponUltimateVisual != null)
        {
            weaponVisual.SetActive(false);
            weaponUltimateVisual.SetActive(true);
            //weaponVisual.localScale = powerUpScale;
        }

        SoundManager.instance.Play(SoundType.UltimateCharged);
    }

    private void DefeatEnemy(EnemyBase enemy, bool perfectHit)
    {
        GameManager.instance.AddScore(perfectHit ? enemy.perfectKillScore : enemy.killScore);
        SoundManager.instance.Play(enemy.DeathSound);
        EnemyManager.Instance.KillEnemy(enemy.gameObject);
    }

    private void OnDrawGizmos()
    {
        if (attackPoint == null) return;

        Quaternion rotation = _playerMovement != null
            ? Quaternion.LookRotation(_playerMovement.FacingDirection)
            : transform.rotation;

        Gizmos.matrix = Matrix4x4.TRS(attackPoint.position, rotation, Vector3.one);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(Vector3.zero, attackBox * 2f);

        // Perfect zone
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(perfectZoneOffset, perfectZoneHalfExtents * 2f);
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