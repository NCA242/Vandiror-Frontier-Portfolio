# Player Combat and Dash

Code samples for the player combat and dash section.

# Player Combat & Dash System

## Overview

This code sample showcases the centralized player action management
and directional dash ability developed for **Vandiror: Frontier**,
a 3D top-down action survival game built with Unity.

## Design Objectives

- Deliver responsive and satisfying movement.
- Prevent conflicts between overlapping combat abilities.
- Encourage active positioning and skill-based evasion.
- Maintain consistent visual feedback during combat.
- Support flexible gameplay balancing through the Unity Inspector.

## Included Scripts

| Script | Responsibility |
|---|---|
| [PlayerActionState.cs](PlayerActionState.cs) | Centralized action locks and movement restrictions. |
| [PlayerDash.cs](PlayerDash.cs) | Directional dash, invulnerability, cooldown, animation, and VFX. |

## 1. Centralized Action State

Multiple player abilities can impose movement and combat restrictions
during their execution.

Instead of allowing individual abilities to overwrite shared player
states, the system manages restrictions through independent
action-lock sources.

### Key Features

- Independent locks for Dash, Explosive Shot, Skill Q, Skill E,
  and Ultimate.
- Centralized movement and combat permissions.
- Movement speed modifier aggregation.
- Selective lock removal without affecting other abilities.

### Design Rationale

The system reduces unintended interactions between abilities
and supports consistent combat rules.

For example, ending a dash should not automatically remove
restrictions imposed by another active ability.

## 2. Directional Dash Ability

The dash provides a short burst of movement that allows players
to reposition, evade incoming attacks, and escape dangerous
combat situations.

### Default Gameplay Parameters

| Parameter | Value |
|---|---:|
| Dash Distance | 4.0 m |
| Dash Duration | 0.28 s |
| Cooldown | 2.5 s |
| Input | Shift |
| Movement Curve | Quadratic Ease-Out |
| Invulnerability | During Dash |
| Direction | Camera-relative movement input |

Cooldown begins after the dash ends.

Values can be adjusted through the Unity Inspector.

### Game Feel

The dash uses an Ease-Out progression curve:

`P(t) = 1 - (1 - t)^2`

This produces rapid initial movement followed by gradual
deceleration, creating a responsive and controlled dash.

### Combat Integration

- Temporarily restricts incompatible actions.
- Cancels pending basic attacks and explosive shot casts.
- Provides temporary invulnerability.
- Synchronizes animation speed with dash duration.
- Triggers dust particles, wheel trails, and wind effects.
- Ends early when movement is significantly obstructed.

## Technical Highlights

- Centralized action-state management.
- Camera-relative directional movement.
- AnimationCurve-driven displacement.
- Event-driven dash lifecycle.
- Unity CharacterController integration.
- Collision-based early termination.
- Configurable gameplay parameters.

## My Contribution

- Defined the intended movement and combat behavior.
- Established ability restrictions and interaction rules.
- Configured and adjusted gameplay parameters.
- Integrated movement, animation, and visual feedback.
- Playtested and iterated on the dash experience.

## AI-Assisted Development

AI-assisted coding tools were used to support implementation
and technical iteration.

My primary responsibilities included gameplay design,
system requirements, integration, parameter tuning,
playtesting, and refinement.

## Dependencies & Scope

These scripts are selected samples from the original Unity project.

They reference other gameplay components, including PlayerController,
PlayerShooter, PlayerExplosiveShot, and GameFlowManager.

This sample is intended for portfolio review and is not a
standalone Unity package.
