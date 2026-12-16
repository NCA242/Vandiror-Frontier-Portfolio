
using System;
using UnityEngine;

/// <summary>
/// Action sources that can impose state locks on the player.
/// </summary>
public enum ActionLockSource
{
    None = 0,
    Dash = 1,
    ExplosiveShot = 2,
    SkillQ = 3,
    SkillE = 4,
    Ultimate = 5
}

/// <summary>
/// Centralized management of player action locks and movement speed.
/// Allows abilities (Dash, RMB ExplosiveShot, Q, E, Ultimate) to register
/// and release their own locks without interfering with one another.
/// </summary>
public class PlayerActionState : MonoBehaviour
{
    // Data structure for storing lock information for each action source
    private struct LockData
    {
        public bool isActive;
        public bool canMove;
        public bool canBasicShoot;
        public bool canStartSkill;
        public bool canStartRmb;
        public bool canDash;
        public float speedMultiplier;
    }

    // Fixed-size array corresponding to ActionLockSource enum values (Zero GC Alloc)
    private readonly LockData[] locks = new LockData[6];

    // Aggregated state properties
    public bool CanMove { get; private set; } = true;
    public bool CanBasicShoot { get; private set; } = true;
    public bool CanStartSkill { get; private set; } = true;
    public bool CanStartRmb { get; private set; } = true;
    public bool CanDash { get; private set; } = true;
    public float MoveSpeedMultiplier { get; private set; } = 1.0f;

    private void Awake()
    {
        RecalculateState();
    }

    /// <summary>
    /// Registers a state lock from a specific action source.
    /// </summary>
    public void SetLock(ActionLockSource source, bool canMove, bool canBasicShoot, bool canStartSkill, bool canDash, float speedMultiplier = 1.0f, bool? canStartRmb = null)
    {
        int index = (int)source;
        if (index <= 0 || index >= locks.Length) return;

        locks[index].isActive = true;
        locks[index].canMove = canMove;
        locks[index].canBasicShoot = canBasicShoot;
        locks[index].canStartSkill = canStartSkill;
        locks[index].canStartRmb = canStartRmb ?? canStartSkill;
        locks[index].canDash = canDash;
        locks[index].speedMultiplier = Mathf.Clamp(speedMultiplier, 0.0f, 2.0f);

        RecalculateState();
    }

    /// <summary>
    /// Updates dash availability during an ability cast
    /// (e.g., after the RMB projectile has been spawned).
    /// </summary>
    public void SetCanDashForSource(ActionLockSource source, bool canDash)
    {
        int index = (int)source;
        if (index <= 0 || index >= locks.Length) return;

        if (locks[index].isActive)
        {
            locks[index].canDash = canDash;
            RecalculateState();
        }
    }

    /// <summary>
    /// Completely releases the lock of an action source when its action ends.
    /// </summary>
    public void ClearLock(ActionLockSource source)
    {
        int index = (int)source;
        if (index <= 0 || index >= locks.Length) return;

        locks[index].isActive = false;
        locks[index].canMove = true;
        locks[index].canBasicShoot = true;
        locks[index].canStartSkill = true;
        locks[index].canStartRmb = true;
        locks[index].canDash = true;
        locks[index].speedMultiplier = 1.0f;

        RecalculateState();
    }

    /// <summary>
    /// Clears all active locks (used during respawning or scene transitions).
    /// </summary>
    public void ClearAllLocks()
    {
        for (int i = 0; i < locks.Length; i++)
        {
            locks[i] = default;
            locks[i].canMove = true;
            locks[i].canBasicShoot = true;
            locks[i].canStartSkill = true;
            locks[i].canStartRmb = true;
            locks[i].canDash = true;
            locks[i].speedMultiplier = 1.0f;
        }

        RecalculateState();
    }

    /// <summary>
    /// Recalculates the overall state based on all active action sources.
    /// Rule: an action is prohibited if at least one active source restricts it.
    /// The lowest movement speed multiplier is applied.
    /// </summary>
    private void RecalculateState()
    {
        bool move = true;
        bool basicShoot = true;
        bool startSkill = true;
        bool startRmb = true;
        bool dash = true;
        float minSpeedMul = 1.0f;

        for (int i = 1; i < locks.Length; i++)
        {
            if (locks[i].isActive)
            {
                if (!locks[i].canMove) move = false;
                if (!locks[i].canBasicShoot) basicShoot = false;
                if (!locks[i].canStartSkill) startSkill = false;
                if (!locks[i].canStartRmb) startRmb = false;
                if (!locks[i].canDash) dash = false;
                if (locks[i].speedMultiplier < minSpeedMul) minSpeedMul = locks[i].speedMultiplier;
            }
        }

        CanMove = move;
        CanBasicShoot = basicShoot;
        CanStartSkill = startSkill;
        CanStartRmb = startRmb;
        CanDash = dash;
        MoveSpeedMultiplier = minSpeedMul;
    }
}
