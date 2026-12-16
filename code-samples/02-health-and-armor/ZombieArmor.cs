using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages reusable armor and protective headgear (Cone, Bucket, Football...):
/// - Absorbs damage before body health.
/// - Supports damage overflow within the same hit.
/// - When armor breaks or the zombie dies: detaches the headgear into the scene debris container, preserving its world pose,
///   and attaches a Rigidbody and Collider with layer overrides to avoid collisions with players, enemies, projectiles, and mines.
/// - Applies randomized pop force and torque based on ZombieData (armorPopForce, armorPopTorque).
/// - Detects landing -> counts down the lifetime (armorDropLifetime) -> gradually shrinks (armorShrinkDuration) -> destroys the debris.
/// - Enforces a scene-wide cap (maxDroppedArmorInScene), removes the oldest debris, and clears registry entries on scene unload.
/// </summary>
[DisallowMultipleComponent]
public class ZombieArmor : MonoBehaviour
{
    [Header("Configuration & References")]
    [Tooltip("Zombie data configuration.")]
    [SerializeField] private ZombieData zombieData;

    [Tooltip("Headgear or armor GameObject worn by the zombie (e.g., Cone).")]
    [SerializeField] private GameObject hatObject;

    [Tooltip("Headgear renderer used to synchronize hit flash effects.")]
    [SerializeField] private Renderer hatRenderer;

    [Tooltip("Reference to ZombieHealth. Automatically assigned if left empty.")]
    [SerializeField] private ZombieHealth zombieHealth;

    [Tooltip("Reference to ZombieHitFlash. Automatically assigned if left empty.")]
    [SerializeField] private ZombieHitFlash zombieHitFlash;

    // Internal state
    private float currentArmorHealth = 0f;
    private bool isDetached = false;
    private ZombieArmorDebris detachedDebris;

    // Public Properties
    public float CurrentArmorHealth => currentArmorHealth;
    public float MaxArmorHealth => zombieData != null ? zombieData.ArmorHealth : 0f;
    public bool HasArmor => currentArmorHealth > 0f && hatObject != null && !isDetached;
    public bool IsBroken => currentArmorHealth <= 0f || isDetached;
    public GameObject HatObject => hatObject;
    public Renderer HatRenderer => hatRenderer;

    // Events
    public event Action<float> OnArmorDamaged;
    public event Action OnArmorBroken;
    public event Action OnArmorLanded;

    private void Awake()
    {
        AutoResolveReferences();
        ResetArmor();
    }

    private void Start()
    {
        RegisterWithFlash();
    }

    private void OnEnable()
    {
        RegisterWithFlash();
    }

    private void OnDisable()
    {
        UnregisterFromFlash();
    }

    private void OnDestroy()
    {
        // 1. Clean up detached headgear debris if its owner (ZombieArmor) is destroyed before the debris expires.
        if (detachedDebris != null && detachedDebris.gameObject != null)
        {
            detachedDebris.ClearOwner();
            Destroy(detachedDebris.gameObject);
            detachedDebris = null;
        }

        // 2. Release callback references to prevent callback retention.
        OnArmorDamaged = null;
        OnArmorBroken = null;
        OnArmorLanded = null;
    }

    public void HandleArmorLanded()
    {
        OnArmorLanded?.Invoke();
    }

    /// <summary>

