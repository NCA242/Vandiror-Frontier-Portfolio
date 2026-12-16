
# Combat Health & Armor System

## Overview

This code sample showcases the layered health, armor,
damage processing, and combat feedback systems developed
for **Vandiror: Frontier**.

The system supports multiple zombie archetypes with
different defensive capabilities and visual responses
to incoming damage.

## Design Objectives

- Differentiate enemy durability through armor mechanics.
- Preserve damage overflow when armor is destroyed.
- Provide clear visual feedback during combat.
- Prevent excessive flinching and unintended stun-locking.
- Manage physical debris within a controlled object budget.

## Included Scripts

| Script | Responsibility |
|---|---|
| [ZombieHealth.cs](ZombieHealth.cs) | Damage processing, health management, aggro, death, and hit reactions. |
| [ZombieArmor.cs](ZombieArmor.cs) | Armor absorption, physical detachment, and debris lifecycle management. |

## 1. Layered Health System

Incoming damage is applied to armor before body health.

If an attack exceeds the remaining armor health,
the excess damage is transferred directly to body health
within the same hit.

### Damage Processing Example

| Parameter | Value |
|---|---:|
| Incoming Damage | 80 |
| Remaining Armor | 50 |
| Initial Body Health | 60 |
| Damage Absorbed by Armor | 50 |
| Damage Applied to Body | 30 |
| Remaining Body Health | 30 |

These values are illustrative.

### Design Rationale

Damage overflow ensures that powerful attacks retain
their effectiveness when breaking enemy armor.

Players receive consistent damage outcomes without
losing excess damage to an armor-breaking hit.

Armor also provides a way to create enemy variants
without relying exclusively on increased body health.

## 2. Combat Feedback

The health system supports:

- Directional hit reactions.
- Configurable minimum flinch damage.
- Flinch cooldown.
- Aggro activation upon receiving damage.
- Lethal damage priority.
- Preservation of stun and knockback states.

### Design Rationale

Not every successful attack should interrupt an enemy.

Flinch thresholds and cooldowns allow enemies to remain
responsive while reducing excessive interruptions from
rapid or low-damage attacks.

Lethal damage takes priority over hit reactions,
ensuring that defeated enemies transition directly
into their death behavior.

## 3. Physical Armor Detachment

When armor breaks, its visual representation is detached
from the zombie and converted into physical debris.

### Key Features

- Preservation of world position, rotation, and scale.
- Randomized upward velocity and rotation.
- Ground-focused collision filtering.
- Integration with enemy hit flash.
- Landing-triggered lifetime management.
- Gradual shrinking before destruction.

### Default Debris Parameters

| Parameter | Fallback Value |
|---|---:|
| Armor Pop Force | 4.5 |
| Armor Pop Torque | 12.0 |
| Debris Lifetime | 4.0 s |
| Shrink Duration | 0.4 s |
| Maximum Debris Per Scene | 20 |

Parameters can be configured through ZombieData.

## 4. Debris Management

Detached armor objects are tracked through a
scene-specific registry.

When the configured debris capacity is exceeded,
the oldest registered debris object is removed.

The registry also supports scene-unload cleanup.

This approach limits accumulated physical objects
during large combat encounters.

## Technical Highlights

- Layered damage processing.
- Interface-based damage handling.
- Event-driven combat notifications.
- Data-driven enemy configuration.
- Directional hit reactions using vector dot products.
- Rigidbody and Collider integration.
- Coroutine-based debris lifecycle.
- Scene-specific object capacity management.
- Editor and development-build testing utilities.

## My Contribution

- Defined armor and body health interaction rules.
- Established defensive differences between enemy types.
- Specified armor-breaking and hit feedback behavior.
- Configured enemy combat parameters.
- Playtested damage outcomes and combat readability.
- Iterated on armor detachment and debris behavior.

## AI-Assisted Development

AI-assisted coding tools supported implementation
and technical iteration.

My primary responsibilities included gameplay design,
behavior specification, integration, parameter tuning,
playtesting, and refinement.

## Dependencies & Scope

These scripts reference other components from the
original Unity project, including:

- IDamageable
- ZombieData
- ZombieController
- ZombieAnimatorDriver
- ZombieHitFlash

This sample is intended for portfolio review and is not
a standalone Unity package.
