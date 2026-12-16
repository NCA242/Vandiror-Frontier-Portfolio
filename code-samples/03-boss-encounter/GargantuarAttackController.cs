using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Vandiror.Gargantuar
{
    [Serializable]
    public class GargantuarMoveData
    {
        public string moveName;
        public string triggerName;
        public float minDistance;
        public float maxDistance;
        public float cooldown;
        public float weight;

        [HideInInspector] public float cooldownTimer;
    }

    [Serializable]
    public class SummonZombieWeight
    {
        public GameObject prefab;
        public float weight;
    }

    /// <summary>
    /// Boss Gargantuar Attack Coordinator & Weighted Random Move Selector.
    /// Manages 4 moves: STOMP, SLAM, CASTING, and SUMMON.
    /// Implements pre-delay facing, direction lock, global attack gap, clean death interruption, and gizmos.
    /// </summary>
    public class GargantuarAttackController : MonoBehaviour
    {
        [Header("Global Settings")]
        [Tooltip("Master switch for automatic move selection. Disable for manual test keys.")]
        public bool autoAttack = true;

        [Tooltip("Rest interval (seconds) after a move finishes before next move can start. Default: 1.5s")]
        [SerializeField] private float globalGap = 1.5f;

        [Tooltip("Initial delay (seconds) on spawn / revive before first move. Default: 1.0s")]
        [SerializeField] private float initialCooldown = 1.0f;

        [Header("Phase 2 Attack Balance")]
        [Tooltip("Minimum pause between attacks while enraged, in seconds.")]
        [SerializeField, Min(0f)] private float phase2MinGap = 0.4f;
        [Tooltip("Multiplier for Stomp, Slam and Casting damage while enraged; Summon is unaffected.")]
        [SerializeField, Min(0f)] private float phase2DamageMultiplier = 1.3f;

        [Tooltip("Pre-delay (seconds) to rotate and face player before attack starts. Default: 0.3s")]
        [SerializeField] private float preDelay = 0.3f;

        [Tooltip("Target layer mask for attack damage. Default: Player layer.")]
        [SerializeField] private LayerMask hitLayers;

        [Header("Moves Pool Configuration")]
        [SerializeField] private List<GargantuarMoveData> moves = new List<GargantuarMoveData>();

        [Header("Skill Animation Speed & Timing")]
        [Tooltip("Playback speed multiplier for Stomp attack animation. Default: 1.0x")]
        [SerializeField, Range(0.1f, 3.0f)] private float stompSpeed = 1f;

        [Tooltip("Playback speed multiplier for Slam attack animation. Default: 1.0x")]
        [SerializeField, Range(0.1f, 3.0f)] private float slamSpeed = 1f;

        [Tooltip("Playback speed multiplier for Casting windup/charge phase (before impact). Default: 1.6x")]
        [SerializeField, Range(0.1f, 3.0f)] private float castWindupSpeed = 1.6f;

        [Tooltip("Playback speed multiplier for Casting slam/impact and recovery phase. Default: 1.4x")]
        [SerializeField, Range(0.1f, 3.0f)] private float castSlamSpeed = 1.4f;

        [Tooltip("Playback speed multiplier for Summon skill animation. Default: 1.0x")]
        [SerializeField, Range(0.1f, 3.0f)] private float summonSpeed = 1f;

        private static readonly int StompSpeedHash = Animator.StringToHash("StompSpeed");
        private static readonly int SlamSpeedHash = Animator.StringToHash("SlamSpeed");
        private static readonly int CastSpeedHash = Animator.StringToHash("CastSpeed");
        private static readonly int SummonSpeedHash = Animator.StringToHash("SummonSpeed");
        private float skillSpeedMultiplier = 1f;

        [Header("1. Stomp Settings")]
        [SerializeField] private float stompMaxRadius = 7.0f;
        [SerializeField] private float stompWaveDuration = 0.6f;
        [SerializeField] private float stompRingThickness = 1.2f;
        [SerializeField] private float stompDamage = 25f;
        [SerializeField] private float stompKnockback = 5.0f;
        [SerializeField] private float stompKnockbackHeight = 1.8f;

        [Header("2. Slam Settings")]
        [SerializeField] private float slamForwardOffset = 3.5f;
        [SerializeField] private float slamRadius = 3.5f;
        [SerializeField] private float slamDamage = 40f;
        [SerializeField] private float slamKnockback = 3.0f;
        [SerializeField] private float slamKnockbackHeight = 1.2f;

        [Header("3. Casting Settings")]
        [SerializeField] private float castWidth = 2.5f;
        [SerializeField] private float castMainLength = 6.0f;
        [SerializeField] private float castExtendLength = 6.0f;
        [SerializeField] private float castMainDamage = 45f;
        [SerializeField] private float castExtendDamage = 25f;
        [SerializeField] private float castKnockback = 4.0f;
        [SerializeField] private float castKnockbackHeight = 1.0f;

        [Header("4. Summon Settings")]
        [SerializeField] private int summonCount = 10;
        [SerializeField] private int summonBatchSize = 2;
        [SerializeField] private float summonBatchInterval = 0.5f;
        [SerializeField] private int summonMaxAlive = 12;
        [SerializeField] private float summonMinSpawnRadius = 5.0f;
        [SerializeField] private float summonMaxSpawnRadius = 12.0f;
        [SerializeField] private float summonMinPlayerDist = 4.0f;
        [SerializeField] private float summonRiseDuration = 1.5f;
        [SerializeField] private List<SummonZombieWeight> summonZombieTypes = new List<SummonZombieWeight>();

        [Header("4b. Boss Disco Summon Settings")]
        [Tooltip("Prefab Disco Zombie được Gargantuar triệu hồi thay thế một số suất zombie thường.")]
        [SerializeField] private GameObject summonDiscoPrefab;
        [Tooltip("Số lượng Disco tối đa mỗi lần Summon ở Phase 1 (thay thế suất zombie thường). Mặc định: 1.")]
        [SerializeField, Min(0)] private int phase1DiscoPerSummon = 1;
        [Tooltip("Số lượng Disco tối đa mỗi lần Summon ở Phase 2 (thay thế suất zombie thường). Mặc định: 2.")]
        [SerializeField, Min(0)] private int phase2DiscoPerSummon = 2;
        [Tooltip("Số lượng Boss-summoned Disco tối đa còn sống đồng thời. Mặc định: 2.")]
        [SerializeField, Min(0)] private int maxAliveBossSummonedDiscos = 2;
        [Tooltip("Giới hạn zombie con còn sống tối đa cho mỗi Disco do Gargantuar triệu hồi. Mặc định: 4.")]
        [SerializeField, Min(1)] private int bossSummonedDiscoMaxMinions = 4;

        [Header("Camera Shake Settings")]
        [SerializeField] private float stompShakeAmplitude = 0.25f;
        [SerializeField] private float slamShakeAmplitude = 0.35f;
        [SerializeField] private float castShakeAmplitude = 0.25f;
        [SerializeField] private float summonShakeAmplitude = 0.15f;

        [Header("References")]
        [SerializeField] private Transform target;
        [SerializeField] private GargantuarHealth health;
        [SerializeField] private GargantuarChase chase;
        [SerializeField] private NavMeshAgent agent;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform rightFootTransform;
        [SerializeField] private Transform rightHandTransform;
        [SerializeField] private Transform leftHandTransform;
        [SerializeField] private GargantuarGroundVFX groundVFX;

        // Runtime attack state
        private bool isAttacking = false;
        private int currentMoveIndex = -1;
        private int lastUsedMoveIndex = -1;
        private float globalGapTimer = 0f;
        private Coroutine activeAttackCoroutine;
        private Coroutine activeSummonCoroutine;

        // Casting locked direction
        private Vector3 lockedCastDirection = Vector3.forward;
        private Vector3 lockedCastOrigin = Vector3.zero;

        // Summon tracking
        private readonly List<GameObject> activeSummonedZombies = new List<GameObject>();
        private readonly List<DiscoController> activeBossSummonedDiscos = new List<DiscoController>();
        private Transform summonedZombiesContainer;
        private GargantuarPhase2 phase2Component;
        private bool reportedBossEncounterActive = false;

        // Phase 2 Enraged state
        private bool isEnraged = false;
        private float currentCooldownMult = 1.0f;
        private float currentAttackSpeedMult = 1.0f;
        private float currentMinWindup = 0.5f;

        public bool IsEnraged => isEnraged;
        public bool IsInPhase2 => isEnraged || (phase2Component != null && phase2Component.IsEnraged);
        public int ActiveBossSummonedDiscoCount => GetActiveBossSummonedDiscoCount();
        public int Phase1DiscoPerSummon => phase1DiscoPerSummon;
        public int Phase2DiscoPerSummon => phase2DiscoPerSummon;
        public int MaxAliveBossSummonedDiscos => maxAliveBossSummonedDiscos;
        public int BossSummonedDiscoMaxMinions => bossSummonedDiscoMaxMinions;
        public int SummonCount => summonCount;
        public int SummonMaxAlive => summonMaxAlive;
        public bool IsPhaseTransitioning { get; set; }
        public float Phase2MinGap { get => phase2MinGap; set => phase2MinGap = Mathf.Max(0f, value); }
        public float Phase2DamageMultiplier { get => phase2DamageMultiplier; set => phase2DamageMultiplier = Mathf.Max(0f, value); }
        public float CurrentCooldownMult => currentCooldownMult;
        public float CurrentAttackSpeedMult => currentAttackSpeedMult;
        public float CurrentMinWindup => currentMinWindup;

        public float StompSpeed { get => stompSpeed; set { stompSpeed = value; ApplySkillSpeeds(); } }
        public float SlamSpeed { get => slamSpeed; set { slamSpeed = value; ApplySkillSpeeds(); } }
        public float CastWindupSpeed { get => castWindupSpeed; set { castWindupSpeed = value; ApplySkillSpeeds(); } }
        public float CastSlamSpeed { get => castSlamSpeed; set { castSlamSpeed = value; ApplySkillSpeeds(); } }
        public float SummonSpeed { get => summonSpeed; set { summonSpeed = value; ApplySkillSpeeds(); } }
        public float CastSpeed { get => castWindupSpeed; set { castWindupSpeed = value; ApplySkillSpeeds(); } }

        public float GetSkillSpeed(int index)
        {
            float baseSpeed = index == 0 ? stompSpeed : index == 1 ? slamSpeed : index == 2 ? castWindupSpeed : summonSpeed;
            return Mathf.Max(0.1f, baseSpeed * skillSpeedMultiplier * currentAttackSpeedMult);
        }

        public float GetCastWindupSpeed()
        {
            return Mathf.Max(0.1f, castWindupSpeed * skillSpeedMultiplier * currentAttackSpeedMult);
        }

        public float GetCastSlamSpeed()
        {
            return Mathf.Max(0.1f, castSlamSpeed * skillSpeedMultiplier * currentAttackSpeedMult);
        }

        public void SetSkillSpeedMultiplier(float multiplier)
        {
            skillSpeedMultiplier = Mathf.Max(0.1f, multiplier);
            ApplySkillSpeeds();
        }

        public void ApplySkillSpeeds()
        {
            if (animator == null)
            {
                return;
            }
            animator.SetFloat(StompSpeedHash, GetSkillSpeed(0));
            animator.SetFloat(SlamSpeedHash, GetSkillSpeed(1));
            animator.SetFloat(CastSpeedHash, GetCastWindupSpeed());
            animator.SetFloat(SummonSpeedHash, GetSkillSpeed(3));
        }

        private void OnValidate()
        {
            if (Application.isPlaying && animator != null) ApplySkillSpeeds();
        }

        public void SetEnraged(bool enraged, float cooldownMult = 0.6f, float attackSpeedMult = 1.25f, float minWindup = 0.5f)
        {
            isEnraged = enraged;
            currentCooldownMult = enraged ? cooldownMult : 1.0f;
            currentAttackSpeedMult = enraged ? attackSpeedMult : 1.0f;
            currentMinWindup = enraged ? minWindup : 0.0f;
            ApplySkillSpeeds();
        }

        public bool IsAttacking => isAttacking;
        public float GlobalGapTimer => globalGapTimer;
        public int ActiveSummonedCount => GetActiveSummonedCount();
        public float StompMaxRadius => stompMaxRadius;
        public float SlamRadius => slamRadius;
        public float CastWidth => castWidth;
        public float CastMainLength => castMainLength;
        public float CastExtendLength => castExtendLength;
        public bool AutoAttackEnabled { get => autoAttack; set => autoAttack = value; }
        public void TriggerStomp() => StartMove(0);
        public void TriggerSlam() => StartMove(1);
        public void TriggerCasting() => StartMove(2);
        public void TriggerSummon() => StartMove(3);

        public int SelectNextMoveTest(float distToPlayer, int lastMoveIdx, bool resetCooldowns = true)
        {
            if (resetCooldowns)
            {
                for (int i = 0; i < moves.Count; i++) moves[i].cooldownTimer = 0f;
            }
            List<int> eligibleIndices = new List<int>();
            for (int i = 0; i < moves.Count; i++)
            {
                var m = moves[i];
                if (m.cooldownTimer > 0f) continue;
                if (m.moveName == "SUMMON")
                {
                    if (distToPlayer < m.minDistance) continue;
                }
                else
                {
                    if (distToPlayer < m.minDistance || distToPlayer > m.maxDistance) continue;
                }
                eligibleIndices.Add(i);
            }
            if (eligibleIndices.Count == 0) return -1;
            if (eligibleIndices.Count > 1 && lastMoveIdx >= 0 && eligibleIndices.Contains(lastMoveIdx))
            {
                eligibleIndices.Remove(lastMoveIdx);
            }
            float totalWeight = 0f;
            foreach (int idx in eligibleIndices)
            {
                totalWeight += Mathf.Max(0.01f, moves[idx].weight);
            }
            float pick = UnityEngine.Random.Range(0f, totalWeight);
            float cumulative = 0f;
            int chosenIndex = eligibleIndices[0];
            foreach (int idx in eligibleIndices)
            {
                cumulative += Mathf.Max(0.01f, moves[idx].weight);
                if (pick <= cumulative)
                {
                    chosenIndex = idx;
                    break;
                }
            }
            return chosenIndex;
        }

        public string GetMoveName(int index) => (index >= 0 && index < moves.Count) ? moves[index].moveName : "None";

        private void Reset()
        {
            InitializeDefaultMoves();
        }

        private void OnEnable()
        {
            if (health == null) health = GetComponent<GargantuarHealth>();
            if (health != null)
            {
                health.OnDeath += CancelAttack;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDeath -= CancelAttack;
            }
            UpdateBossEncounterReservation(false);
        }

        private void OnDestroy()
        {
            UpdateBossEncounterReservation(false);
        }

        private void UpdateBossEncounterReservation(bool active)
        {
            if (reportedBossEncounterActive == active) return;
            reportedBossEncounterActive = active;
            if (ZombieManager.HasInstance)
            {
                ZombieManager.Instance.SetBossEncounterActive(active);
            }
        }

        // Audio & Telemetry Hook Events
        public event Action OnStompImpactEvent;
        public event Action OnSlamImpactEvent;
        public event Action OnCastImpactEvent;
        public event Action OnSummonStartEvent;

        private void Awake()
        {
            if (health == null) health = GetComponent<GargantuarHealth>();
            if (chase == null) chase = GetComponent<GargantuarChase>();
            if (phase2Component == null) phase2Component = GetComponent<GargantuarPhase2>();
            if (agent == null) agent = GetComponent<NavMeshAgent>();
            if (animator == null) animator = GetComponent<Animator>();
            ApplySkillSpeeds();
            if (groundVFX == null) groundVFX = GetComponent<GargantuarGroundVFX>();
            if (groundVFX == null) groundVFX = gameObject.AddComponent<GargantuarGroundVFX>();

            FindReferences();

            if (moves == null || moves.Count == 0)
            {
                InitializeDefaultMoves();
            }

            // Create container for summoned zombies
            var existingContainer = GameObject.Find("SummonedZombies");
            if (existingContainer != null)
            {
                summonedZombiesContainer = existingContainer.transform;
            }
            else
            {
                summonedZombiesContainer = new GameObject("SummonedZombies").transform;
            }
            summonedZombiesContainer.position = Vector3.zero;
            summonedZombiesContainer.rotation = Quaternion.identity;
            summonedZombiesContainer.localScale = Vector3.one;
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            if (enemyLayer >= 0) summonedZombiesContainer.gameObject.layer = enemyLayer;

            globalGapTimer = initialCooldown;
        }

        private void Start()
        {
            FindReferences();
        }

        private void FindReferences()
        {
            if (target == null)
            {
                var p = GameObject.Find("Player_Peashooter");
                if (p == null) p = GameObject.Find("Player");
                if (p != null) target = p.transform;
            }

            if (rightFootTransform == null)
            {
                foreach (var t in GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "Bip01 R Foot" || t.name == "RightFoot")
                    {
                        rightFootTransform = t;
                        break;
                    }
                }
            }
            if (rightHandTransform == null)
            {
                foreach (var t in GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "Bip01 R Hand" || t.name == "RightHand")
                    {
                        rightHandTransform = t;
                        break;
                    }
                }
            }
            if (leftHandTransform == null)
            {
                foreach (var t in GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "Bip01 L Hand" || t.name == "LeftHand")
                    {
                        leftHandTransform = t;
                        break;
                    }
                }
            }

            if (hitLayers.value == 0)
            {
                hitLayers = LayerMask.GetMask("Player");
            }
        }

        public void InitializeDefaultMoves()
        {
            moves = new List<GargantuarMoveData>
            {
                new GargantuarMoveData
                {
                    moveName = "STOMP",
                    triggerName = "Stomp",
                    minDistance = 0f,
                    maxDistance = 4.5f,
                    cooldown = 6.0f,
                    weight = 1.0f,
                    cooldownTimer = 0f
                },
                new GargantuarMoveData
                {
                    moveName = "SLAM",
                    triggerName = "Slam",
                    minDistance = 0f,
                    maxDistance = 6.0f,
                    cooldown = 7.0f,
                    weight = 1.0f,
                    cooldownTimer = 0f
                },
                new GargantuarMoveData
                {
                    moveName = "CASTING",
                    triggerName = "Casting",
                    minDistance = 3.0f,
                    maxDistance = 12.0f,
                    cooldown = 8.0f,
                    weight = 1.0f,
                    cooldownTimer = 0f
                },
                new GargantuarMoveData
                {
                    moveName = "SUMMON",
                    triggerName = "Summon",
                    minDistance = 4.0f,
                    maxDistance = 25.0f,
                    cooldown = 25.0f,
                    weight = 0.7f,
                    cooldownTimer = 8.0f // Initial 8s delay before first summon
                }
            };
        }

        private void Update()
        {
            if (health != null && health.IsDead)
            {
                UpdateBossEncounterReservation(false);
                return;
            }

            bool encounterEngaged = chase == null || chase.IsEngaged;
            UpdateBossEncounterReservation(encounterEngaged);

            // Tick cooldown timers
            for (int i = 0; i < moves.Count; i++)
            {
                if (moves[i].cooldownTimer > 0f)
                {
                    moves[i].cooldownTimer = Mathf.Max(0f, moves[i].cooldownTimer - Time.deltaTime);
                }
            }

            if (globalGapTimer > 0f)
            {
                globalGapTimer = Mathf.Max(0f, globalGapTimer - Time.deltaTime);
            }

            if (!autoAttack || IsPhaseTransitioning || isAttacking || globalGapTimer > 0f || target == null) return;
            if (chase != null && !chase.IsEngaged) return;

            // Attempt move selection
            TrySelectAndExecuteMove();
        }

        #region Move Selection Logic (PHẦN B)

        public bool TrySelectAndExecuteMove()
        {
            if (IsPhaseTransitioning || isAttacking || (health != null && health.IsDead) || target == null) return false;
            if (chase != null && !chase.IsEngaged) return false;

            float distToPlayer = Vector3.Distance(transform.position, target.position);
            int aliveSummons = GetActiveSummonedCount();

            // Find eligible moves
            List<int> eligibleIndices = new List<int>();
            for (int i = 0; i < moves.Count; i++)
            {
                var m = moves[i];
                if (m.cooldownTimer > 0f) continue;

                if (m.moveName == "SUMMON")
                {
                    if (aliveSummons > 4) continue;
                    if (distToPlayer < m.minDistance) continue;
                }
                else
                {
                    if (distToPlayer < m.minDistance || distToPlayer > m.maxDistance) continue;
                }

                eligibleIndices.Add(i);
            }

            if (eligibleIndices.Count == 0) return false;

            // Do not repeat immediately preceding move if alternatives exist
            if (eligibleIndices.Count > 1 && lastUsedMoveIndex >= 0 && eligibleIndices.Contains(lastUsedMoveIndex))
            {
                eligibleIndices.Remove(lastUsedMoveIndex);
            }

            // Weighted random selection
            float totalWeight = 0f;
            foreach (int idx in eligibleIndices)
            {
                totalWeight += Mathf.Max(0.01f, moves[idx].weight);
            }

            float pick = UnityEngine.Random.Range(0f, totalWeight);
            float cumulative = 0f;
            int chosenIndex = eligibleIndices[0];

            foreach (int idx in eligibleIndices)
            {
                cumulative += Mathf.Max(0.01f, moves[idx].weight);
                if (pick <= cumulative)
                {
                    chosenIndex = idx;
                    break;
                }
            }

            // Execute selected move
                        StartMove(chosenIndex);
            return true;
        }

        public void StartMove(int moveIndex)
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead) || moveIndex < 0 || moveIndex >= moves.Count) return;
            if (isAttacking) CancelAttack();

            if (activeAttackCoroutine != null) StopCoroutine(activeAttackCoroutine);
            activeAttackCoroutine = StartCoroutine(ExecuteMoveRoutine(moveIndex));
        }

        private IEnumerator ExecuteMoveRoutine(int moveIndex)
        {
            isAttacking = true;
            currentMoveIndex = moveIndex;
            var move = moves[moveIndex];

            // 1. Stop Chase / NavMeshAgent
            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
            }

            // 2. Pre-delay facing Player
            float elapsed = 0f;
            while (elapsed < preDelay)
            {
                if (health != null && health.IsDead) { CancelAttack(); yield break; }
                elapsed += Time.deltaTime;
                if (target != null)
                {
                    Vector3 lookDir = target.position - transform.position;
                    lookDir.y = 0f;
                    if (lookDir.sqrMagnitude > 0.001f)
                    {
                        Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
                        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, 720f * Time.deltaTime);
                    }
                }
                yield return null;
            }

            // Lock direction for Casting
            lockedCastDirection = transform.forward;
            lockedCastOrigin = transform.position;

            // 3. Trigger Animator
            if (animator != null && !string.IsNullOrEmpty(move.triggerName))
            {
                animator.ResetTrigger("Stomp");
                animator.ResetTrigger("Slam");
                animator.ResetTrigger("Casting");
                animator.ResetTrigger("Summon");

                // Ensure initial speed is set (especially CastWindupSpeed for casting)
                ApplySkillSpeeds();
                animator.SetTrigger(move.triggerName);
            }

            // Estimate recovery wait time based on clip length
            float clipLength = 2.0f;
            if (move.moveName == "STOMP") clipLength = 1.867f;
            else if (move.moveName == "SLAM") clipLength = 4.617f;
            else if (move.moveName == "CASTING") clipLength = 2.950f;
            else if (move.moveName == "SUMMON") clipLength = 4.050f;

            // Include the fixed exit blend to avoid unlocking before the state returns to Idle.
            float animationTime = 0f;
            while (animationTime < clipLength)
            {
                float effectiveSpeed = (moveIndex == 2)
                    ? (animationTime < 1.900f ? GetCastWindupSpeed() : GetCastSlamSpeed())
                    : GetSkillSpeed(moveIndex);
                animationTime += Time.deltaTime * effectiveSpeed;
                yield return null;
            }
            float postBuffer = (moveIndex == 1 ? 0.1f : 0.15f) / GetSkillSpeed(moveIndex);
            yield return new WaitForSeconds(postBuffer);

            // 4. Move finished
            FinishCurrentMove();
        }

        private void FinishCurrentMove()
        {
            if (!isAttacking) return;

            if (currentMoveIndex >= 0 && currentMoveIndex < moves.Count)
            {
                moves[currentMoveIndex].cooldownTimer = moves[currentMoveIndex].cooldown * currentCooldownMult;
                lastUsedMoveIndex = currentMoveIndex;
            }

            isAttacking = false;
            currentMoveIndex = -1;
            globalGapTimer = isEnraged ? Mathf.Max(phase2MinGap, globalGap * currentCooldownMult) : globalGap;
            ApplySkillSpeeds();

            // Resume NavMeshAgent
            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh && (health == null || !health.IsDead))
            {
                agent.isStopped = false;
            }

            activeAttackCoroutine = null;
        }

        public void CancelAttack()
        {
            if (activeAttackCoroutine != null)
            {
                StopCoroutine(activeAttackCoroutine);
                activeAttackCoroutine = null;
            }

            if (activeSummonCoroutine != null)
            {
                StopCoroutine(activeSummonCoroutine);
                activeSummonCoroutine = null;
            }

            if (groundVFX != null)
            {
                groundVFX.CancelAllVFX();
            }

            isAttacking = false;
            currentMoveIndex = -1;
            ApplySkillSpeeds();
            if (animator != null)
            {
                animator.ResetTrigger("Stomp");
                animator.ResetTrigger("Slam");
                animator.ResetTrigger("Casting");
                animator.ResetTrigger("Summon");
            }
        }

        public void ResetAttackState()
        {
            CancelAttack();
            if (activeSummonCoroutine != null)
            {
                StopCoroutine(activeSummonCoroutine);
                activeSummonCoroutine = null;
            }

            for (int i = 0; i < moves.Count; i++)
            {
                moves[i].cooldownTimer = moves[i].moveName == "SUMMON" ? (8.0f * currentCooldownMult) : 0f;
            }

            globalGapTimer = isEnraged ? Mathf.Max(phase2MinGap, initialCooldown * currentCooldownMult) : initialCooldown;
            lastUsedMoveIndex = -1;

            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }
        }

        #endregion

        #region Animation Events: STOMP

        public void OnStompWindup()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            Vector3 center = GetStompCenterWorld();
            float baseWindup = (44f - 15f) / 60f; // 0.483s
            float windupDuration = baseWindup / GetSkillSpeed(0);
            if (groundVFX != null)
            {
                groundVFX.SpawnWarningCircle(center, stompMaxRadius, windupDuration);
                groundVFX.SpawnWindupEnergyGathering(rightFootTransform != null ? rightFootTransform : transform, new Color(1.0f, 0.6f, 0.15f), windupDuration);
            }
        }

        public void OnStompImpact()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            OnStompImpactEvent?.Invoke();
            Vector3 center = GetStompCenterWorld();
            float waveDur = stompWaveDuration / GetSkillSpeed(0);

            if (groundVFX != null)
            {
                groundVFX.SpawnStompShockwave(
                    center,
                    stompMaxRadius,
                    waveDur,
                    stompRingThickness,
                    stompDamage * (isEnraged ? phase2DamageMultiplier : 1f),
                    hitLayers,
                    stompKnockback,
                    stompKnockbackHeight
                );
            }

            TriggerCameraShake(stompShakeAmplitude);
        }

        #endregion

        #region Animation Events: SLAM

        public void OnSlamWindup()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            Vector3 center = transform.position + transform.forward * slamForwardOffset;
            float baseWindup = (105f - 20f) / 60f; // ~1.417s
            float windupDuration = baseWindup / GetSkillSpeed(1);
            if (groundVFX != null)
            {
                groundVFX.SpawnWarningCircle(center, slamRadius, windupDuration);
                groundVFX.SpawnWindupEnergyGathering(rightHandTransform != null ? rightHandTransform : transform, new Color(1.0f, 0.35f, 0.1f), windupDuration);
            }
        }

        public void OnSlamImpact()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            OnSlamImpactEvent?.Invoke();
            Vector3 center = transform.position + transform.forward * slamForwardOffset;

            if (groundVFX != null)
            {
                groundVFX.SpawnSlamShockwave(
                    center,
                    slamRadius,
                    slamDamage * (isEnraged ? phase2DamageMultiplier : 1f),
                    hitLayers,
                    slamKnockback,
                    slamKnockbackHeight
                );
            }

            TriggerCameraShake(slamShakeAmplitude);
        }

        #endregion

        #region Animation Events: CASTING

        public void OnCastWindup()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            float baseWindup = (114f - 25f) / 60f; // ~1.483s
            float windupDuration = baseWindup / GetCastWindupSpeed();
            if (groundVFX != null)
            {
                groundVFX.SpawnWarningBox(lockedCastOrigin, lockedCastDirection, castWidth, castMainLength + castExtendLength, windupDuration);
                groundVFX.SpawnWindupEnergyGathering(rightHandTransform != null ? rightHandTransform : transform, new Color(0.2f, 1.0f, 0.75f), windupDuration);
            }
        }

        public void OnCastImpact()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            OnCastImpactEvent?.Invoke();

            // Accelerate slam strike follow-through & recovery
            if (animator != null)
            {
                animator.SetFloat(CastSpeedHash, GetCastSlamSpeed());
            }

            if (groundVFX != null)
            {
                groundVFX.SpawnCastLinearWave(
                    lockedCastOrigin,
                    lockedCastDirection,
                    castWidth,
                    castMainLength,
                    castExtendLength,
                    castMainDamage * (isEnraged ? phase2DamageMultiplier : 1f),
                    castExtendDamage * (isEnraged ? phase2DamageMultiplier : 1f),
                    hitLayers,
                    castKnockback,
                    castKnockbackHeight
                );
            }

            TriggerCameraShake(castShakeAmplitude);
        }

        #endregion

        #region Animation Events: SUMMON (PHẦN D)

        public void OnSummonStart()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;
            OnSummonStartEvent?.Invoke();
            float baseWindup = (47f - 15f) / 60f; // 0.533s from start to release
            float windupDuration = baseWindup / GetSkillSpeed(3);
            if (groundVFX != null)
            {
                groundVFX.SpawnDustBurst(transform.position, 3.5f, 0.6f);
                groundVFX.SpawnSummonNecroticVFX(transform.position, 4.5f, 3.8f);
                groundVFX.SpawnWindupEnergyGathering(leftHandTransform != null ? leftHandTransform : transform, new Color(0.75f, 0.35f, 1.0f), windupDuration);
                groundVFX.SpawnWindupEnergyGathering(rightHandTransform != null ? rightHandTransform : transform, new Color(0.75f, 0.35f, 1.0f), windupDuration);
            }
        }

        public void OnSummonRelease()
        {
            if (IsPhaseTransitioning || (health != null && health.IsDead)) return;

            TriggerCameraShake(summonShakeAmplitude);

            if (activeSummonCoroutine != null) StopCoroutine(activeSummonCoroutine);
            activeSummonCoroutine = StartCoroutine(SummonBatchesRoutine());
        }

        private IEnumerator SummonBatchesRoutine()
        {
            int batches = Mathf.CeilToInt((float)summonCount / summonBatchSize);
            int spawnedTotal = 0;

            // Phase 1: tối đa 1 Disco; Phase 2: tối đa 2 Disco — thay thế suất zombie thường, KHÔNG cộng thêm vào summonCount
            int targetDiscosThisCast = IsInPhase2 ? phase2DiscoPerSummon : phase1DiscoPerSummon;
            int discosSpawnedThisCast = 0;

            for (int b = 0; b < batches; b++)
            {
                if (health != null && health.IsDead) yield break;

                int batchSize = Mathf.Min(summonBatchSize, summonCount - spawnedTotal);
                for (int i = 0; i < batchSize; i++)
                {
                    if (health != null && health.IsDead) yield break;
                    if (GetActiveSummonedCount() >= summonMaxAlive) break;
                    if (ZombieManager.HasInstance && !ZombieManager.Instance.CanWakeZombie()) break;

                    // Rải Disco ở wave đầu (b=0) và wave thứ 3 (b=2) nếu Phase 2; cho phép thử lại ở các slot kế nếu wave trước chưa có chỗ
                    bool isPreferredDiscoSlot = (discosSpawnedThisCast == 0 && b >= 0) ||
                                                (discosSpawnedThisCast == 1 && b >= 2) ||
                                                (discosSpawnedThisCast >= 2);
                    bool wantDisco = isPreferredDiscoSlot && CanSpawnBossSummonedDiscoNow(discosSpawnedThisCast, targetDiscosThisCast);

                    bool spawnedDisco;
                    SpawnSingleZombie(wantDisco, out spawnedDisco);
                    if (spawnedDisco)
                    {
                        discosSpawnedThisCast++;
                    }
                    spawnedTotal++;
                }

                if (b < batches - 1)
                {
                    yield return new WaitForSeconds(summonBatchInterval / GetSkillSpeed(3));
                }
            }

            activeSummonCoroutine = null;
        }

        private bool CanSpawnBossSummonedDiscoNow(int discosSpawnedThisCast, int targetDiscosThisCast)
        {
            if (summonDiscoPrefab == null) return false;
            if (targetDiscosThisCast <= 0 || discosSpawnedThisCast >= targetDiscosThisCast) return false;
            if (GetActiveBossSummonedDiscoCount() >= maxAliveBossSummonedDiscos) return false;
            if (ZombieManager.HasInstance && !ZombieManager.Instance.CanSpawnBossSummonedDisco()) return false;
            return true;
        }

        private void SpawnSingleZombie(bool trySpawnDisco, out bool spawnedAsDisco)
        {
            spawnedAsDisco = false;

            // Find valid Humanoid NavMesh position
            Vector3 spawnPos;
            if (!TryFindValidSpawnPosition(out spawnPos)) return;

            GameObject prefabToSpawn = null;
            bool spawningDisco = false;

            if (trySpawnDisco && summonDiscoPrefab != null)
            {
                bool localCapOk = GetActiveBossSummonedDiscoCount() < maxAliveBossSummonedDiscos;
                bool globalCapOk = !ZombieManager.HasInstance || ZombieManager.Instance.CanSpawnBossSummonedDisco();
                if (localCapOk && globalCapOk)
                {
                    prefabToSpawn = summonDiscoPrefab;
                    spawningDisco = true;
                }
            }

            if (prefabToSpawn == null)
            {
                prefabToSpawn = PickRandomZombiePrefab();
                if (prefabToSpawn == null) return;
            }

            // Spawn at underground Y (-2.2m)
            Vector3 undergroundPos = new Vector3(spawnPos.x, spawnPos.y - 2.2f, spawnPos.z);
            var zombie = Instantiate(prefabToSpawn, undergroundPos, Quaternion.identity, summonedZombiesContainer);

            int eLayer = LayerMask.NameToLayer("Enemy");
            if (eLayer >= 0)
            {
                zombie.layer = eLayer;
                foreach (Transform c in zombie.GetComponentsInChildren<Transform>(true))
                {
                    c.gameObject.layer = eLayer;
                }
            }
            zombie.tag = "Enemy";

            foreach (var smr in zombie.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                smr.updateWhenOffscreen = true;
            }

            if (spawningDisco)
            {
                var discoCtrl = zombie.GetComponent<DiscoController>();
                if (discoCtrl != null)
                {
                    discoCtrl.ConfigureAsBossSummonedDisco(bossSummonedDiscoMaxMinions);
                    bool registered = !ZombieManager.HasInstance || ZombieManager.Instance.RegisterBossSummonedDisco(discoCtrl);
                    if (!registered)
                    {
                        // Global cap bị đầy đúng thời điểm spawn -> hủy Disco và fallback sang zombie thường
                        Destroy(zombie);
                        SpawnSingleZombie(false, out spawnedAsDisco);
                        return;
                    }

                    activeBossSummonedDiscos.Add(discoCtrl);
                    discoCtrl.OnDeath += HandleBossSummonedDiscoDied;
                    spawnedAsDisco = true;
                }
            }

            activeSummonedZombies.Add(zombie);

            // Handle rising
            StartCoroutine(ZombieRiseRoutine(zombie, spawnPos.y, summonRiseDuration));
        }

        private void HandleBossSummonedDiscoDied(DiscoController deadDisco)
        {
            if (deadDisco == null) return;
            deadDisco.OnDeath -= HandleBossSummonedDiscoDied;
            activeBossSummonedDiscos.Remove(deadDisco);
            activeSummonedZombies.Remove(deadDisco.gameObject);
        }

        private IEnumerator ZombieRiseRoutine(GameObject zombie, float targetGroundY, float duration)
        {
            if (zombie == null) yield break;

            // 1. Temporarily disable Agent, Colliders, Movement/Attack, and DiscoController during underground rise
            var agentComp = zombie.GetComponent<NavMeshAgent>();
            var colComp = zombie.GetComponent<Collider>();
            var movementComp = zombie.GetComponent<ZombieMovement>();
            var attackComp = zombie.GetComponent<ZombieAttack>();
            var discoComp = zombie.GetComponent<DiscoController>();

            if (agentComp != null) agentComp.enabled = false;
            if (colComp != null) colComp.enabled = false;
            if (movementComp != null) movementComp.enabled = false;
            if (attackComp != null) attackComp.enabled = false;
            if (discoComp != null) discoComp.SetEmerging(true);

            // Spawn telegraph crack & dust & necrotic rune
            if (groundVFX != null)
            {
                Vector3 surfacePos = new Vector3(zombie.transform.position.x, targetGroundY, zombie.transform.position.z);
                groundVFX.SpawnGroundCrack(surfacePos, 1.2f, duration + 0.5f);
                groundVFX.SpawnDustBurst(surfacePos, 1.0f, duration);
                groundVFX.SpawnSummonNecroticVFX(surfacePos, 1.0f, duration + 0.6f);
                groundVFX.SpawnVerticalDustPuff(surfacePos, 1.5f, 0.45f);
            }

            float elapsed = 0f;
            float startY = zombie.transform.position.y;

            while (elapsed < duration && zombie != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Ease-out rising: P(t) = 1 - (1 - t)^2
                float smoothT = 1.0f - (1.0f - t) * (1.0f - t);
                float curY = Mathf.Lerp(startY, targetGroundY, smoothT);

                Vector3 p = zombie.transform.position;
                p.y = curY;
                zombie.transform.position = p;

                yield return null;
            }

            if (zombie == null) yield break;

            // Ensure exact ground placement
            Vector3 finalPos = zombie.transform.position;
            finalPos.y = targetGroundY;
            zombie.transform.position = finalPos;

            // 2. Restore components
            if (colComp != null) colComp.enabled = true;
            if (movementComp != null) movementComp.enabled = true;
            if (attackComp != null) attackComp.enabled = true;

            // Restore EXACT original look: clear any leftover property block on all renderers
            foreach (var r in zombie.GetComponentsInChildren<Renderer>(true))
            {
                r.SetPropertyBlock(null);
            }

            // Enable NavMeshAgent on Humanoid NavMesh
            if (agentComp != null)
            {
                agentComp.enabled = true;
                if (agentComp.isOnNavMesh)
                {
                    agentComp.Warp(finalPos);
                }
            }

            if (discoComp != null && !discoComp.IsDead)
            {
                discoComp.SetEmerging(false);
            }
        }

        private bool TryFindValidSpawnPosition(out Vector3 validPos)
        {
            validPos = Vector3.zero;
            Vector3 bossPos = transform.position;
            Vector3 playerPos = target != null ? target.position : bossPos;

            // Luôn sample trên Humanoid NavMesh (agentTypeID = 0) để không nhầm Giant NavMesh của Gargantuar
            NavMeshQueryFilter humanoidFilter = new NavMeshQueryFilter
            {
                agentTypeID = 0,
                areaMask = NavMesh.AllAreas
            };

            for (int attempt = 0; attempt < 15; attempt++)
            {
                float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
                float dist = UnityEngine.Random.Range(summonMinSpawnRadius, summonMaxSpawnRadius);
                Vector3 candidate = bossPos + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3.0f, humanoidFilter))
                {
                    // Không spawn trên mái nhà hoặc chênh độ cao bất thường so với mặt sàn Boss Arena
                    if (Mathf.Abs(hit.position.y - bossPos.y) > 3.0f) continue;

                    // Check distance from player
                    if (Vector3.Distance(hit.position, playerPos) < summonMinPlayerDist) continue;

                    // Check distance from boss center so Disco/zombie never overlaps Gargantuar
                    float distToBossXZ = Vector2.Distance(new Vector2(hit.position.x, hit.position.z), new Vector2(bossPos.x, bossPos.z));
                    if (distToBossXZ < 3.0f) continue;

                    // Check distance from other active summons
                    bool tooClose = false;
                    foreach (var other in activeSummonedZombies)
                    {
                        if (other != null && Vector3.Distance(hit.position, other.transform.position) < 1.5f)
                        {
                            tooClose = true;
                            break;
                        }
                    }
                    if (tooClose) continue;

                    validPos = hit.position;
                    return true;
                }
            }

            return false;
        }

        private GameObject PickRandomZombiePrefab()
        {
            if (summonZombieTypes == null || summonZombieTypes.Count == 0) return null;

            float totalWeight = 0f;
            foreach (var item in summonZombieTypes)
            {
                if (item.prefab != null) totalWeight += Mathf.Max(0.01f, item.weight);
            }
            if (totalWeight <= 0f) return null;

            float roll = UnityEngine.Random.Range(0f, totalWeight);
            float cumulative = 0f;
            foreach (var item in summonZombieTypes)
            {
                if (item.prefab == null) continue;
                cumulative += Mathf.Max(0.01f, item.weight);
                if (roll <= cumulative) return item.prefab;
            }

            return summonZombieTypes[0].prefab;
        }

        private int GetActiveBossSummonedDiscoCount()
        {
            for (int i = activeBossSummonedDiscos.Count - 1; i >= 0; i--)
            {
                var d = activeBossSummonedDiscos[i];
                if (d == null || d.IsDead || !d.gameObject.activeInHierarchy)
                {
                    activeBossSummonedDiscos.RemoveAt(i);
                }
            }
            return activeBossSummonedDiscos.Count;
        }

        private int GetActiveSummonedCount()
        {
            int count = 0;
            for (int i = activeSummonedZombies.Count - 1; i >= 0; i--)
            {
                var obj = activeSummonedZombies[i];
                if (obj == null || !obj.activeInHierarchy)
                {
                    activeSummonedZombies.RemoveAt(i);
                    continue;
                }

                var zHealth = obj.GetComponent<ZombieHealth>();
                if (zHealth != null && zHealth.IsDead)
                {
                    activeSummonedZombies.RemoveAt(i);
                    continue;
                }

                var dCtrl = obj.GetComponent<DiscoController>();
                if (dCtrl != null && dCtrl.IsDead)
                {
                    activeSummonedZombies.RemoveAt(i);
                    continue;
                }

                count++;
            }
            return count;
        }

        #endregion

        #region Helpers & Debug Context Menu

        private Vector3 GetStompCenterWorld()
        {
            Vector3 center = transform.position;
            if (rightFootTransform != null)
            {
                center = rightFootTransform.position;
            }
            center.y = transform.position.y;
            return center;
        }

        private void TriggerCameraShake(float amplitude)
        {
            var cam = Camera.main;
            if (cam != null)
            {
                var camFollow = cam.GetComponent<CameraFollow>();
                if (camFollow != null)
                {
                    camFollow.Shake(amplitude, 0.25f, true);
                }
            }
        }

        [ContextMenu("Force Stomp")]
        public void ForceStomp()
        {
            int idx = moves.FindIndex(m => m.moveName == "STOMP");
            if (idx >= 0) StartMove(idx);
        }

        [ContextMenu("Force Slam")]
        public void ForceSlam()
        {
            int idx = moves.FindIndex(m => m.moveName == "SLAM");
            if (idx >= 0) StartMove(idx);
        }

        [ContextMenu("Force Casting")]
        public void ForceCasting()
        {
            int idx = moves.FindIndex(m => m.moveName == "CASTING");
            if (idx >= 0) StartMove(idx);
        }

        [ContextMenu("Force Summon")]
        public void ForceSummon()
        {
            int idx = moves.FindIndex(m => m.moveName == "SUMMON");
            if (idx >= 0) StartMove(idx);
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 pos = transform.position;

            // Trigger Ranges (Yellow)
            Gizmos.color = new Color(1f, 0.92f, 0.016f, 0.5f);
            Gizmos.DrawWireSphere(pos, 4.5f); // Stomp
            Gizmos.DrawWireSphere(pos, 6.0f); // Slam
            Gizmos.DrawWireSphere(pos, 12.0f); // Casting

            // Damage Shapes (Red)
            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.7f);
            // Stomp
            Gizmos.DrawWireSphere(pos, stompMaxRadius);
            // Slam
            Gizmos.DrawWireSphere(pos + transform.forward * slamForwardOffset, slamRadius);
            // Casting Box
            Vector3 castCenter = pos + transform.forward * ((castMainLength + castExtendLength) * 0.5f);
            Matrix4x4 oldMat = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(castCenter, transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(castWidth, 1.0f, castMainLength + castExtendLength));
            Gizmos.matrix = oldMat;
        }

        #endregion
    }
}
