# PRD: Ninja Arashi Clone (Unity Edition)

**Document Version:** 1.2 (complete draft; all decisions in Section 16)  
**Date:** 2026-10-08  
**Product Name:** Ninja Arashi Clone (Working Title: Shadow Blade — final name TBD)  
**Engine:** Unity 6.5 (6000.5.7f1, 2D URP) → upgrade to Unity 6.7 LTS when released  
**Platform:** Android (Primary), iOS, Windows, WebGL (Secondary)  
**Status:** Complete Draft — ready for review  
**Owner:** Game Development Team  
**Document Type:** Product Requirements Document (PRD)

---

## Table of Contents
1. Executive Summary
2. Goals & Success Metrics
3. Target Audience & Platforms
4. Game Overview
5. Scope
6. Functional Requirements
7. Non-Functional Requirements
8. Technical Architecture
9. Level 1 Design Spec
10. Initial Tuning Values
11. MVP Asset List
12. Milestones & Roadmap
13. QA & Acceptance Criteria
14. Risks & Mitigations
15. Android Release Checklist
16. Decisions Log
17. Glossary

---

## 1. Executive Summary

Ninja Arashi Clone एक **2D Action Platformer / Hack & Slash / Stealth** game है, जो Unity engine पर बनेगा।  
Player एक Ninja को control करता है जो dangerous platforms, traps और enemies से भरे level को पार करता है।

**Core Loop:**  
Run → Jump → Evade Traps → Kill Enemies → Collect Coins/Gems/Scrolls → Reach Exit Shrine

**Visual Style:**  
Japanese Ink-Wash, high-contrast silhouette, bamboo forest, fog, misty mountains, red/blue accents.

**Target:**  
Mobile-first action platformer जो Ninja Arashi जैसा atmospheric experience दे।

---

## 2. Goals & Success Metrics

### Product Goals
- 1 complete playable level के साथ MVP launch
- Mobile पर smooth 60 FPS performance
- Ninja Arashi जैसा atmospheric action platformer
- Long-term में multiple levels, bosses और skins

### Success Metrics (KPIs)
| Metric | Target |
| :--- | :--- |
| Crash-free sessions | > 99% |
| Level 1 completion rate | > 60% |
| D1 Retention | > 30% |
| D7 Retention | > 15% |
| Average session length | > 8 minutes |
| FPS (mid-range Android) | 60 FPS |
| FPS (low-end Android) | 30 FPS minimum |
| APK size | < 100 MB |
| Load time | < 5 seconds |

> **Measurement note:** MVP mein koi analytics SDK nahi hai. Crash-free sessions aur ANR Google Play Console (Android vitals) se dikh jaayenge; retention, completion rate aur session length launch ke baad analytics add karke measure honge.

---

## 3. Target Audience & Platforms

### Target Audience
- Age: 12+
- Action platformer fans
- Mobile gamers
- Ninja Arashi, Shadow Fight, Dead Cells जैसे games पसंद करने वाले

### Platforms
| Platform | Priority | Build Type |
| :--- | :--- | :--- |
| Android | Primary | APK / AAB |
| iOS | Secondary | IPA |
| Windows | Secondary | EXE |
| WebGL | Optional | Browser build |

### Controls
- Touch (Mobile)
- Keyboard (PC)
- Gamepad (Optional, Post-MVP)
- Orientation: Landscape only (both landscape directions)

---

## 4. Game Overview

### Genre
2D Action Platformer / Hack & Slash / Stealth

### Core Loop
1. Run, jump और traverse करना
2. Traps से बचना
3. Enemies को ninja skills से मारना
4. Coins, Gems, Secret Scrolls collect करना
5. Stage exit shrine तक पहुँचना

### Visual Style
- Japanese Ink-Wash
- Black silhouette foreground
- Layered bamboo forest
- Atmospheric fog
- Red/Blue accents
- High contrast

### Camera
- 2D side-scrolling
- Smooth follow with parallax layers
- Camera bounds per level
- Look-ahead based on player velocity

---

## 5. Scope

### MVP Scope (Phase 1 Launch)
- 1 Level (Level 1)
- 1 Player (Ninja) with 3 skills
- 3 Enemy types
- 4 Trap types
- 1 Shuriken switch-gate
- 3 Secret Scrolls + Coins + Gems
- Checkpoint system (3 Lives)
- Title, Level Select, Settings, HUD, Pause, Game Over
- Save system (JSON + PlayerPrefs)
- Mobile + Keyboard controls
- 2 BGM (Menu + Gameplay) + 10 SFX
- Placeholder art during development (final art swapped in later)
- Android APK build

### Post-MVP Scope (Phase 2+)
- Levels 2, 3, 4, 5
- Boss enemy
- New skills: Wall Cling, Smoke Bomb, Grappling Hook
- Skins / Cosmetics
- Daily challenges
- Leaderboard
- Achievements
- Localization (Hindi, Japanese)
- Ads / IAP (including Remove Ads button)
- Analytics SDK for KPI tracking
- Mid-level resume (continue from checkpoint after app restart)
- iOS + WebGL builds
- Multiplayer (long-term)

### Out of Scope
- 3D graphics
- Online multiplayer (initial)
- Voice acting
- Story cutscenes (Post-MVP)

---

## 6. Functional Requirements

### 6.1 Player Mechanics

#### Movement
- Horizontal acceleration and friction
- Max run speed: tunable
- Gravity and terminal fall speed
- Ground check using OverlapCircle / Raycast
- **Coyote Time:** 50ms after leaving edge
- **Jump Buffering:** 100ms before landing
- Variable jump height (hold jump = higher)

#### Jump
- Single Jump
- Double Jump (mid-air flip animation)
- Jump animation + SFX
- Fall animation

#### State Machine
States:  
`IDLE`, `RUN`, `JUMP`, `FALL`, `DOUBLE_JUMP`, `DASH`, `DISGUISE`, `HURT`, `DEAD`

#### Health & Lives
- 3 Lives (hearts) per level attempt
- **Enemy hit** (melee or projectile): lose 1 life + knockback + 1 second invincibility frames; player continues from current position
- **Trap / death pit**: lose 1 life + respawn at last checkpoint
- Death animation + respawn delay: 1.5 seconds
- 0 lives → Game Over → level restarts from the beginning

#### Skills

**1. Shuriken Throw**
- Projectile with spin animation
- Particle trail
- Cooldown: 1 second
- Damage: one-hit kill on Spearman and Gunner
- Blocked by Shadow Swordsman's shield from the front; kills him from behind
- Activates shuriken switches (see 6.6)
- SFX on throw + impact

**2. Katana Dash Slash**
- Forward horizontal dash
- Invincibility frames: 0.3 seconds
- Motion blur ghost silhouettes
- Lightning spark FX
- Cooldown: 2 seconds
- Kills enemies in path

**3. Disguise / Camouflage**
- Player becomes wooden log
- Player cannot move while disguised
- Enemy AI detection disabled
- Enemies already in ALERT lose the player and return to PATROL
- Duration: 3 seconds
- Cooldown: 5 seconds
- Visual: log sprite + subtle particle

#### Skill Usage Rules
| Skill | On Ground | In Air | Not Allowed During | Notes |
| :--- | :--- | :--- | :--- | :--- |
| Shuriken | Yes | Yes | Dash, Disguise, Hurt, Dead | Thrown in facing direction |
| Katana Dash Slash | Yes | Yes | Disguise, Hurt, Dead | Gravity off during dash |
| Disguise | Yes | No | Dash, Hurt, Dead | Cancel early with Disguise or Jump; cooldown starts when disguise ends; no invincibility (traps and in-flight projectiles still hit) |

- Hit and dash invincibility frames protect from **enemy attacks only** — traps and death pits always apply.

#### Animations
Idle, Run, Jump, Fall, Double Jump, Dash, Disguise, Hurt, Death, Throw (upper-body overlay)

---

### 6.2 Combat System

- Hitbox and Hurtbox system
- Damage resolution order (defined in 8.7)
- Knockback on hit
- Enemy death animation
- Ink splatter particle on enemy death
- Screen shake on heavy hits and death
- Hit-stop effect (frame freeze) on kill

---

### 6.3 Enemies

#### Enemy Base
State Machine: `PATROL`, `ALERT`, `ATTACK`, `HURT`, `DEAD`

#### Enemy Types

**1. Bamboo Spearman**
- Patrols platform
- Stabs when player in range
- Dies in one hit (shuriken or dash)
- Attack range: 1.5 units

**2. Shadow Swordsman**
- Patrols horizontally
- Chases player when detected
- Slash attack
- Carries a shield: blocks shuriken from the front
- Killed by dash slash, or by shuriken from behind
- Chase speed: 1.5x patrol speed

**3. Gunner / Dart Thrower**
- Stationary on tower
- Shoots projectiles (projectile hit counts as an enemy hit)
- Dies in one hit (shuriken or dash)
- Projectile speed: medium
- Fire rate: 2 seconds

#### Vision Cone
- 2D Raycast / CircleCast
- Detection range: 5 units
- Detection angle: 60°
- Disguise disables detection
- Alert state triggers chase/attack

---

### 6.4 Traps & Hazards

| Trap | Behavior | Damage |
| :--- | :--- | :--- |
| Static Spikes | Instant death on contact | Kill |
| Death Pits | Fall below Y threshold | Kill |
| Swinging Spiked Balls | Physics joint, damage on contact | Kill |
| Retracting Spear Traps | Extend/retract animation | Kill |
| Rolling Stones | Kinematic hazard (Post-MVP) | Kill |

---

### 6.5 Collectibles

**1. Gold Coins**
- Common
- Bobbing + shining animation
- Adds to coin counter
- SFX on pickup

**2. Gems (Diamonds)**
- Rare
- Hidden in secret areas
- Adds to gem counter
- Special SFX + particle

**3. Secret Scrolls**
- 3 per level
- Required for 3-star mastery
- Persist in save data
- Special collect animation

---

### 6.6 Level Design

- Level 1 tilemap using Unity Tilemap Editor
- Platforms, chasms, vertical towers
- Checkpoints: blue flame torches
- Level bounds and death zone
- Exit shrine to complete level
- Secret areas with gems/scrolls
- 1 shuriken switch-gate: hitting the switch with a shuriken opens a gate/bridge
- Tutorial hints (Phase 1 only)

---

### 6.7 UI / UX

#### Title Screen
- Splatter-ink Ninja art
- Animated PLAY button
- Settings button
- Credits button
- Version number

#### Level Select Lobby
- Stage carousel
- Level buttons: Level 1 playable; Levels 2–5 shown locked ("Coming Soon")
- Total scrolls counter (MVP: x/3)
- Coins and Gems counter
- Settings button
- Remove Ads button: Post-MVP (with Ads/IAP)

#### Settings Popup
- Rate Us
- Music On/Off
- Sound On/Off
- Privacy Policy
- Back button

#### HUD
- Lives (3 hearts)
- Coins counter
- Gems counter
- Scrolls counter
- Skill cooldown buttons: Jump, Dash, Shuriken, Disguise
- Pause button (top-right)

#### Pause Overlay
- Resume
- Restart
- Settings
- Quit to Level Select

#### Game Over Screen
- Retry
- Level Select
- Stats: coins, gems, scrolls collected

#### Level Complete Screen
- Stars earned (= scrolls collected, max 3)
- Stats: coins, gems, scrolls collected this run
- Replay
- Level Select (next level shows "Coming Soon" in MVP)

#### Touch Controls
- Left side: floating movement joystick (owner request; replaced the reference's Left/Right arrow buttons)
- Right side: Jump, Dash Slash, Shuriken, Disguise
- Layout follows the reference gameplay screenshot (positions in a 1080-high canvas, measured to button centers):

| Button | Anchor | Position (x, y) | Size | Look |
| :--- | :--- | :--- | :--- | :--- |
| Joystick | bottom-left | ring rests at 330, 220 (touch zone 820 × 640 from the corner) | ring 300, knob 150 | Silver ring with left/right chevrons and a glass knob; the ring jumps to wherever the thumb lands, drag up to 115 units; analog input with a dead zone (full speed from ~70% drag) |
| Jump | bottom-right | −225, 225 | 250 | Largest glass disc (blue gradient, silver rim) + icon |
| Dash Slash | bottom-right | −535, 185 | 172 | Glass disc + katana icon |
| Disguise | bottom-right | −438, 432 | 172 | Glass disc + log/smoke icon |
| Shuriken | bottom-right | −190, 545 | 165 | Glass disc + shuriken icon |

- Pressed feedback: the button shrinks to 90% and tints light blue while held
- Skill buttons without a working skill yet are shown dimmed (Dash, Shuriken and Disguise until M2)
- All button art is original placeholder art in the reference style; the reference game's assets are never used
- Buttons scale with screen size
- Multi-touch: move + jump + skill can be held at the same time
- All controls stay inside the device safe area (notch / punch-hole)
- Haptic feedback (optional)

#### Keyboard Controls
| Action | Key |
| :--- | :--- |
| Move Left | A / Left Arrow |
| Move Right | D / Right Arrow |
| Jump | Space |
| Dash Slash | J |
| Shuriken | K |
| Disguise | L |
| Pause | Esc |

Android Back button: Pause during gameplay, Back in menus.

---

### 6.8 Progression & Save System

- Unlock next level after completing current
- Stars: 1 star per scroll collected (max 3)
- Save data:
  - Unlocked levels
  - Stars per level
  - Scrolls collected
  - Coins
  - Gems
  - Settings (music, sound)
- Coins, gems and scrolls are saved immediately on pickup (kept even on Game Over)
- No mid-level resume: Game Over or app restart → level starts from the beginning
- Format: JSON + PlayerPrefs
- Auto-save on pickup and level complete
- Version field for future migration

---

### 6.9 Audio

**BGM:**
- Japanese instruments (Koto, Shakuhachi, Taiko drums)
- 2 looping tracks for MVP: Menu track + Gameplay track

**SFX:**
- Jump whoosh
- Sword swoosh
- Shuriken throw
- Coin clink
- Gem pickup
- Scroll collect
- Hit impact
- Death
- Checkpoint activation
- Button click

**Volume groups:**
- Music (two crossfading sources: menu ↔ gameplay)
- SFX (pool of 10 sources, slight random pitch)
- Mute toggles in settings
- Implemented in `AudioManager` without an AudioMixer asset for MVP (simple on/off needs no mixer); add a mixer when effects such as ducking are needed

**MVP placeholder audio:** all 15 SFX and both music loops (Japanese "In" scale: Karplus-Strong koto, taiko, breathy shakuhachi) are generated procedurally, to be replaced by final audio.

---

### 6.10 Camera & Parallax

- 3-layer parallax:
  1. Distant misty mountains (0.1x speed)
  2. Bamboo silhouettes (0.3x speed)
  3. Fog particle overlay (foreground)
- Smooth camera follow with damping
- Look-ahead based on player velocity
- Camera bounds per level
- Screen shake on hits and death

---

### 6.11 Particles & Polish

- Ink splatter on enemy death
- Dust on landing
- Sparks on dash slash
- Coin sparkle
- Gem shine
- Screen shake on heavy hits and death
- Hit-stop (frame freeze) on kill
- Post-processing: Bloom, Vignette, Color Grading
- Scene transitions: fade in/out
- Fog + lighting

---

## 7. Non-Functional Requirements

| Requirement | Target |
| :--- | :--- |
| Performance | 60 FPS mid-range Android, 30 FPS minimum low-end |
| Load Time | < 5 seconds mid-range device |
| Build Size | < 100 MB Android APK |
| Compatibility | Android 8.0+, iOS 12+, Windows 10+, modern browsers |
| Battery | Optimized for mobile (no background drain) |
| Security | No sensitive user data collected |
| Accessibility | Colorblind-friendly UI, adjustable audio |
| Localization | English (MVP), Hindi + Japanese (Post-MVP) |
| Offline Play | Fully playable offline |
| Save Integrity | JSON backup + versioning |

---

## 8. Technical Architecture

### 8.1 Engine & Packages
- Unity 6.5 (6000.5.7f1) — a Supported Update release, not LTS; upgrade to Unity 6.7 LTS when it ships (6.5 → 6.7 is a forward upgrade)
- 2D URP Template ("Universal 2D", 2D Renderer)
- Input System (+ On-Screen Controls for touch)
- Cinemachine 3.x (CinemachineCamera, Position Composer, Confiner 2D, Impulse)
- 2D Tilemap Editor + 2D Tilemap Extras (Rule Tiles)
- 2D Animation + 2D Sprite (Sprite Atlas)
- TextMeshPro
- URP built-in post-processing (Volume) — the legacy Post Processing v2 package does not work with URP
- Unity Test Framework
- Addressables (Post-MVP)

### 8.2 Folder Structure

**Repository layout:** the git repo root holds this PRD and reference images; the Unity project lives in `ShadowBlade/` (working-title folder name).

All project-owned content lives under `Assets/_Project/`, kept separate from third-party packages and Asset Store imports (the underscore keeps it at the top). Empty folders contain a `.gitkeep` so git keeps them.

```text
Assets/
├── _Project/
│   ├── Art/
│   │   ├── Placeholder/        # greybox sprites (same size + pivot as final art)
│   │   ├── Sprites/
│   │   │   ├── Player/
│   │   │   ├── Enemies/
│   │   │   ├── Environment/
│   │   │   ├── Collectibles/
│   │   │   └── UI/
│   │   ├── Animations/
│   │   │   ├── Player/
│   │   │   └── Enemies/
│   │   ├── Tilesets/
│   │   ├── Atlases/            # Sprite Atlases (per level, characters, UI)
│   │   └── VFX/
│   ├── Audio/
│   │   ├── Music/
│   │   ├── SFX/
│   │   └── Mixers/             # MainMixer (Master / Music / SFX)
│   ├── Data/                   # ScriptableObject assets — all tuning values
│   │   ├── Player/
│   │   ├── Skills/
│   │   ├── Enemies/
│   │   └── Levels/
│   ├── Editor/                 # Game.Editor.asmdef — BuildScript (CLI builds), editor tools
│   │   └── Builders/           # Content Builder: generates placeholder art, VFX, prefabs, UI and scenes
│   ├── Resources/              # Managers.prefab (loaded by the Bootstrapper)
│   ├── Fonts/
│   ├── Input/                  # GameInput.inputactions (project-wide actions), InputReader.asset
│   ├── Materials/
│   ├── Prefabs/
│   │   ├── Player/
│   │   ├── Enemies/
│   │   ├── Traps/
│   │   ├── Collectibles/
│   │   ├── LevelObjects/       # Checkpoint, ExitShrine, Switch, Gate, TutorialHint
│   │   ├── Projectiles/
│   │   ├── VFX/
│   │   ├── Managers/
│   │   └── UI/
│   ├── Rendering/              # URP asset, 2D Renderer, Volume profiles, quality tiers
│   ├── Scenes/
│   │   ├── Boot.unity
│   │   ├── MainMenu.unity
│   │   ├── Levels/
│   │   │   └── Level_01.unity
│   │   └── Dev/                # test rooms (movement, enemies, traps) — not in build
│   ├── Scripts/
│   │   ├── Core/               # GameManager, SceneLoader, GameEvents, Bootstrapper
│   │   ├── Player/
│   │   │   ├── States/
│   │   │   └── Skills/
│   │   ├── Enemies/
│   │   │   ├── States/
│   │   │   └── Types/
│   │   ├── Combat/             # Hitbox, Hurtbox, HitInfo, IDamageable, Projectile
│   │   ├── Traps/
│   │   ├── LevelObjects/
│   │   ├── Collectibles/
│   │   ├── CameraFX/           # Parallax, screen shake, hit-stop
│   │   ├── Audio/
│   │   ├── Save/
│   │   ├── UI/
│   │   ├── Input/
│   │   ├── Data/               # ScriptableObject class definitions
│   │   ├── Utils/              # StateMachine base, pooling helpers, extensions
│   │   └── Game.Runtime.asmdef
│   └── Tests/
│       ├── EditMode/           # Game.Tests.EditMode.asmdef
│       └── PlayMode/           # Game.Tests.PlayMode.asmdef
└── Plugins/                    # third-party code (if any)
```

Namespace root: `Game.*` (e.g., `Game.Player`, `Game.Enemies`). It is neutral, so nothing needs renaming when the final product name is chosen.

### 8.3 Scenes & Game Flow

```text
Boot ──► MainMenu ─────────────────────────► Level_01
         ├─ Title Screen                     ├─ HUD
         ├─ Level Select ◄───────────────────┼─ Pause ──► Quit to Level Select
         └─ Settings Popup (overlay)         ├─ Game Over ──► Retry / Level Select
                                             └─ Level Complete ──► Replay / Level Select
```

| Scene | Contents | Notes |
| :--- | :--- | :--- |
| `Boot` | Persistent managers; loads save + settings | Never revisited; immediately loads `MainMenu` |
| `MainMenu` | Title + Level Select as panels, Settings popup | One scene → instant panel switching, one music track |
| `Level_01` | Tilemap, player, enemies, LevelManager, HUD | Loaded async behind a fade |
| `Dev/*` | Test rooms (e.g., `MovementTestRoom`) with a dev stats overlay (FPS, state, velocity) | Included in development builds and reachable from a dev-only Main Menu button; excluded from release builds by `BuildScript` |

**Editor convenience:** a `Bootstrapper` (`[RuntimeInitializeOnLoadMethod]`) creates the persistent managers from `Resources/Managers.prefab` before the first scene loads, so any scene can be played directly in the Editor.

**Generated content:** the placeholder art, effects, prefabs, UI and the MainMenu / Level_01 / test-room scenes are produced by the Content Builder (*Tools → Content → Rebuild All*, or batchmode `-executeMethod Game.Editor.Builders.ContentBuilder.RebuildAll`). Level layout lives in `Level01Builder`. Rebuilding overwrites generated assets in place (GUIDs kept), so hand edits to them are lost; once final art arrives, edit those assets directly and stop rebuilding them. TextMeshPro's essential resources are committed under `Assets/TextMesh Pro/`.

Game states (`GameManager`): `Boot`, `Menu`, `Playing`, `Paused`, `Respawning`, `GameOver`, `LevelComplete`.

### 8.4 Core Systems

| System | Lifetime | Responsibility |
| :--- | :--- | :--- |
| `GameManager` | Persistent | Game state, pause/resume (`Time.timeScale`), app pause handling |
| `SceneLoader` | Persistent | Async scene loading + fade in/out transitions |
| `SaveManager` | Persistent | Progress JSON load/save, backup, migration (8.13) |
| `AudioManager` | Persistent | Menu/gameplay music switching, pooled SFX sources, mixer mute toggles |
| `InputReader` | ScriptableObject | Wraps Input System actions, exposes C# events to gameplay + UI |
| `LevelManager` | Per level | Lives, active checkpoint, respawn, Game Over, Level Complete, run stats |
| `HUDController` | Per level | Lives, counters, skill cooldown fill — listens to events only |

**Communication rule:** gameplay code never references UI directly. It raises static C# events in `GameEvents`; UI, audio and save systems listen:

`CoinCollected`, `GemCollected(id)`, `ScrollCollected(id)`, `PlayerHit`, `LifeLost`, `PlayerDied`, `PlayerRespawned`, `CheckpointActivated`, `EnemyKilled`, `SkillUsed(skill)`, `LevelCompleted`, `GameOver`.

Listeners subscribe in `OnEnable` and unsubscribe in `OnDisable`.

### 8.5 Player Architecture

| Component | Responsibility |
| :--- | :--- |
| `PlayerController` | Root; wires components together, reads `InputReader` |
| `PlayerMotor` | `Rigidbody2D` (dynamic, rotation frozen, interpolated): acceleration, friction, ground check, coyote time, jump buffer, variable + double jump |
| `PlayerStateMachine` | Plain C# class owned by `PlayerController`; owns the 9 states (6.1), each with `Enter / Tick / FixedTick / Exit`. Idle, Run, Jump, Fall and DoubleJump share one `LocomotionState` (they follow directly from the motor); Dash, Disguise, Hurt and Dead get their own classes in M2 |
| `SkillBase` → `ShurikenSkill`, `DashSlashSkill`, `DisguiseSkill` | Cooldown timer, `CanUse()`, `Activate()`; exposes `CooldownProgress` (0–1) for HUD buttons |
| `PlayerHealth` | Hurtbox, i-frames, knockback; reports life loss to `LevelManager` |
| `PlayerAnimator` | Maps current state → Animator parameters |

**Key transitions**
- `IDLE ⇄ RUN` on horizontal input
- `IDLE / RUN → JUMP` on jump (including coyote time and buffered jump)
- `JUMP → FALL` when vertical velocity < 0
- `JUMP / FALL → DOUBLE_JUMP` on jump in air (once per airtime)
- Any airborne state → `IDLE / RUN` on landing
- Any state except `DISGUISE / HURT / DEAD` → `DASH` (when off cooldown)
- `IDLE / RUN → DISGUISE` (ground only); ends after 3 s or on early cancel
- Any → `HURT` on enemy hit (if not invincible) → `IDLE / FALL` after control lock
- Any → `DEAD` on trap / death pit, or when the last life is lost

Shuriken is an **action**, not a state: it can be thrown during `IDLE / RUN / JUMP / FALL / DOUBLE_JUMP`, in the facing direction.

### 8.6 Enemy Architecture

| Component | Responsibility |
| :--- | :--- |
| `EnemyBase` | Shared state machine, facing, config (`EnemyConfig` ScriptableObject), death handling |
| `VisionCone` | Range 5 units, 60° angle in facing direction (tilted 30° down for Gunners, so they see the path below their tower); line-of-sight raycast against `Ground` (walls block vision); ignores a disguised player |
| `EnemyShield` | Swordsman only: blocks frontal hits (hit direction vs facing check) |
| `MeleeEnemyAI` (Spearman + Swordsman, which differ only in `EnemyConfig` data and the shield), `GunnerAI` | Type-specific behaviour |

States: `PATROL → ALERT` (player seen: "!" indicator + short reaction delay) `→ ATTACK` when in range (Swordsman chases first). Player out of sight for 2 s, or player disguises → back to `PATROL`. `HURT` = stagger after a shield block. `DEAD` → death animation + ink splatter, then despawn.

| Type | Patrol | On Alert | Attack |
| :--- | :--- | :--- | :--- |
| Bamboo Spearman | Walks edge to edge (never walks off) | Faces player, advances at patrol speed | Stab at 1.5 units after wind-up |
| Shadow Swordsman | Walks horizontally | Chases at 1.5× patrol speed | Slash after wind-up; shield blocks frontal shuriken |
| Gunner | Stationary on tower, faces one direction | Aims at player | Fires a dart every 2 s while player is visible |

Every enemy attack has a visible **wind-up (telegraph)** so hits are always readable and fair.

### 8.7 Combat & Damage Resolution

Every hit is a `HitInfo { source, direction, type }`, where `type` ∈ `Shuriken`, `DashSlash`, `EnemyMelee`, `EnemyProjectile`, `Trap`.

**Resolution order** (first matching rule wins):
1. Target already dead → ignore
2. Target invincible (hit or dash i-frames) and type is not `Trap` → ignore
3. Target has a shield, type is `Shuriken`, hit comes from the front → **blocked** (spark + clank SFX, shuriken despawns)
4. Apply the hit:
   - Enemy → dies (all MVP enemies have 1 HP)
   - Player + `EnemyMelee / EnemyProjectile` → −1 life, knockback, 1 s i-frames, stays in place
   - Player + `Trap` → −1 life, death, respawn at last checkpoint
   - Player reaches 0 lives → Game Over
5. Feedback: hit-stop (kills only), screen shake, VFX, SFX

If the player's dash and an enemy attack land in the same frame, the dash wins (dash i-frames are checked first). Touching an enemy's body does not hurt — only attacks, projectiles and traps do.

### 8.8 Level Objects & Traps

| Object | Implementation |
| :--- | :--- |
| Checkpoint (blue flame torch) | Trigger; activates once (flame VFX + SFX) and becomes the respawn point. Lives are not refilled |
| Exit Shrine | Trigger → `LevelCompleted` → save → Level Complete screen |
| Shuriken Switch + Gate | Switch accepts `Shuriken` hits only; opens the linked gate/bridge (animation, collider off). Stays open after a respawn |
| Death Zone | Wide trigger below the level → trap death |
| Static Spikes | Trigger collider with a `Hazard` component |
| Swinging Spiked Ball | Scripted pendulum for predictable timing (`HingeJoint2D` only if timing stays predictable) |
| Retracting Spear Trap | Animator cycle (extend / hold / retract / wait); hazard collider active only while extended; per-instance time offset |
| Tutorial Hint | Trigger zone shows text + icon (keyboard or touch icon by platform); Level 1 only |
| Collectibles | Trigger. Every gem and scroll has a unique string ID (an editor check flags duplicates). Already-collected gems/scrolls appear as a faded ghost and don't count again; coins respawn on every replay |

**Respawn vs Retry:** respawning at a checkpoint does not reset the level (killed enemies stay dead, collected items stay collected, opened gates stay open). Retry after Game Over fully resets the level.

### 8.9 Camera & Parallax
- `CinemachineCamera` following the player with `CinemachinePositionComposer` (damping + velocity look-ahead)
- `CinemachineConfiner2D` with a per-level bounds collider
- `CinemachineImpulseSource` on hits and deaths for screen shake
- `ParallaxLayer` script per background layer (factors 0.1 and 0.3); fog as a foreground overlay
- Orthographic camera; gameplay framed for 16:9, while backgrounds and bounds cover up to 21:9 phones
- No Pixel Perfect Camera (painted ink-wash art, not pixel art)

### 8.10 UI Implementation
- uGUI (Canvas) + TextMeshPro
- Canvas Scaler: Scale With Screen Size, reference 1920×1080, match height (1), so corner-anchored controls keep the same size relative to screen height on 16:9 through 21:9 phones
- `SafeArea` component on every top-level panel
- HUD split into a static canvas (buttons) and a dynamic canvas (counters, cooldowns) to reduce canvas rebuilds
- Touch controls use the Input System `OnScreenButton` (plus `TouchButtonFeedback` for the pressed look), so touch and keyboard trigger the same actions; the touch canvas is shown only on touchscreen devices
- Pause sets `Time.timeScale = 0`; all UI animations use unscaled time
- Hit-stop is a brief `Time.timeScale` dip and is skipped while paused

### 8.11 Input

`GameInput.inputactions` with two action maps:

| Map | Action | Keyboard | Touch |
| :--- | :--- | :--- | :--- |
| Gameplay | Move (1D axis) | A / D, ← / → | Floating joystick (virtual gamepad left stick, x axis) |
| Gameplay | Jump | Space | Jump button |
| Gameplay | DashSlash | J | Dash button |
| Gameplay | Shuriken | K | Shuriken button |
| Gameplay | Disguise | L | Disguise button |
| Gameplay | Pause | Esc / Android Back | Pause button |
| UI | Navigate / Submit / Cancel | Arrows / Enter / Esc | Taps |

Gamepad bindings (Post-MVP) can be added to the same actions without code changes.

### 8.12 Physics Layers

| Layer | Used By | Interacts With |
| :--- | :--- | :--- |
| `Ground` | Tilemap, platforms, gates | Player, Enemy, PlayerAttack, EnemyAttack |
| `Player` | Player body + hurtbox | Ground, EnemyAttack, Hazard, Collectible, Trigger |
| `Enemy` | Enemy bodies + hurtboxes | Ground, PlayerAttack |
| `PlayerAttack` | Shuriken, dash hitbox | Enemy, Interactable, Ground |
| `EnemyAttack` | Melee hitboxes, darts | Player, Ground |
| `Hazard` | Spikes, spiked balls, spears, death zone | Player |
| `Collectible` | Coins, gems, scrolls | Player |
| `Interactable` | Shuriken switches | PlayerAttack |
| `Trigger` | Checkpoints, exit shrine, tutorial zones | Player |

Player ↔ Enemy bodies and Enemy ↔ Enemy do not collide (set in the Physics 2D collision matrix).

### 8.13 Save System

**Storage split**
- `PlayerPrefs` → settings only: `music_on`, `sfx_on` (0 / 1)
- JSON file → progress: `Application.persistentDataPath/save.json` (+ `save.bak.json`)

**Schema v1** (`JsonUtility`-compatible: lists, no dictionaries)

```json
{
  "version": 1,
  "coins": 0,
  "gems": 0,
  "levels": [
    {
      "id": "level_01",
      "unlocked": true,
      "completed": false,
      "scrollsCollected": ["l01_scroll_1"],
      "gemsCollected": ["l01_gem_2"]
    }
  ]
}
```

Stars are derived (`scrollsCollected.Count`), not stored.

**Rules**
- Pickups update in-memory data immediately; disk writes are debounced (max once per 2 s) and always forced on level complete and on `OnApplicationPause(true)` (Android can kill the app without a quit callback)
- Safe write: write a temp file → keep the current file as backup → swap
- Load order: `save.json` → `save.bak.json` → fresh save. A corrupt file must never crash the game
- `version` field + step-by-step migrations (`v1 → v2 → …`) when the schema changes
- No mid-level state is saved (Decision 5)

### 8.14 Object Pooling
Unity's built-in `UnityEngine.Pool.ObjectPool<T>` for shurikens, darts, VFX (ink splatter, dust, sparks, sparkles) and SFX `AudioSource`s. Pools are pre-warmed during level load so gameplay doesn't allocate.

### 8.15 Performance Budget

| Area | Budget / Setting |
| :--- | :--- |
| Frame rate | `Application.targetFrameRate = 60` (Android caps at 30 otherwise) |
| Batches (draw calls) | < 100 during gameplay |
| Sprite Atlases | 1 per level environment, 1 for characters, 1 for UI (to set up with the final art; placeholders are unatlased) |
| Texture compression | ASTC (6×6 environment, 4×4 characters/UI); max size 2048 |
| Overdraw | Check fog + parallax layers in the overdraw view; avoid stacked full-screen transparent sprites |
| Particles | < 300 alive on screen |
| GC allocations | 0 B per frame in steady gameplay (pooling; no LINQ or string building in `Update`) |
| Physics | Fixed timestep 0.02 s, interpolation on the player |
| Audio import | Music: Streaming (Vorbis); SFX: Decompress On Load |
| Memory | < 400 MB on low-end devices |
| Quality tiers | Low (bloom off, fewer particles) / High; auto-selected by device RAM (< 3 GB → Low) |

### 8.16 Android Build Settings

| Setting | Value |
| :--- | :--- |
| Orientation | Landscape Left + Landscape Right |
| Minimum API | 26 (Android 8.0) |
| Target API | Current Google Play requirement (check at upload time) |
| Scripting backend | IL2CPP |
| Architectures | ARM64 + ARMv7 (ARMv7 covers older low-end phones; AAB splits per ABI, so download size doesn't double) |
| Graphics API | Unity default (Vulkan + OpenGL ES 3 fallback); verify both on the low-end test device |
| Output | AAB for Play Store, APK for testing / sideload |
| Signing | Upload keystore + Play App Signing (Sec. 15) |

**Command-line dev build** (also under *Tools → Build* in the editor), output in the git-ignored `ShadowBlade/Builds/`:

```text
Unity.exe -batchmode -quit -projectPath ShadowBlade -buildTarget Android ^
  -executeMethod Game.Editor.BuildScript.BuildAndroidDevApk
```

### 8.17 Version Control & Code Conventions
- Git + Git LFS (`*.png`, `*.psd`, `*.wav`, `*.mp3`, `*.ogg`, `*.ttf`, …) with the standard Unity `.gitignore`
- Editor settings: Asset Serialization = Force Text, Visible Meta Files
- `[SerializeField] private` fields instead of public fields
- No magic numbers: all tuning values live in ScriptableObjects under `Data/` (Sec. 10)
- No `Find*` calls at runtime; references wired in prefabs or via events
- One class per file, file name = class name, namespaces under `Game.*`
- Domain reload on entering Play Mode is **off** (template default "Reload Scene Only"), so static fields and static events (e.g., `GameEvents`) keep their values between Play sessions — reset them in a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` method

---

## 9. Level 1 Design Spec

**Setting:** Bamboo forest at dusk → watchtower → misty chasm → mountain shrine  
**Target length:** 6–10 min first clear; 3–4 min skilled replay  
**Rule:** every mechanic is first introduced safely, then tested with danger.

| # | Section | Introduces / Tests | Content |
| :--- | :--- | :--- | :--- |
| 1 | Bamboo Path | Move, jump, double jump | Tutorial hints, small gaps, first death pit, coin trail |
| 2 | Spear Grove | Shuriken, first enemy | 2 Spearmen, static spikes. **Scroll 1** hidden above the canopy (double jump). **Checkpoint 1** |
| 3 | Watchtower | Ranged enemy, switch-gate | Gunner on tower, shuriken switch opens the gate, retracting spear traps, **Gem 1** in a hidden alcove. **Checkpoint 2** |
| 4 | Swinging Chasm | Timing | Swinging spiked balls over a chasm, 1 Spearman. **Scroll 2** behind a foreground silhouette (hidden passage) |
| 5 | Shadow Patrol | Shield + dash, disguise | Shield Swordsman (teaches dash / hit from behind); Swordsman + Gunner patrol where disguise is the safe route; **Gem 2**. **Checkpoint 3** |
| 6 | Final Ascent | Everything | Vertical climb mixing traps + enemies; **Scroll 3** on a risky detour; **Gem 3**; **Exit Shrine** |

**Content count (MVP):** 3 checkpoints, ~5 Spearmen, ~3 Swordsmen, ~3 Gunners, ~150 coins, 3 gems, 3 scrolls, 1 switch-gate, all 4 MVP trap types.

Secret areas are hidden behind the black foreground silhouette layer, which fades out when the player walks in.

---

## 10. Initial Tuning Values

Starting values for the ScriptableObject configs in `Data/`. **1 unit = 1 tile**; the player is ~1.8 units tall. Values marked **PRD** are fixed by this document; the rest are starting points for playtest tuning.

### Player Movement
| Parameter | Value | Notes |
| :--- | :--- | :--- |
| Max run speed | 7 units/s | |
| Ground acceleration | 70 units/s² | ~0.1 s to full speed |
| Ground deceleration | 90 units/s² | |
| Air acceleration | 50 units/s² | slightly less control in air |
| Full jump height (hold) | 3.5 units | ≈ 3.3 in-game: 50 Hz physics steps land slightly under the analytic height |
| Short jump height (tap) | 1.5 units | upward velocity cut on early release (≈ 1.7 in-game for a one-frame tap) |
| Time to jump apex | 0.4 s | gravity and jump speed are derived from height + this time |
| Double jump height | 2.5 units | once per airtime (`maxAirJumps = 1`); also usable after walking off a ledge once coyote time is over |
| Fall gravity multiplier | 1.6× | snappier fall |
| Terminal fall speed | 20 units/s | |
| Coyote time | 50 ms | **PRD** (tune within 50–120 ms if edges feel harsh) |
| Jump buffer | 100 ms | **PRD** |
| Knockback on enemy hit | 6 units/s back + 4 units/s up | |
| Control lock after hit | 0.25 s | `HURT` state |
| Invincibility after enemy hit | 1 s | **PRD**, sprite blink |
| Death → respawn delay | 1.5 s | **PRD** |

### Skills
| Parameter | Value | Notes |
| :--- | :--- | :--- |
| Shuriken speed | 18 units/s | |
| Shuriken max range | 10 units | despawns on walls |
| Shuriken cooldown | 1 s | **PRD** |
| Dash distance / duration | 4 units / 0.18 s | gravity off during dash |
| Dash invincibility | 0.3 s | **PRD**, from dash start |
| Dash cooldown | 2 s | **PRD** |
| Disguise duration | 3 s | **PRD** |
| Disguise cooldown | 5 s | **PRD**, starts when disguise ends |

### Enemies
| Parameter | Value | Notes |
| :--- | :--- | :--- |
| Patrol speed | 2 units/s | |
| Swordsman chase speed | 3 units/s | **PRD** (1.5× patrol) |
| Vision range / angle | 5 units / 60° | **PRD** |
| Alert reaction delay | 0.4 s | "!" shown before acting |
| Lose-sight timeout | 2 s | then back to `PATROL` |
| Spearman range / wind-up | 1.5 units / 0.4 s | range **PRD** |
| Swordsman range / wind-up | 1.2 units / 0.35 s | |
| Melee attack cooldown | 1.2 s | |
| Gunner fire interval | 2 s | **PRD** |
| Dart speed | 8 units/s | "medium" |

### Feel & Camera
| Parameter | Value | Notes |
| :--- | :--- | :--- |
| Hit-stop on kill | 0.06 s | |
| Screen shake | Small (hit) / medium (death) | Cinemachine Impulse |
| Camera orthographic size | 6 | |
| Camera damping | 0.3 s | |
| Look-ahead | 0.3 s | |
| Parallax factors | 0.1 mountains / 0.3 bamboo | **PRD** |

---

## 11. MVP Asset List

**Placeholder rule:** placeholder sprites use the same size and pivot (at the feet) as the final art, so swapping art never breaks colliders or animations.

| Category | Assets |
| :--- | :--- |
| Player | Ninja: Idle, Run, Jump, Fall, Double Jump (flip), Dash, Disguise (log + smoke puff), Hurt, Death, Throw (upper-body overlay). Placeholder now in game: kasa hat, glowing eyes, katana on the back, red scarf, with poses Idle, Run ×4, Jump, Fall, Dash (sword drawn) + a hi-res title version; double-jump flip, squash/stretch, breathing and blinking are procedural |
| Enemies | Spearman: Walk, Alert, Wind-up, Stab, Death · Swordsman: Walk, Alert, Wind-up, Slash, Shield Block, Death · Gunner: Idle, Aim, Shoot, Death · Dart projectile. Placeholder now in game, posed like the ninja but clearly different (warm red rim, red eyes, armour): Spearman = ashigaru with jingasa hat and yari; Swordsman = samurai with horned kabuto, mask, shoulder plates, katana + shield; Gunner = kneeling hooded assassin with a bamboo blowgun. Each has idle, wind-up and strike poses; Spearman and Swordsman also a 4-frame walk |
| Environment | Bamboo forest tileset (ground, platforms, edges, cliffs), watchtower, gate, shuriken switch, checkpoint torch (unlit / lit), exit shrine |
| Background | Misty mountains layer, bamboo silhouette layer, fog overlay, foreground silhouettes |
| Traps | Spikes, spiked ball + chain, spear trap |
| Collectibles | Coin, gem, scroll (+ faded "already collected" look) |
| VFX | Ink splatter, landing dust, dash sparks + ghost trail, shuriken trail, coin sparkle, gem shine, checkpoint flame, disguise smoke |
| UI | Logo, title art, buttons, hearts, coin / gem / scroll icons, 4 skill buttons with cooldown fill, Left / Right arrows, pause button, panels (Settings, Pause, Game Over, Level Complete), Level 1 thumbnail, "Coming Soon" lock |
| Audio | 2 BGM + 10 SFX (6.9), plus shield-block clank |
| Fonts | 1 brush-style display font + 1 readable body font (commercial-use licence, e.g., OFL) |

---

## 12. Milestones & Roadmap

| Milestone | Scope | Exit Criteria | Est. |
| :--- | :--- | :--- | :--- |
| **M0 Setup** | Unity 6 project (2D URP), packages, folder structure (8.2), Git + LFS, Boot / MainMenu / Level_01 scenes, Android build pipeline | Empty build installs and runs on an Android phone | 0.5 wk |
| **M1 Player Core** | Movement, jumps (coyote, buffer, variable, double), state machine, camera follow, keyboard + touch input, movement test room | Movement feels good on a real phone at 60 FPS | 1.5 wk |
| **M2 Combat & Skills** | Hitbox / hurtbox, damage resolution (8.7), shuriken, dash slash, disguise, cooldowns, lives + respawn, hit-stop, shake | Skill + hit-system criteria (Sec. 13) pass in test rooms | 1.5 wk |
| **M3 Enemies & Traps** | Enemy base + vision cone, 3 enemy types, shield, 4 traps, death zone, switch-gate | Each enemy / trap works in its test room | 2 wk |
| **M4 Level 1 Greybox** | Full layout (Sec. 9) in placeholder art, checkpoints, collectibles, exit shrine, tutorial hints | **Fun check:** 3+ first-time players finish it; design fixes done before art | 1.5 wk |
| **M5 UI, Save & Audio** | All screens (6.7), save system (8.13), audio manager + mixer, settings | Title → Level → Complete → Level Select loop works; progress survives force-close | 2 wk |
| **M6 Art & Polish** | Final art swap, animations, VFX, parallax, post-processing, transitions | No placeholder left; matches visual style (Sec. 4) | 2–3 wk* |
| **M7 Optimize, QA & Release** | Profiling on test devices, bug fixing, full Sec. 13 pass, store assets, closed testing | All acceptance criteria pass; AAB in closed testing | 1.5 wk + closed-test period |

**Status (2026-10-08):** ✅ M0 complete — project, packages, folders, scenes, layers, tests (19/19 passing), git + LFS and Android dev APK (75.8 MB). Verified on a real phone (Realme RMX5108, Android 16, arm64): app installs, launches in landscape, and Boot → MainMenu → Level_01 → MainMenu works with no crashes.

**Status (2026-10-08):** 🟡 M1 built, waiting on the owner's feel check — PlayerMotor (run, coyote time, jump buffer, variable + double jump), state machine, Cinemachine follow camera, keyboard + touch input, placeholder ninja art and `MovementTestRoom` (dev builds: Main Menu → "Movement Test Room"). Tests 33/33 passing, including PlayMode checks of jump heights, coyote time, jump buffer and double jump. On the phone: 60 FPS average, and touch Run (7 units/s) and Jump work. Remaining exit check: the owner plays the test room on the phone and confirms the movement feels good (multi-touch Run + Jump can't be scripted over adb).

**Status (2026-10-08):** 🟡 M2–M6 built on placeholder content; M7 partly done.
- **M2 Combat & Skills:** hit system (hybrid), damage resolution order, shuriken (pooled, spinning), katana dash slash (i-frames, afterimages, sparks), disguise (log, cancellable), Hurt / Dead states, hit-stop, screen shake.
- **M3 Enemies & Traps:** Spearman, shield Swordsman, Gunner (vision cone, "!" alert, telegraphed attacks), static spikes, death pits, swinging spiked balls, retracting spear traps, shuriken switch + gate.
- **M4 Level 1:** full layout of Sec. 9 (6 sections, 3 checkpoints, 3 scrolls, 3 gems, 201 coins, 5 + 3 + 3 enemies, all trap types, 11 tutorial hints, 2 secret areas, exit shrine).
- **M5 UI, Save & Audio:** Title, Level Select (1 playable + 4 "Coming Soon"), Settings, Credits, HUD, Pause, Game Over, Level Complete, touch controls with cooldown fills; JSON save with backup + migration and PlayerPrefs settings; audio manager with menu/gameplay music and 15 SFX.
- **M6 Polish (placeholder):** original procedural art in the reference style, parallax (mountains 0.1, bamboo 0.3, fog), particle effects, bloom / vignette / color grading, scene fades.
- **M7 so far:** 66 automated tests passing (47 EditMode incl. Level 1 content checks, 19 PlayMode incl. combat and hit-system checks); Android dev APK builds (content 75–80 MB); preview renders of every Level 1 section reviewed.
- **Still to do:** on-device check of this build and the owner's full playthrough; final art and audio (source still open); sprite atlases and low-end profiling; release AAB with the owner's keystore, privacy policy URL, store listing and closed testing (Sec. 15).

**Total:** ~12–14 weeks, assuming 1–2 full-time developers, plus Play closed-testing and review time.  
\* M6 depends heavily on the art source (still open — Sec. 16).

---

## 13. QA & Acceptance Criteria

### Test Devices
- Low-end Android: ~3 GB RAM, Android 8–10 (30 FPS minimum target)
- Mid-range Android: 4–6 GB RAM, recent mid-tier chipset (60 FPS target)
- Windows PC with keyboard

### Acceptance Criteria
| Area | MVP is accepted when… |
| :--- | :--- |
| Movement | Jump works up to 50 ms after leaving a ledge; jump pressed ≤ 100 ms before landing fires on landing; tap vs hold gives clearly different heights; double jump once per airtime |
| Hit system | Enemy hit → −1 life, knockback, 1 s blink, no further enemy damage during blink; trap → −1 life and respawn at last checkpoint after 1.5 s; 0 lives → Game Over |
| Skills | Cooldowns match Sec. 10; frontal shuriken is blocked by the Swordsman and a hit from behind kills him; dash kills all 3 enemy types; no enemy damage during dash i-frames |
| Disguise | Player can't move; passing enemies don't detect; ALERT enemies return to PATROL; cooldown starts when disguise ends |
| Collectibles | Coins / gems / scrolls stay counted after Game Over and after force-closing the app; a gem or scroll is never counted twice; stars = scrolls |
| Save integrity | Force-closing the app 20× during play never loses progress; a corrupted `save.json` loads the backup (or a fresh save) without crashing |
| Touch | Move + Jump + a skill can be held at once; no control under a notch; layout works from 16:9 to 21:9 |
| Android lifecycle | Home button / phone call pauses game and music; Back opens Pause in a level and goes back in menus |
| Audio | Music / Sound toggles work and persist after restart; menu ↔ gameplay music switches correctly |
| Performance | 60 FPS average on mid-range and never below 30 on low-end over a full playthrough; level load < 5 s; APK < 100 MB |
| Stability | 20 complete playthroughs with zero crashes |
| Completion | ≥ 60% of first-time playtesters finish Level 1 (stand-in for the completion KPI until analytics exist) |

### Automated Tests (Unity Test Framework)
- EditMode: save serialize / load, migration, corrupt-file recovery, cooldown timers, damage resolution rules
- PlayMode smoke test: `Level_01` loads, player spawns, checkpoint respawn works

---

## 14. Risks & Mitigations

| Risk | Impact | Mitigation |
| :--- | :--- | :--- |
| Art source still undecided | Delays M6 and launch | Placeholder-first; decide the art source before M4 ends; lock a style guide early |
| IP / naming conflict | Store rejection or takedown | Original name, art and audio only; no Ninja Arashi assets; search the name on Play Store + trademark databases before choosing |
| Low-end performance (fog, parallax overdraw, post-processing) | Misses 30 FPS target | Test on the low-end device from M1; Low quality tier; overdraw checks |
| Touch controls feel bad | Poor retention | Test on a real phone from M1; button size / position configurable |
| Scope creep from Phase 2 ideas | MVP slips | MVP scope locked (Sec. 5); new ideas go to the Post-MVP list |
| Save corruption | Players lose progress | Safe write + backup + automated tests (8.13) |
| Level 1 too hard / too easy | Low completion or short sessions | Greybox fun check at M4; checkpoint spacing; first-time-player playtests |
| Google Play testing requirement for new accounts | Launch delayed by 2+ weeks | Create the developer account early and recruit testers before M7 |

---

## 15. Android Release Checklist

- [ ] Google Play Developer account created (early — see Sec. 14)
- [ ] Final product name chosen → **package name** set (e.g., `com.<studio>.<game>`); it can never change after the first upload
- [ ] Upload keystore created and backed up in two safe places; Play App Signing enabled
- [ ] Version code incremented for every upload
- [ ] AAB built with IL2CPP, ARM64 + ARMv7, target API meeting the current requirement
- [ ] Privacy policy hosted at a public URL and linked from Settings
- [ ] Data safety form filled (MVP collects no personal data — re-check if any SDK is added)
- [ ] Content rating questionnaire (IARC) completed
- [ ] Store listing: 512×512 icon, 1024×500 feature graphic, landscape screenshots, short + full description
- [ ] "Rate Us" opens the app's Play Store page
- [ ] Internal testing → closed testing → production (new personal accounts must run a closed test with a minimum number of testers for 14 days before production — verify the current rule in Play Console)
- [ ] Final check on low-end and mid-range devices using the Play-installed build

---

## 16. Decisions Log

### Settled With Owner (2026-10-08)

| # | Topic | Decision |
| :--- | :--- | :--- |
| 1 | Hit system | Hybrid: enemy hit = −1 life + knockback + 1s i-frames, continue in place; trap/pit = −1 life + respawn at checkpoint |
| 2 | Enemy health | Spearman & Gunner die in one hit; Swordsman's shield blocks shuriken from the front (dash or hit from behind kills) |
| 3 | Disguise | No movement while disguised; ALERT enemies lose the player and return to PATROL |
| 4 | Game Over economy | Coins, gems, scrolls saved on pickup; Game Over restarts the level from the beginning |
| 5 | Resume | No mid-level resume in MVP; app restart starts the level from the beginning |
| 6 | Level Select | Level 1 playable, Levels 2–5 locked "Coming Soon", scroll counter x/3 |
| 7 | Music | 2 tracks: Menu + Gameplay |
| 8 | Remove Ads | Removed from MVP; ships with Ads/IAP |
| 9 | Switches | 1 shuriken switch-gate in Level 1 |
| 10 | Analytics | None in MVP; Play Console Android vitals for crashes/ANR; analytics Post-MVP |
| 11 | Unity version | Unity 6.5 (6000.5.7f1) now — the installed editor with Android support; upgrade to Unity 6.7 LTS when released |
| 12 | Art | Placeholder art first; final art source decided later |

### Proposed Defaults Added in v1.2 (review)
Needed to complete the PRD. Any of these can be changed before the related milestone starts.

| # | Topic | Proposed Default |
| :--- | :--- | :--- |
| 13 | Replay rewards | Coins respawn on every replay; gems and scrolls are one-time per ID |
| 14 | Respawn state | Checkpoint respawn doesn't reset the level (killed enemies stay dead, gates stay open); Retry after Game Over fully resets it |
| 15 | Lives | Not refilled at checkpoints |
| 16 | Skill usage | Shuriken and dash usable in air; disguise ground-only, cancellable early (Disguise or Jump), cooldown starts when it ends, no invincibility |
| 17 | Invincibility scope | Hit and dash i-frames protect from enemy attacks only; traps and death pits always apply |
| 18 | Body contact | Touching an enemy body doesn't hurt; only attacks, projectiles and traps do |
| 19 | Fairness | Every enemy attack has a visible wind-up |
| 20 | Level Complete screen | Added to UI (was missing): stars, stats, Replay, Level Select |
| 21 | Orientation & Android | Landscape only; safe-area aware UI; Android Back = Pause / Back |
| 22 | Swinging spiked balls | Scripted pendulum preferred over a physics joint for predictable timing |
| 23 | UI tech | uGUI + TextMeshPro (not UI Toolkit) |
| 24 | Touch layout | Matches the reference gameplay screenshot (owner request): ornate arrows bottom-left; Jump with Dash, Disguise and Shuriken around it bottom-right; radial cooldown fill on skill buttons |
| 25 | HUD counters | Coins and gems show the saved totals (as in the reference); scrolls show this level's x/3 |
| 26 | Placeholder content | Art, VFX and audio are original procedural placeholders generated by the Content Builder until the final art/audio source is decided |
| 27 | Gunner sight | Gunner vision cone is tilted 30° down so a tower Gunner can see the path below it |
| 28 | Movement control | Floating joystick instead of Left/Right buttons (owner request) |
| 29 | Enemy look | Same drawing style as the ninja, but distinct: warm red rim and eyes vs. the ninja's blue, armour and different headgear per type (owner request) |

### Still Open
- Final product name — needed before the first Play Console upload (the package name is permanent). "Shadow Blade" is already the name of an existing ninja platformer. "Ninja Arashi" name, logo and art cannot ship — reference images are inspiration only.
- Final art source (self-made / Asset Store / artist) — decide before M4 ends.
- Final audio (music + SFX) — the generated placeholders work but should be replaced.
- Privacy policy URL — `ExternalLinks.PrivacyPolicyUrl` is a placeholder (`example.com`) and must point at a real hosted policy before the Play Store upload.
- Release signing — the upload keystore has to be created and kept by the owner (Sec. 15); release AAB builds need it.

---

## 17. Glossary

| Term | Meaning |
| :--- | :--- |
| Coyote time | Short window after walking off a ledge in which jump still works |
| Jump buffer | A jump pressed just before landing is remembered and performed on landing |
| I-frames | Invincibility frames — time during which the player can't be damaged |
| Hit-stop | A tiny freeze on a strong hit that makes it feel heavy |
| Hitbox / Hurtbox | Collider that deals damage / collider that receives damage |
| Wind-up (telegraph) | Visible preparation before an enemy attack, so the player can react |
| Parallax | Background layers moving slower than the camera to create depth |
| Greybox | Level built with simple placeholder shapes to test gameplay before art |
| URP | Universal Render Pipeline — Unity's lightweight renderer, good for mobile |
| IL2CPP | Unity backend that compiles C# to native code (required for 64-bit Android) |
| AAB | Android App Bundle — the upload format for Google Play |
| D1 / D7 retention | % of players who return 1 day / 7 days after first install |