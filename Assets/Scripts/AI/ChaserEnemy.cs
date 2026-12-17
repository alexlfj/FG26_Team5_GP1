using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChaserEnemy : EnemyBase
{
    [Header("Chasing")]
    [SerializeField] private float reactionDelay = 0.6f;

    [Header("Lane Switch Warning")]
    [SerializeField] private Renderer[] tintRenderers;
    [Tooltip("A plain yellow material. The model swaps to it during each blink, then back to its original materials.")]
    [SerializeField] private Material warningMaterial;
    [SerializeField] private float warningTime = 0.4f;
    [SerializeField] private float blinkInterval = 0.1f;

    private bool isReacting;
    private float reactionTimer;
    private bool isTinted;

    private Renderer[] swapRenderers;
    private Material[][] originalMaterials;
    private Material[][] warningMaterialSets;

    protected override void Awake()
    {
        base.Awake();

        List<Renderer> found = new List<Renderer>();
        if (tintRenderers != null)
        {
            foreach (Renderer r in tintRenderers)
            {
                if (r != null) found.Add(r);
            }
        }

        swapRenderers = found.ToArray();
        originalMaterials = new Material[swapRenderers.Length][];
        warningMaterialSets = new Material[swapRenderers.Length][];

        if (warningMaterial == null)
        {
            Debug.LogWarning($"{name}: no Warning Material assigned, so the lane switch warning won't show.", this);
            return;
        }

        for (int i = 0; i < swapRenderers.Length; i++)
        {
            // sharedMaterials: no per-enemy copies are made, and the original materials are put back exactly
            originalMaterials[i] = swapRenderers[i].sharedMaterials;

            // The warning material fills every material slot of the renderer
            warningMaterialSets[i] = new Material[originalMaterials[i].Length];
            for (int j = 0; j < warningMaterialSets[i].Length; j++)
            {
                warningMaterialSets[i][j] = warningMaterial;
            }
        }
    }

    // Reset chasing state when taken out of the pool
    protected override void OnEnable()
    {
        base.OnEnable();
        isReacting = false;
        SetWarning(false);
    }

    // Virtual so AttackerEnemy can extend it (call base.Update() from an override)
    protected virtual void Update()
    {
        if (movement.IsSwitching || movement.LaneLocked)
        {
            SetWarning(false);
            return;
        }

        int playerLane = EnemyManager.Instance.PlayerLane;

        if (playerLane == movement.CurrentLane)
        {
            isReacting = false;
            SetWarning(false);
            return;
        }

        // Start reaction timer when we notice the player is in a different lane
        if (!isReacting)
        {
            isReacting = true;
            reactionTimer = reactionDelay;
        }

        reactionTimer -= Time.deltaTime;

        // Blink in the last stretch before the switch
        bool blinkOn = reactionTimer > 0f
                       && reactionTimer <= warningTime
                       && Mathf.FloorToInt(reactionTimer / blinkInterval) % 2 == 0;
        SetWarning(blinkOn);

        if (reactionTimer > 0f) return;

        // Move one lane toward the player
        isReacting = false;
        SetWarning(false);
        int direction = (int)Mathf.Sign(playerLane - movement.CurrentLane);
        movement.TrySwitchLane(direction);
    }

    // Swaps the model to the warning material, or puts its original materials back
    private void SetWarning(bool on)
    {
        if (warningMaterial == null || on == isTinted) return;
        isTinted = on;

        for (int i = 0; i < swapRenderers.Length; i++)
        {
            swapRenderers[i].sharedMaterials = on ? warningMaterialSets[i] : originalMaterials[i];
        }
    }

    protected override void OnPlayerContact()
    {
        GameManager.instance.RemoveScore(contactScoreLoss);
        CameraShake.Instance.Shake();
        ScreenFlash.Instance.Flash();
        PlayerFlash.Instance.FlashOnHit();
        SoundManager.instance.Play(SoundType.PlayerHit);
    }
}