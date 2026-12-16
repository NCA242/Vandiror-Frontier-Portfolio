
# Elite Enemy AI - Disco Zombie

## Overview

This code sample showcases the behavior and combat
systems developed for the Disco Zombie, an elite
summoner enemy in **Vandiror: Frontier**.

Unlike regular zombies that primarily approach
the player, Disco maintains distance, retreats
when threatened, and summons additional enemies.

Its role is to introduce tactical variety and
encourage target prioritization during combat.

## Design Objectives

- Create a distinct enemy archetype.
- Introduce ranged-spacing behavior without
  relying on direct ranged attacks.
- Encourage target prioritization.
- Provide counterplay through crowd-control abilities.
- Maintain recognizable movement and animation.
- Limit enemy population growth.

## Included Script

| Script | Responsibility |
|---|---|
| [DiscoController.cs](DiscoController.cs) | Movement AI, Moonwalk animation, summoning, combat states, and lifecycle management. |

## 1. Enemy Archetype

| Attribute | Description |
|---|---|
| Enemy Type | Elite Summoner |
| Combat Role | Pressure and enemy reinforcement |
| Movement Style | Distance management and retreat |
| Primary Ability | Summon additional zombies |
| Counterplay | Crowd control and target prioritization |
| Default Health | 240 HP |

## 2. Distance-Based Movement AI

The movement system uses a finite state machine
with three primary movement states.

| State | Behavior |
|---|---|
| Chase | Approaches the player. |
| Stand | Maintains the current position. |
| Retreat | Moves away from the player while facing them. |

### Default Movement Parameters

| Parameter | Value |
|---|---:|
| Base Movement Speed | 1.625 m/s |
| Retreat Trigger Distance | Below 4.0 m |
| Retreat Stop Distance | At least 4.8 m |
| Chase Trigger from Stand | Above 6.0 m |
| Minimum State Duration | 0.4 s |
| Engagement Range | 22 m |
| Disengagement Range | 45 m |

The exact transition depends on the current
movement state.

### Design Rationale

Separate transition thresholds create a hysteresis
region between movement states.

This reduces rapid switching between chasing,
standing, and retreating when the player moves
near a distance threshold.

A minimum state duration further stabilizes
movement behavior.

## 3. Moonwalk Animation Synchronization

Disco retains its orientation toward the player
while retreating.

The walking animation uses a signed speed multiplier
derived from measured movement rather than relying
exclusively on the requested navigation speed.

### Key Features

- Actual displacement measurement.
- Direction detection using vector dot products.
- Positive animation speed for forward movement.
- Negative animation speed for Moonwalk.
- Velocity deadzone for stationary movement.
- Acceleration and deceleration smoothing.
- Corner and obstacle detection.

### Design Rationale

The Moonwalk provides a recognizable visual identity
that reinforces the enemy's retreat behavior.

Using measured displacement helps reduce foot
sliding and unwanted walking animations when
movement is obstructed.

## 4. Summoning Ability

Disco summons up to four regular zombies in a
cross-shaped formation.

The default formation aligns with the top-down camera.

### Default Summoning Parameters

| Parameter | Value |
|---|---:|
| Cast Trigger Distance | 8 m |
| Cast Cooldown | 12 s |
| Maximum Minions Per Cast | 4 |
| Normal Disco Minion Capacity | 8 |
| Boss-Summoned Disco Capacity | 4 |
| Spawn Stagger | 0.15 s |
| Rise Duration | 1.0 s |
| Capacity Retry Delay | 3.0 s |

Actual spawn counts depend on available slots,
valid NavMesh positions, and global enemy budgets.

### Formation Modes

- CameraAligned
- WorldAxes
- DiscoLocal

Camera-relative formation is the default option.

### Design Rationale

The cross-shaped formation provides recognizable
enemy placement around the summoner.

Staggered emergence and visual feedback help
communicate the arrival of additional enemies.

## 5. Summon Ownership & Population Control

The system distinguishes between three
Disco spawn sources:

| Spawn Source | Purpose |
|---|---|
| NormalZone | Standard elite enemy encounters. |
| GuaranteedBossArea | Dedicated boss-area encounter. |
| BossSummoned | Reinforcement created by Gargantuar. |

Normal and guaranteed Disco enemies use
the base minion capacity.

Boss-summoned Discos support a separate
per-instance capacity override.

The summoning system also prevents Disco
from selecting another Disco as a minion.

### Design Rationale

Different spawn sources require different
population budgets.

Per-instance limits allow boss encounters
to control reinforcement pressure without
modifying the shared enemy prefab configuration.

## 6. Counterplay & Combat States

Disco supports four primary activity states:

- Moving
- Casting
- Stunned
- Dead

The summoning ability can be interrupted
by stun effects when enabled.

An interrupted cast starts its configured cooldown.

Additional combat mechanics include:

- Damage-triggered aggro.
- Hit flash feedback.
- Knockback.
- Slow effects.
- Stun feedback.
- Death and corpse cleanup.

### Design Rationale

Interruptible summoning creates an opportunity
for players to use crowd-control abilities
strategically.

Prioritizing Disco or interrupting its summon
can reduce the number of active enemies,
rewarding informed combat decisions.

## Technical Highlights

- Finite state machine architecture.
- Distance hysteresis.
- NavMesh-based chasing and retreating.
- Measured-velocity animation synchronization.
- Camera-relative spawn formations.
- Weighted prefab selection.
- Coroutine-based summoning.
- Per-instance population limits.
- Crowd-control integration.
- Object pool reset support.

## My Contribution

- Defined the elite enemy's combat role.
- Designed distance-management behavior.
- Specified Moonwalk animation requirements.
- Designed the summoning formation.
- Established summon limits and counterplay rules.
- Configured and adjusted gameplay parameters.
- Playtested and refined enemy behavior.

## AI-Assisted Development

AI-assisted coding tools supported implementation
and technical iteration.

My primary responsibilities included enemy design,
gameplay requirements, integration,
parameter tuning, playtesting, and refinement.

## Dependencies & Scope

The controller references additional systems
from the original Unity project, including:

- ZombieManager
- ZombieController
- ZombieMovement
- ZombieAttack
- ZombieHitFlash
- ZombieStunFeedback
- GargantuarGroundVFX
- GameFlowManager
- Unity NavMeshAgent

This sample is intended for portfolio review
and is not a standalone Unity package.
