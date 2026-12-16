using System;
using UnityEngine;

/// <summary>
/// Manages zombie health and damage processing:
/// - Implements IDamageable.TakeDamage(float), using the player's position as the fallback damage source.
/// - Provides a TakeDamage(float, Vector3) overload for debugging, context menu actions, and precise collision testing.
/// - Lethal damage priority: triggers immediate death without activating a flinch reaction.
/// - Flinch gate (flinchEnabled & flinchMinDamage): prevents flinching when disabled or when damage is below the threshold, while preserving all damage events, including lethal hits.
/// - Flinch cooldown and hit direction calculation using Vector3.Dot with transform.right (HitLeft/HitRight).
/// - Preserves existing states without interrupting stun or knockback during flinch reactions.
/// </summary>
public class ZombieHealth : MonoBehaviour, IDamageable
{
    [Header("Configuration & References")]
    [Tooltip("Zombie data configuration.")]
    [SerializeField] private ZombieData zombieData;

    [Tooltip("Reference to ZombieController. Automatically assigned if left empty.")]
    [SerializeField] private ZombieController controller;

    [Tooltip("Reference to AnimatorDriver. Automatically assigned if left empty.")]
    [SerializeField] private ZombieAnimatorDriver animatorDriver;

    [Tooltip("Reference to ZombieArmor. Automatically assigned if left empty.")]
    [SerializeField] private ZombieArmor zombieArmor;

    // Internal state
    private float currentHealth = 60f;
    private float lastFlinchTime = -999f;
    private Transform playerTransform;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => zombieData != null ? zombieData.MaxHealth : 60f;
    public bool IsDead => currentHealth <= 0f;
    public ZombieData Data => zombieData;
    public ZombieArmor Armor => zombieArmor;

    public event Action<float, Vector3> OnDamaged;
    public event Action OnDied;

    private void Awake()
    {
        if (controller == null) controller = GetComponent<ZombieController>();
        if (animatorDriver == null) animatorDriver = GetComponent<ZombieAnimatorDriver>();
        if (zombieArmor == null) zombieArmor = GetComponent<ZombieArmor>();
        ResetHealth();
    }

    private void Start()
    {
        FindPlayer();
    }

    /// <summary>
    /// Configures references from an Editor builder or at runtime without using reflection.
    /// </summary>
    public void Setup(ZombieData data, ZombieController zombieController = null, ZombieAnimatorDriver driver = null, ZombieArmor armor = null)
    {
        if (data != null) zombieData = data;
        if (zombieController != null) controller = zombieController;
        if (driver != null) animatorDriver = driver;
        if (armor != null) zombieArmor = armor;
        ResetHealth();
    }

    public void ResetHealth()
    {
        currentHealth = MaxHealth;
    }

    private void FindPlayer()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }
    }

    private Vector3 GetFallbackSourcePosition()
    {
        if (playerTransform == null) FindPlayer();
        if (playerTransform != null) return playerTransform.position;
        return transform.position - transform.forward * 2.0f;
    }

    #region IDamageable

    /// <summary>
    /// Receives damage through the standard IDamageable interface.
    /// Falls back to the player's position when detailed damage source information is unavailable.
    /// </summary>
    public void TakeDamage(float amount)
    {
        TakeDamage(amount, GetFallbackSourcePosition());
    }

    #endregion

    /// <summary>
    /// Damage overload that accepts the source position for accurate hit reaction direction calculation.
    /// </summary>
    public void TakeDamage(float amount, Vector3 sourcePosition)
    {
        if (IsDead || (controller != null && controller.IsDead) || float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0) return;

        float actualAbsorbed = 0f;
        float remainingDamage = amount;

        if (zombieArmor != null && zombieArmor.HasArmor)
        {
            float prevArmor = zombieArmor.CurrentArmorHealth;
            remainingDamage = zombieArmor.AbsorbDamage(amount);
            actualAbsorbed = Mathf.Max(0f, prevArmor - zombieArmor.CurrentArmorHealth);
        }

        float bodyApplied = 0f;
        if (remainingDamage > 0f && currentHealth > 0f)
        {
            bodyApplied = Mathf.Min(remainingDamage, currentHealth);
            currentHealth -= bodyApplied;
        }

        // Fires the OnDamaged event with the total damage actually applied (armor absorption + body damage)
        // For basic zombies (without armor): actualAbsorbed = 0, bodyApplied = clamped damage (preserves basic zombie behavior)
        float totalApplied = actualAbsorbed + bodyApplied;
        OnDamaged?.Invoke(totalApplied, sourcePosition);

        // Identifies the player as a valid damage source (cached reference to avoid repeated scene-wide searches)
        if (playerTransform == null) FindPlayer();
        bool isLethal = currentHealth <= 0f;

        // Triggers aggro on damage immediately, independently of flinchEnabled and flinchMinDamage.
        // For lethal hits, allows a single-hop alert to nearby allies before death without transitioning the dying zombie into Chase.
        if (totalApplied > 0f && controller != null && playerTransform != null)
        {
            controller.OnDamagedByPlayer(playerTransform, isLethal);
        }

        // 1. Lethal damage priority
        if (isLethal)
        {
            currentHealth = 0f;
            if (zombieArmor != null && zombieArmor.HasArmor)
            {
                zombieArmor.DetachAndPopArmor();
            }
            if (controller != null)
            {
                controller.HandleDeath();
            }
            OnDied?.Invoke();
            return; // Never trigger a flinch reaction after death
        }

        // 2. Trigger flinch reaction
        ProcessFlinchReaction(sourcePosition, totalApplied);
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [ContextMenu("Debug/Test Hit Left")]
    private void DebugHitLeft() { if (Application.isPlaying) TakeDamage(1, transform.position - transform.right * 2); }
    [ContextMenu("Debug/Test Hit Right")]
    private void DebugHitRight() { if (Application.isPlaying) TakeDamage(1, transform.position + transform.right * 2); }
    [ContextMenu("Debug/Damage 30")]
    private void DebugDamage30() { if (Application.isPlaying) TakeDamage(30, GetFallbackSourcePosition()); }
    [ContextMenu("Debug/Break Armor")]
    private void DebugBreakArmor()
    {
        if (Application.isPlaying && zombieArmor != null && zombieArmor.HasArmor)
        {
            TakeDamage(zombieArmor.CurrentArmorHealth, GetFallbackSourcePosition());
        }
    }
    [ContextMenu("Debug/Kill With Armor")]
    private void DebugKillWithArmor()
    {
        if (!Application.isPlaying) return;
        float lethal = currentHealth + (zombieArmor != null && zombieArmor.HasArmor ? zombieArmor.CurrentArmorHealth : 0f) + 1f;
        TakeDamage(lethal, GetFallbackSourcePosition());
    }
#endif

    private void ProcessFlinchReaction(Vector3 sourcePosition, float damageAmount)
    {
        if (zombieData == null) return;

        // Flinch gate: only triggers when flinchEnabled is true and damage meets or exceeds flinchMinDamage
        if (!zombieData.FlinchEnabled || damageAmount < zombieData.FlinchMinDamage)
        {
            return;
        }

        // Prevents interruption of special states (Stunned, Knockback)
        if (controller != null && !controller.CanFlinch())
        {
            return;
        }

        // Checks the flinch cooldown
        if (Time.time < lastFlinchTime + zombieData.FlinchCooldown)
        {
            return;
        }

        lastFlinchTime = Time.time;

        // Calculates the hit direction using the dot product with transform.right
        Vector3 toSource = sourcePosition - transform.position;
        toSource.y = 0f;

        if (animatorDriver != null)
        {
            if (toSource.sqrMagnitude > 0.0001f)
            {
                float dotRight = Vector3.Dot(transform.right, toSource.normalized);
                if (dotRight > 0f)
                {
                    animatorDriver.TriggerHitRight();
                }
                else
                {
                    animatorDriver.TriggerHitLeft();
                }
            }
            else
            {
                animatorDriver.TriggerHitLeft();
            }
        }

        if (controller != null)
        {
            controller.HandleHit();
        }
    }
}
