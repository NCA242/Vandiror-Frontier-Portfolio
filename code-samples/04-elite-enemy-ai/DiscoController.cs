using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Vandiror.Gargantuar;

/// <summary>
/// Overall activity state of the Disco Zombie.
/// </summary>
public enum DiscoState
{
    Moving,
    Casting,
    Stunned,
    Dead
}

/// <summary>
/// Distance-maintaining movement state (chase / stand / retreat).
/// </summary>
public enum DiscoMoveState
{
    Chase,
    Stand,
    Retreat
}

/// <summary>
/// Disco spawn source classification for ownership, minion caps, and Guaranteed Boss Encounter protection.
/// </summary>
public enum DiscoSpawnSource
{
    NormalZone = 0,
    GuaranteedBossArea = 1,
    BossSummoned = 2
}

/// <summary>
/// Axis alignment mode for the four-zombie summon cross.
/// </summary>
public enum SummonAxisMode
{
    CameraAligned, // Aligned with the top-down camera screen (top/bottom/right/left)
    WorldAxes,     // Aligned with world axes (+Z/-Z/+X/-X)
    DiscoLocal     // Aligned with Disco's facing direction (front/back/right/left)
}

/// <summary>
/// Controls the special Disco enemy (Elite / Mini-Boss):
/// - Intelligent distance management (Retreat < 4.0m, Stand 4.8m - 6.0m, Chase > 6.0m).
/// - Moonwalk: plays Disco_Walk backward using a negative WalkSpeedMultiplier while facing the player.
/// - Measures actual velocity every frame to eliminate walking in place when blocked.
/// - Summons four zombies in a camera-aligned cross (top, bottom, right, left) around Disco.
/// - Accepts all damage sources (standard shots, explosions, mines, turrets) with a URP-compatible white Hit Flash.
/// - Stunned (1.5s) and knocked back by Explosive Shot / mines; safely interrupts summoning when canBeInterruptedByStun = true.
/// - Reuses ZombieStunFeedback (yellow body tint and two stars orbiting the head).
/// </summary>
[SelectionBase]
[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider), typeof(Rigidbody))]
public class DiscoController : MonoBehaviour, IDamageable, IKnockbackable, IKnockbackReceiver, IStunnable, ISlowable
{
    #region Serialized Fields

    [Header("1. Movement & Retreat")]
    [Tooltip("Movement speed when chasing the player (m/s). Default matches Worker: 1.625 m/s.")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 1.625f;

    [Tooltip("Retreat speed multiplier (default 1.0 = 1.625 m/s).")]
    [SerializeField, Range(0.5f, 2.0f)] private float retreatSpeedMultiplier = 1.0f;

    [Tooltip("Movement acceleration (m/s²).")]
    [SerializeField, Range(1f, 40f)] private float moveAcceleration = 12f;

    [Tooltip("Braking deceleration (m/s²).")]
    [SerializeField, Range(1f, 40f)] private float moveDeceleration = 16f;

    [Tooltip("Begin retreating when the player is closer than this distance (m). Default: 4.0m.")]
    [SerializeField, Min(1.0f)] private float retreatBelowDistance = 4.0f;

    [Tooltip("Continue retreating until the distance reaches or exceeds this value, then stop (m). Default: 4.8m.")]
    [SerializeField, Min(1.5f)] private float retreatUntilDistance = 4.8f;

    [Tooltip("Chase the player when the distance exceeds this value (m). Default: 6.0m.")]
    [SerializeField, Min(2.0f)] private float approachAboveDistance = 6.0f;

    [Tooltip("Minimum duration of each movement state (chase/retreat/stand) to prevent jitter (seconds). Default: 0.4s.")]
    [SerializeField, Min(0.1f)] private float minMoveStateTime = 0.4f;

    [Tooltip("NavMeshAgent stopping distance to prevent collider overlap when the player approaches (m). Default: 0.5m.")]
    [SerializeField, Min(0.2f)] private float agentStoppingDistance = 0.5f;

    [Tooltip("Rotation speed when facing the player (degrees/second). Default: 360 degrees/s.")]
    [SerializeField, Range(90f, 720f)] private float turnSpeed = 360f;

