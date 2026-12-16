using System;
using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Manages the dash ability (Left Shift) for the Peashooter character.
/// Handles forward movement along an ease-out curve, applies action locks,
/// triggers the dash animation, and synchronizes dust, wheel trails, and wind streaks.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerDash : MonoBehaviour
{
    [Header("Dash Settings")]
    [Tooltip("Maximum dash distance (meters). Default: 4.0")]
    [SerializeField] private float dashDistance = 4.0f;

    [Tooltip("Duration of a single dash (seconds). Default: 0.28")]
    [SerializeField] private float dashDuration = 0.28f;

    [Tooltip("Dash cooldown measured from the end of the dash (seconds). Default: 2.5")]
    [SerializeField] private float dashCooldown = 2.5f;

    [Tooltip("Gravitational acceleration that keeps the character grounded during a dash (m/s2).")]
    [SerializeField] private float gravity = 20.0f;

    [Tooltip("Dash progress curve P(t) from 0 to 1. Default: Ease-out P(t) = 1 - (1 - t)^2")]
    [SerializeField] private AnimationCurve dashProgressCurve;

    [Header("Visual Effects (VFX) Settings")]
    [Tooltip("Enables or disables all visual effects (VFX). Default: true")]
    [SerializeField] private bool enableVFX = true;

    [Tooltip("Dust ParticleSystem for the left wheel (Dust_L).")]
    [SerializeField] private ParticleSystem dustL;

    [Tooltip("Dust ParticleSystem for the right wheel (Dust_R).")]
    [SerializeField] private ParticleSystem dustR;

    [Tooltip("TrailRenderer for the left wheel trail (Trail_L).")]
    [SerializeField] private TrailRenderer trailL;

    [Tooltip("TrailRenderer for the right wheel trail (Trail_R).")]
    [SerializeField] private TrailRenderer trailR;

    [Tooltip("Wind streak ParticleSystem for the vehicle body (WindStreaks).")]
    [SerializeField] private ParticleSystem windStreaks;

    [Header("References")]
    [Tooltip("Main camera used to calculate the camera-relative WASD dash direction.")]
    [SerializeField] private Camera mainCamera;

    [Tooltip("Animator for the Peashooter character.")]
    [SerializeField] private Animator animator;

    // Dash lifecycle events
    public event Action OnDashStarted;
    public event Action OnDashEnded;

    // Internal components
    private CharacterController characterController;
    private PlayerShooter playerShooter;
    private PlayerActionState actionState;

    // Dash state
    private bool isDashing = false;
    private float dashStartTime = 0f;
    private float cooldownTimer = 0f;
    private Vector3 dashDirection = Vector3.forward;
    private float previousProgress = 0f;
    private float verticalVelocity = 0f;
    private int stuckFramesCount = 0;

    // Hashing Animator Parameters
    private static readonly int DashHash = Animator.StringToHash("Dash");
    private static readonly int DashSpeedMulHash = Animator.StringToHash("DashSpeedMul");

    // Original dash animation clip length in the FBX (11 frames / 30 fps = 0.3667s)
    private const float DEFAULT_DASH_CLIP_LENGTH = 0.3667f;

    // Public properties
    public bool IsDashing => isDashing;
    public bool IsInvulnerable => isDashing;
    public float CooldownRemaining => Mathf.Max(0f, cooldownTimer);
    public float CooldownNormalized => (dashCooldown > 0f) ? Mathf.Clamp01(cooldownTimer / dashCooldown) : 0f;

    public float DashDistance { get => dashDistance; set => dashDistance = value; }
    public float DashDuration { get => dashDuration; set => dashDuration = value; }
    public float DashCooldown { get => dashCooldown; set => dashCooldown = value; }
    public AnimationCurve DashProgressCurve { get => dashProgressCurve; set => dashProgressCurve = value; }
    public bool EnableVFX { get => enableVFX; set => enableVFX = value; }

    public ParticleSystem DustL { get => dustL; set => dustL = value; }
    public ParticleSystem DustR { get => dustR; set => dustR = value; }

