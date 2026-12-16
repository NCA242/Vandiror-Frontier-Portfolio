
# Gargantuar Boss Encounter

## Overview

This code sample showcases the attack coordination,
weighted move selection, phase-based difficulty scaling,
and enemy summoning systems developed for the Gargantuar
boss encounter in **Vandiror: Frontier**.

The encounter is designed around positioning,
attack recognition, resource management,
and escalating combat pressure.

## Design Objectives

- Create a varied and readable boss encounter.
- Encourage active positioning and skill-based evasion.
- Avoid repetitive attack patterns.
- Provide recognizable attack telegraphs.
- Increase difficulty through multiple gameplay dimensions.
- Control enemy density during summoning phases.

## Included Script

| Script | Responsibility |
|---|---|
| [GargantuarAttackController.cs](GargantuarAttackController.cs) | Boss attack selection, execution, phase scaling, and summoning. |

## 1. Boss Move Pool

Gargantuar has four primary combat abilities.

| Ability | Description | Intended Player Response |
|---|---|---|
| Stomp | Expanding circular shockwave. | Reposition or evade. |
| Slam | Heavy area attack in front of the boss. | Move outside the impact area. |
| Casting | Directional linear shockwave. | Evade the locked attack direction. |
| Summon | Spawns additional enemies around the boss. | Manage enemy pressure and positioning. |

### Default Attack Parameters

| Ability | Selection Range | Cooldown | Weight |
|---|---:|---:|---:|
| Stomp | 0-4.5 m | 6 s | 1.0 |
| Slam | 0-6 m | 7 s | 1.0 |
| Casting | 3-12 m | 8 s | 1.0 |
| Summon | At least 4 m | 25 s | 0.7 |

Values represent source-code defaults and may be
overridden through the Unity Inspector.

The current Summon selection logic checks minimum
distance but does not enforce a maximum distance.

## 2. Weighted Attack Selection

The boss does not select attacks through unrestricted
randomization.

Each automatic attack selection considers:

- Distance to the player.
- Individual ability cooldowns.
- Current encounter state.
- Previously used ability.
- Number of active summoned enemies.
- Configurable selection weights.

When multiple eligible abilities are available,
the previously used ability is excluded from
the selection pool.

A weighted random selection is then performed
among the remaining eligible abilities.

### Design Rationale

This approach introduces variation while preserving
consistent combat rules.

Distance requirements encourage the player to consider
positioning, while cooldowns and repetition prevention
reduce monotonous attack sequences.

## 3. Attack Readability & Counterplay

The attack execution system supports:

- Pre-attack facing.
- Windup animations.
- Ground warning indicators.
- Direction locking for Casting.
- Animation-event-driven attack impacts.
- Recovery periods between attacks.
- Camera shake and visual feedback.

### Design Rationale

Powerful attacks should communicate their danger
before dealing damage.

Warning indicators and direction locking provide
opportunities for players to recognize threats,
reposition, and respond using their movement abilities.

## 4. Phase-Based Difficulty Scaling

The second phase increases encounter pressure through
multiple configurable gameplay parameters.

| Parameter | Phase 1 | Phase 2 |
|---|---:|---:|
| Damage Multiplier | 1.0x | 1.3x |
| Attack Speed Multiplier | 1.0x | 1.25x |
| Cooldown Multiplier | 1.0x | 0.6x |
| Global Attack Gap | 1.5 s | 0.9 s |
| Maximum Disco Per Summon | 1 | 2 |

Values reflect default configuration and default
SetEnraged method arguments.

Summoning itself is unaffected by the attack
damage multiplier.

### Design Rationale

Difficulty escalation is not limited to increasing damage.

Faster attacks, shorter recovery opportunities,
and changes in enemy composition create a more
demanding combat rhythm during the second phase.

## 5. Phase-Based Enemy Summoning

The boss summons enemies in staggered batches
around the encounter area.

Disco Zombies can replace regular zombie spawn slots
depending on the current boss phase.

### Summoning Rules

- Phase 1: up to one Disco per summon.
- Phase 2: up to two Discos per summon.
- Maximum two boss-summoned Discos alive simultaneously.
- Maximum four active minions per boss-summoned Disco.
- Regular zombies serve as fallback when Disco slots
  are unavailable.
- Global enemy budgets are checked during summoning.

Disco Zombies replace regular spawn slots instead
of increasing the configured summon count.

### Design Rationale

Disco Zombies introduce additional tactical pressure
through their own summoning abilities.

Population limits help prevent recursive enemy
summoning from overwhelming the encounter.

## 6. Spawn Placement

The summoning system evaluates candidate positions
using the Humanoid NavMesh.

Placement checks include:

- Distance from the player.
- Distance from the boss.
- Vertical differences from the encounter surface.
- Proximity to other summoned enemies.

Enemies emerge from underground with visual effects
before their movement and attack components are restored.

## Technical Highlights

- Weighted random decision-making.
- Distance-based attack eligibility.
- Per-ability cooldown management.
- Phase-dependent combat modifiers.
- Coroutine-based attack sequencing.
- Animation-event integration.
- NavMesh-based spawn validation.
- Local and global enemy population limits.

## My Contribution

- Defined the boss ability set and intended combat role.
- Established attack behavior and selection requirements.
- Configured attack ranges, timing, and damage parameters.
- Designed phase-based difficulty escalation.
- Defined enemy summoning restrictions.
- Playtested and refined the encounter.

## AI-Assisted Development

AI-assisted coding tools supported implementation,
debugging, and technical iteration.

My primary responsibilities included encounter design,
gameplay requirements, system integration,
parameter tuning, playtesting, and refinement.

## Dependencies & Scope

The controller references other project components,
including:

- GargantuarHealth
- GargantuarChase
- GargantuarPhase2
- GargantuarGroundVFX
- ZombieManager
- DiscoController
- Unity NavMeshAgent

This sample represents one part of the original
boss encounter and is intended for portfolio review,
not standalone execution.
