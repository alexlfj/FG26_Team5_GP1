using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Inherited the ChaserEnemy class so it can chase the player and switch lanes
public class AttackerEnemy : ChaserEnemy
{
    private enum AttackPhase
    {
        Waiting,
        Windup,
        Attacking
    }

    [Header("Attack Settings")]
    [SerializeField] private float attackInterval = 3f;
    [SerializeField] private float windupTime = 0.7f;
    [SerializeField] private float attackDuration = 0.3f;
    [SerializeField] private int attackScoreLoss = 2;

    private bool isWindingUp;
    private float attackTimer;
    private AttackPhase phase;
    private Collider attackHitbox;

    protected override void Awake()
    {
        base.Awake();
        attackHitbox = transform.Find("AttackHitbox").GetComponent<Collider>();
    }

    // Reset attack state when the enemy is taken out of the pool
    protected override void OnEnable()
    {
        base.OnEnable();
        EnterWaiting();
    }

    protected override void Update()
    {
        base.Update();

        attackTimer -= Time.deltaTime;
        if (attackTimer > 0f) return;

        // Cycle through the attack phases
        switch (phase)
        {
            case AttackPhase.Waiting: StartWindup(); break;
            case AttackPhase.Windup: StartAttack(); break;
            case AttackPhase.Attacking: EnterWaiting(); break;
        }
    }

    private void EnterWaiting()
    {
        phase = AttackPhase.Waiting;
        attackTimer = attackInterval;
        SetHitbox(false);
    }

    private void StartWindup()
    {
        phase = AttackPhase.Windup;
        attackTimer = windupTime;
    }

    private void StartAttack()
    {
        phase = AttackPhase.Attacking;
        attackTimer = attackDuration;
        SetHitbox(true);
    }

    private void SetHitbox(bool active)
    {
        attackHitbox.enabled = active;
    }

    protected override void OnPlayerContact()
    {
        GameManager.instance.RemoveScore(contactScoreLoss);
        CameraShake.Instance.Shake();
        ScreenFlash.Instance.Flash();
        PlayerFlash.Instance.FlashOnHit();
        SoundManager.instance.Play(SoundType.PlayerHit);
    }

    public void OnAttackHit()
    {
        GameManager.instance.RemoveScore(attackScoreLoss);
        CameraShake.Instance.Shake();
        ScreenFlash.Instance.Flash();
        PlayerFlash.Instance.FlashOnHit();
        SoundManager.instance.Play(SoundType.PlayerHit);
    }
}