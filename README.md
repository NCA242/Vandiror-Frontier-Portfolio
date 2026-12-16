
# Vandiror: Frontier

![Vandiror Frontier — Promotional Artwork](screenshots/Banner.png)

### Game Design & Development Case Study

A solo-developed 3D top-down action-survival game featuring MOBA-inspired combat, ability-based gameplay, and a low-poly recreation of Hanoi University.

## Project Overview

| Category | Details |
|---|---|
| Developer | Nguyen Cong Anh |
| Role | Solo Game Designer & Developer |
| Engine | Unity |
| Language | C# |
| Platform | Windows PC |
| Development Period | August – September 2026 |
| Development Time | One month |
| Project Status | Playable Prototype |
| Achievement | Determination Award — 20 Years FIT Competition |

## Design Vision

The project explores how MOBA-inspired abilities can be adapted into a single-player action-survival experience.

### Design Pillars

- **Ability-based Combat:** Encourage players to combine abilities rather than rely exclusively on basic attacks.
- **Tactical Positioning:** Emphasize movement, spacing, and ability timing.
- **Enemy Variety:** Introduce different threats that require different combat responses.
- **Environmental Identity:** Create a recognizable game environment inspired by the real Hanoi University campus.

## Core Gameplay Loop

Explore the environment → Encounter enemies → Manage abilities and positioning → Defeat enemies → Continue surviving

## Gameplay Systems

### 1. Combat & Ability Design
![Combat Gameplay](screenshots/pic1.png)
![Combat Gameplay](screenshots/pc4.png)

| Ability | Intended Function |
|---|---|
| Basic Attack | Consistent damage output |
| Enhanced Projectile | Burst damage |
| Dash | Mobility and repositioning |
| Mine | Area control |
| Deployable Turret | Additional offensive support |
| Ultimate | Sustained high-intensity attacks |

The combat system was designed around complementary abilities, encouraging players to consider positioning, cooldowns, and attack opportunities.

### 2. Enemy Design
![Boss Encounter](screenshots/pic2.png)
![Campus Environment](screenshots/pic3.png)


| Enemy Type | Design Purpose |
|---|---|
| Standard Zombie | Baseline combat encounter |
| Conehead Zombie | Increased durability |
| Buckethead Zombie | Higher defensive pressure |
| Football Zombie | Charging threat and movement pressure |
| Gargantuar | Multi-pattern boss encounter |
| Imp | Additional combat pressure |

Armored enemies visually lose their protective equipment at specific health thresholds, providing feedback on combat progression.

Boss encounters introduce multiple attack patterns and additional enemy threats.

### 3. Level Design
![Campus Environment](screenshots/pc5.png)
![Campus Environment](screenshots/pc6.png)

The playable environment recreates Hanoi University in a low-poly 3D style.

The level combines:

- Academic buildings and recognizable landmarks.
- Roads and open combat spaces.
- Sports facilities.
- Surrounding environments.

The design explores how a familiar real-world location can be adapted into an interactive combat environment.

## Development Workflow

1. Define the game concept and core mechanics.
2. Break gameplay systems into smaller development tasks.
3. Implement and integrate individual mechanics.
4. Test mechanics in dedicated test scenes.
5. Adjust gameplay parameters through playtesting.
6. Integrate systems into the main game environment.
7. Refine and prepare the playable build.

## My Contributions

As the solo developer, I was responsible for:

- Game concept and design direction.
- Combat mechanics and ability design.
- Enemy behaviors and boss encounter design.
- Level design and environment construction.
- Gameplay parameter tuning.
- Asset integration and animation setup.
- Playtesting, debugging, and iteration.
- Game design documentation and project presentation.
- Version control and build preparation.

## Tools & Technologies

- Unity — Game engine and gameplay prototyping.
- C# — Gameplay implementation.
- Blender — 3D asset preparation and rigging.
- Mixamo — Character animation workflow.
- Git & GitHub — Version control and project backups.
- Google Gemini — AI-assisted implementation and debugging.

## AI-Assisted Development

Generative AI was used to assist with code generation, implementation, and debugging.

My responsibilities included defining gameplay requirements, decomposing development tasks, integrating systems, testing generated implementations, and refining gameplay parameters.

## Development Scope & Limitations

The current prototype focuses on combat, character abilities, enemy encounters, and environment design.

Additional concepts such as inventory, loot, extraction, and mission systems were considered but are not implemented in the current build.

## Key Learnings

- Translating gameplay ideas into playable mechanics.
- Breaking complex systems into manageable development tasks.
- Testing individual mechanics before full integration.
- Iterating on combat parameters and player feedback.
- Managing development scope under a limited timeframe.
- Coordinating design and technical implementation as a solo developer.

## Achievement

**Determination Award**

20 Years FIT Competition  
Faculty of Information Technology — Hanoi University

## Project Documentation

| Document | Description |
|---|---|
| [Game Design Document](docs/Game-Design-Document.docx) | Game concepts, mechanics, systems, and design direction |
| [Project Presentation](https://drive.google.com/file/d/1LlpovzB7PJ5nxDgZEt2PFSzGcXW5EgZB/view?usp=drive_link) | Project overview and development presentation |

## Project Availability

This repository serves as a game design and development portfolio.

The complete Unity project is maintained in a separate private repository. Gameplay demonstrations and additional project materials can be provided upon request.

## Credits & Disclaimer

Vandiror: Frontier is a non-commercial educational fan project inspired by Plants vs. Zombies and MOBA-style gameplay.

Third-party characters and assets belong to their respective rights holders.

This repository does not distribute the original game's proprietary assets or the complete playable build.

## Developer

**Nguyen Cong Anh**

- [GitHub](https://github.com/NCA242)
- [LinkedIn](https://www.linkedin.com/in/c%C3%B4ng-anh-nguy%E1%BB%85n-884b3a455/)
- Email: conganhlotus242@gmail.com


# Gameplay Code Samples

This directory contains selected gameplay scripts
from **Vandiror: Frontier**, a solo-developed
3D top-down action survival project built with Unity.

These samples showcase gameplay systems,
combat design, enemy behavior, and technical
implementation from the original project.

## Featured Systems

| System | Focus |
|---|---|
| [Player Combat & Dash](01-player-combat-and-dash/) | Ability interaction rules, movement, game feel, and action-state management. |
| [Health & Armor](02-health-and-armor/) | Layered damage, armor mechanics, combat feedback, and debris management. |
| [Boss Encounter](03-boss-encounter/) | Weighted attack selection, phase scaling, encounter pacing, and summoning. |
| [Elite Enemy AI](04-elite-enemy-ai/) | Enemy archetypes, movement FSM, Moonwalk, summoning, and counterplay. |

## Design Focus

- Responsive combat and movement.
- Distinct enemy behavior.
- Readable combat feedback.
- Skill-based counterplay.
- Configurable gameplay balancing.
- Controlled enemy population growth.

## Development Approach

1. Define gameplay concepts and intended behavior.
2. Break mechanics into system requirements.
3. Implement and integrate gameplay systems.
4. Test individual mechanics.
5. Adjust parameters through playtesting.
6. Refine behavior and combat feedback.

## AI-Assisted Development

AI-assisted coding tools were used during development
to support implementation and technical iteration.

My primary responsibilities included:

- Game design and mechanic specification.
- System requirements and behavior design.
- Gameplay integration.
- Parameter configuration and balancing.
- Playtesting and iterative refinement.

## Scope & Availability

These files are selected samples from the
original Unity project.

Some scripts depend on additional components,
assets, prefabs, and project settings that are
not included in this repository.

The samples are provided for portfolio review
rather than as a complete or standalone
Unity project.

