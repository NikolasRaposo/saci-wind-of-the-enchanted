# Saci: O Vento do Encantado

**A 3D action-platformer rooted in Brazilian folklore: play as Saci and use a single wind power to fight, climb and solve puzzles.** (*The Wind of the Enchanted*)

**Play it:** https://nikolasraposo.itch.io/saci-o-vento-do-encantado (Windows)<br>
**Trailer:** https://www.youtube.com/watch?v=Qoa8qjdcRNM

`Unity 6000.0.58f2` · `URP` · `C#` · `Team of 3`

| | |
|---|---|
| **My role** | Gameplay programmer (team of 3) |
| **Team** | Nikolas Raposo (gameplay programming) · Gabriel d'Alençon / Dalencon Studios (art, VFX, cameras, gameplay prototypes, character controller) · Eresk (UI and HUD) |
| **Timeline** | April – November 2025 |
| **Status** | Playable prototype |

## About

The Esquecimento (Oblivion) is erasing Brazil's folk legends. Saci, the one-legged trickster, wakes up inside a fading whirlwind and has to restore the Pillars of Folklore.

The design rule was **one power, three uses**: the projected whirlwind is Saci's attack, his double jump and his puzzle tool, so every new system had to plug into it.

## Gameplay

- **Whirlwind:** throw it to hit enemies at range, jump on it to reach higher ground, or use it to break obstacles and trigger old mechanisms.
- **Wind field:** attract or repel objects around Saci.
- **Platforming:** moving, falling, sinking and sticky platforms, trampolines and checkpoints.
- **Boss fight: the Capelobo.** It chases, punches and spins. After each attack it taunts, and that is the only window in which the whirlwind can stun it.

### Controls

Default bindings from the project's Input Actions:

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | WASD / arrow keys | Left stick |
| Look | Mouse | Right stick |
| Jump | Space | South button (A) |
| Sprint | Left Shift | Left trigger |
| Whirlwind attack | F / right mouse button | West button (X) |
| Project whirlwind | R / middle mouse button | North button (Y) |
| Pause | Esc | Start |

## Tech

What I built (the rest of the team's work is listed under Credits):

- **Capelobo boss:** a state machine (Idle → Chasing → Attacking → Taunting → Stunned → Defeated) with punch and spin attacks, a vulnerability window and a defeat event that drives the level flow. I later refactored it into a State pattern: one class per state plus a shared `BossContext`, with separate `BossAudio` and `BossVFX`.
- **Platform system:** an abstract `PlatformBase` (player detection, two-step respawn) with `Moving`, `Falling`, `Sinking` and `Sticky` platforms. Moving platforms pass their velocity to the player through `IPlatformVelocityProvider`, so Saci keeps the platform's momentum when he jumps off.
- **Game flow:** `GameManager` and `UIManager`, player health, enemy defeat, checkpoints, death zones, finish line and battle trigger.
- **Enemies:** chasing and ranged enemies, projectiles, hitboxes, a stomp attack and a gamepad rumble manager.
- **Codebase standards:** refactored the team's gameplay prototypes (wind field, time clone, interactables, coins) into one consistent style: English API, namespaces, XML docs, physics in `FixedUpdate` and folders by domain.
- **Unity 6 migration:** moved the project from 2022.3 LTS to Unity 6 (610 files) and kept a stable build branch through pull requests.

Stack: Unity 6, URP 17, Input System, Cinemachine, Timeline, VFX Graph, AI Navigation, PrimeTween, DOTween.

## Project structure

```
Assets/
  Scripts/
    Enemies/       chasing, ranged and simple enemies, projectiles, hitboxes
      Boss/        Capelobo: BossContext, BossState, BossStates/, BossAudio, BossVFX
    Player/        health, stomp, magnetic field, character controller
      Abilities/   Tornado, TornadoAttack, ShortAttackTornado, TornadoTrigger
    World/
      Platforms/   PlatformBase + Moving / Falling / Sinking / Sticky
      Triggers/    checkpoints, death zones
    Gameplay/      interactables, coins, trampolines, rumble
    Managers/      GameManager, UIManager, InputManager, CheckpointManager
    UI/            HUD, cinematics, scene-entry flow
    FX/            VFX controllers
  _Project/        art, audio, UI and VFX made for this game
  Scenes/          game scenes
  ThirdParty/      Asset Store and open-source packages (see Credits)
```

## Running locally

1. Clone the repo. **It uses Git LFS:** run `git lfs install` first.
2. Open it with **Unity 6000.0.58f2**.
3. Open the scene listed in **File > Build Profiles / Build Settings** and press Play.

Or play the build on itch.io (link above).

## Credits

- **Gameplay programming:** Nikolas Raposo
- **Art, VFX, cameras, gameplay prototypes and character controller migration:** Gabriel d'Alençon ([Dalencon Studios](https://github.com/GabrieldAlencon))
- **UI and HUD:** [Eresk](https://github.com/Eresk-r)
- **Third-party packages:** Unity Starter Assets (Third Person), Easy Character Movement, PrimeTween, DOTween, TextMesh Pro, Game Input Controller Icons (free) and Asset Store art and shader packs used under their licenses. They are not covered by this repository's license.

## License

Source code written for this game: [MIT](LICENSE). Art, characters, names and third-party assets are not covered by the MIT license.
