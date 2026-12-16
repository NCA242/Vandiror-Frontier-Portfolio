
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

🏆 **Determination Award — 20 Years FIT Competition**

- **Organizer:** Faculty of Information Technology, Hanoi University (HANU).
- **Project:** Vandiror: Frontier.
- **Development:** Solo project completed within one month.
- **Recognition:** Determination Award.

This achievement reflects my commitment to game development,
independent learning, creative problem-solving, and the ability
to deliver a playable game within a limited timeframe.

### Award Certificate

<p align="center">
  <img src="docs/Award-Certificate.jpg" alt="Determination Award Certificate" width="650">
</p>

<p align="center">
  <em>Determination Award — 20 Years FIT Competition, Hanoi University.</em>
</p>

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


## Gameplay Systems & Code Samples

Selected gameplay scripts and technical breakdowns
are available for portfolio review.

| System | Design & Technical Focus |
|---|---|
| [Player Combat & Dash](code-samples/01-player-combat-and-dash/) | Responsive movement, ability interactions, and game feel. |
| [Health & Armor](code-samples/02-health-and-armor/) | Layered damage, enemy durability, and combat feedback. |
| [Boss Encounter](code-samples/03-boss-encounter/) | Attack selection, difficulty progression, and encounter balancing. |
| [Elite Enemy AI](code-samples/04-elite-enemy-ai/) | Enemy behavior, distance management, summoning, and counterplay. |

[**Explore all gameplay code samples**](code-samples/)

Each sample includes a breakdown of its design objectives,
gameplay mechanics, configurable parameters,
technical implementation, and my contributions.

The included scripts represent selected parts of the
original Unity project and are not intended to run
independently.
