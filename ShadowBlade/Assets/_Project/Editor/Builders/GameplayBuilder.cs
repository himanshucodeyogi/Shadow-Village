using System.Collections.Generic;
using Game.Audio;
using Game.Collectibles;
using Game.Combat;
using Game.Data;
using Game.Enemies;
using Game.Input;
using Game.LevelObjects;
using Game.Player;
using Game.Player.Skills;
using Game.Traps;
using UnityEditor;
using UnityEngine;
using static Game.Editor.Builders.BuildUtil;

namespace Game.Editor.Builders
{
    /// <summary>Gameplay prefabs and the assets they use.</summary>
    internal sealed class Prefabs
    {
        public InputReader Input;
        public SoundLibrary Sounds;
        public GameObject Player, Shuriken, Dart;
        public GameObject Spearman, Swordsman, Gunner, Boss;
        public GameObject SwingingBall, SpearTrap;
        public GameObject Checkpoint, ExitShrine, Gate, Switch;
        public GameObject Coin, Gem, Scroll;
    }

    /// <summary>
    /// Builds config assets (PRD Sec. 10), the sound library, and the player, enemy, trap,
    /// level-object and collectible prefabs.
    /// </summary>
    internal static class GameplayBuilder
    {
        private const string Root = "Assets/_Project";
        private const string PrefabRoot = Root + "/Prefabs";

        public static Prefabs Build(Art art, Vfx vfx)
        {
            var prefabs = new Prefabs
            {
                Input = AssetDatabase.LoadAssetAtPath<InputReader>(Root + "/Input/InputReader.asset"),
                Sounds = BuildSoundLibrary(),
            };

            PhysicsMaterial2D noFriction = LoadOrCreateNoFriction();
            var movement = AssetDatabase.LoadAssetAtPath<PlayerMovementConfig>(Root + "/Data/Player/PlayerMovementConfig.asset");
            var combat = LoadOrCreate<PlayerCombatConfig>(Root + "/Data/Player/PlayerCombatConfig.asset");
            var skills = LoadOrCreate<SkillsConfig>(Root + "/Data/Skills/SkillsConfig.asset");

            prefabs.Shuriken = BuildProjectile("Shuriken", art.Shuriken, HitType.Shuriken, Mask("Enemy", "Interactable", "Ground"), 0.18f, 900f, vfx.ImpactSpark);
            prefabs.Dart = BuildProjectile("Dart", art.Dart, HitType.EnemyProjectile, Mask("Player", "Ground"), 0.1f, 0f, vfx.ImpactSpark);
            prefabs.Player = BuildPlayer(art, vfx, prefabs, noFriction, movement, combat, skills);

            // Wind-ups are a little longer than the PRD's first pass so attacks are easier to read and dodge.
            EnemyConfig spearman = EnemyConfigAsset("Spearman", patrol: 2f, alert: 2f, distance: 4f, range: 1.5f, windUp: 0.5f, cooldown: 1.2f);
            EnemyConfig swordsman = EnemyConfigAsset("Swordsman", patrol: 2f, alert: 3f, distance: 4f, range: 1.2f, windUp: 0.45f, cooldown: 1.2f);
            EnemyConfig gunner = EnemyConfigAsset("Gunner", patrol: 0f, alert: 0f, distance: 0f, range: 0f, windUp: 0.3f, cooldown: 2f);

            prefabs.Spearman = BuildMeleeEnemy("Spearman", art.Spearman, spearman, art, vfx, noFriction, new Vector2(0.8f, 1.8f), 2.05f, shield: null);
            prefabs.Swordsman = BuildMeleeEnemy("Swordsman", art.Swordsman, swordsman, art, vfx, noFriction, new Vector2(0.9f, 1.85f), 2.3f, shield: art.Shield);
            prefabs.Gunner = BuildGunner(art, vfx, gunner, prefabs.Dart);

            // Boss: stands still until it sees the player, then chases; sees the whole arena.
            EnemyConfig boss = EnemyConfigAsset("Boss", patrol: 0f, alert: 2.6f, distance: 0f, range: 2.6f, windUp: 0.7f, cooldown: 0.9f);
            Set(boss, ("visionRange", 16f), ("visionAngle", 180f), ("reactionDelay", 0.8f), ("loseSightTimeout", 6f),
                ("attackActiveTime", 0.15f), ("projectileSpeed", 7f), ("projectileRange", 16f), ("staggerTime", 0.35f));
            prefabs.Boss = BuildBoss(art, vfx, boss, prefabs.Dart);

            prefabs.SwingingBall = BuildSwingingBall(art);
            prefabs.SpearTrap = BuildSpearTrap(art);

            prefabs.Checkpoint = BuildCheckpoint(art, vfx);
            prefabs.ExitShrine = BuildExitShrine(art);
            prefabs.Gate = BuildGate(art);
            prefabs.Switch = BuildSwitch(art);

            prefabs.Coin = BuildCollectible("Coin", art.Coin, CollectibleKind.Coin, vfx.CoinSparkle, new Vector2(0.6f, 0.6f));
            prefabs.Gem = BuildCollectible("Gem", art.Gem, CollectibleKind.Gem, vfx.GemShine, new Vector2(0.7f, 0.7f));
            prefabs.Scroll = BuildCollectible("Scroll", art.Scroll, CollectibleKind.Scroll, vfx.ScrollSparkle, new Vector2(0.8f, 0.6f));
            return prefabs;
        }

        // ---------------------------------------------------------------- assets

        private static PhysicsMaterial2D LoadOrCreateNoFriction()
        {
            const string path = Root + "/Materials/NoFriction.physicsMaterial2D";
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (material == null)
            {
                material = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
                AssetDatabase.CreateAsset(material, path);
            }
            AssetDatabase.DeleteAsset(Root + "/Materials/PlayerNoFriction.physicsMaterial2D");
            return material;
        }

        private static EnemyConfig EnemyConfigAsset(string type, float patrol, float alert, float distance, float range, float windUp, float cooldown)
        {
            var config = LoadOrCreate<EnemyConfig>($"{Root}/Data/Enemies/{type}Config.asset");
            Set(config, ("patrolSpeed", patrol), ("alertSpeed", alert), ("patrolDistance", distance),
                ("attackRange", range), ("attackWindUp", windUp), ("attackCooldown", cooldown));
            return config;
        }

        private static SoundLibrary BuildSoundLibrary()
        {
            var volumes = new Dictionary<SfxId, float>
            {
                [SfxId.CoinClink] = 0.55f, [SfxId.ButtonClick] = 0.5f, [SfxId.Jump] = 0.6f, [SfxId.GateOpen] = 0.8f,
                [SfxId.HitImpact] = 0.9f, [SfxId.Death] = 0.9f, [SfxId.EnemySwing] = 0.6f, [SfxId.DartThrow] = 0.7f,
            };

            var library = LoadOrCreate<SoundLibrary>($"{Root}/Audio/SoundLibrary.asset");
            var serialized = new SerializedObject(library);
            SfxId[] ids = (SfxId[])System.Enum.GetValues(typeof(SfxId));
            SerializedProperty sfx = serialized.FindProperty("sfx");
            sfx.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                string path = $"{Root}/Audio/SFX/{ids[i]}.wav";
                ConfigureClip(path, streaming: false);
                SerializedProperty entry = sfx.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").intValue = (int)ids[i];
                entry.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                entry.FindPropertyRelative("volume").floatValue = volumes.TryGetValue(ids[i], out float volume) ? volume : 0.8f;
            }

            SerializedProperty music = serialized.FindProperty("music");
            (MusicId id, string file, float volume)[] tracks = { (MusicId.Menu, "MenuTheme", 0.6f), (MusicId.Gameplay, "GameplayTheme", 0.5f) };
            music.arraySize = tracks.Length;
            for (int i = 0; i < tracks.Length; i++)
            {
                string path = $"{Root}/Audio/Music/{tracks[i].file}.wav";
                ConfigureClip(path, streaming: true);
                SerializedProperty entry = music.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").intValue = (int)tracks[i].id;
                entry.FindPropertyRelative("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                entry.FindPropertyRelative("volume").floatValue = tracks[i].volume;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return library;
        }

        // PRD 8.15: music streamed (Vorbis), SFX decompressed on load.
        private static void ConfigureClip(string path, bool streaming)
        {
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            importer.forceToMono = true;
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = streaming ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = streaming ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        // ---------------------------------------------------------------- player and projectiles

        private static GameObject BuildProjectile(string name, Sprite sprite, HitType type, int mask, float radius, float spin, GameObject impact)
        {
            var root = new GameObject(name);
            SpriteRenderer visual = SpriteChild(root.transform, "Visual", sprite, Vector3.zero, 12);
            var projectile = root.AddComponent<Projectile>();
            Set(projectile, ("hitType", type), ("hitMask", new LayerMask { value = mask }), ("radius", radius),
                ("visual", visual.transform), ("spinSpeed", spin), ("impactVfx", impact));
            return SavePrefab(root, $"{PrefabRoot}/Projectiles/{name}.prefab");
        }

        private static GameObject BuildPlayer(Art art, Vfx vfx, Prefabs prefabs, PhysicsMaterial2D material,
            PlayerMovementConfig movement, PlayerCombatConfig combat, SkillsConfig skills)
        {
            var root = new GameObject("Player") { layer = Layer("Player"), tag = "Player" };

            var body = root.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            var capsule = root.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.8f, 1.8f);
            capsule.offset = new Vector2(0f, 0.9f);
            capsule.sharedMaterial = material;

            // The controller's RequireComponent attributes add the motor, health, animator and skills.
            var controller = root.AddComponent<PlayerController>();
            var motor = root.GetComponent<PlayerMotor>();
            var health = root.GetComponent<PlayerHealth>();
            var shuriken = root.GetComponent<ShurikenSkill>();
            var dash = root.GetComponent<DashSlashSkill>();
            var disguise = root.GetComponent<DisguiseSkill>();
            var animator = root.GetComponent<PlayerAnimator>();

            // Visual (feet, squash) > Body (center, flip) > Sprite (feet-pivot sprite).
            Transform visual = Child(root.transform, "Visual", Vector3.zero).transform;
            Transform bodyPivot = Child(visual, "Body", new Vector3(0f, 0.9f, 0f)).transform;
            SpriteRenderer sprite = SpriteChild(bodyPivot, "Sprite", art.Ninja, new Vector3(0f, -0.9f, 0f), 10);

            Set(motor, ("config", movement), ("groundMask", new LayerMask { value = Mask("Ground") }));
            Set(health, ("config", combat));
            Set(shuriken, ("config", skills), ("shurikenPrefab", prefabs.Shuriken.GetComponent<Projectile>()));
            Set(dash, ("config", skills));
            Set(disguise, ("config", skills));
            Set(animator, ("squashPivot", visual), ("flipPivot", bodyPivot), ("sprite", sprite), ("logSprite", art.NinjaLog),
                ("jumpSprite", art.NinjaJump), ("fallSprite", art.NinjaFall), ("dashSprite", art.NinjaDash),
                ("landDustVfx", vfx.LandDust), ("dashSparksVfx", vfx.DashSparks), ("smokeVfx", vfx.Smoke), ("deathVfx", vfx.InkSplatter));
            SetArray(animator, "runFrames", art.NinjaRun);
            Set(controller, ("input", prefabs.Input), ("enemyMask", new LayerMask { value = Mask("Enemy") }));

            return SavePrefab(root, $"{PrefabRoot}/Player/Player.prefab");
        }

        // ---------------------------------------------------------------- enemies

        private static GameObject BuildMeleeEnemy(string name, EnemySprites sprites, EnemyConfig config, Art art, Vfx vfx,
            PhysicsMaterial2D material, Vector2 size, float alertHeight, Sprite shield)
        {
            GameObject root = EnemyRoot(name, material, dynamic: true, size);
            var ai = root.AddComponent<MeleeEnemyAI>();
            (Transform visual, SpriteRenderer bodySprite, GameObject alert) = EnemyVisuals(root, sprites, art, alertHeight);

            EnemyShield enemyShield = null;
            if (shield != null)
            {
                // Held in the front hand of the samurai pose.
                SpriteRenderer shieldSprite = SpriteChild(visual, "Shield", shield, new Vector3(0.33f, 0.92f, 0f), 9);
                enemyShield = root.AddComponent<EnemyShield>();
                Set(enemyShield, ("shieldSprite", shieldSprite), ("blockVfx", vfx.ImpactSpark));
            }

            Set(ai, ("config", config), ("shield", enemyShield), ("startFacing", -1),
                ("groundMask", new LayerMask { value = Mask("Ground") }), ("playerMask", new LayerMask { value = Mask("Player") }),
                ("visualRoot", visual), ("bodySprite", bodySprite), ("alertIcon", alert), ("deathVfx", vfx.InkSplatter));
            return SavePrefab(root, $"{PrefabRoot}/Enemies/{name}.prefab");
        }

        private static GameObject BuildGunner(Art art, Vfx vfx, EnemyConfig config, GameObject dart)
        {
            GameObject root = EnemyRoot("Gunner", null, dynamic: false, new Vector2(0.9f, 1.2f));
            var ai = root.AddComponent<GunnerAI>();
            (Transform visual, SpriteRenderer bodySprite, GameObject alert) = EnemyVisuals(root, art.Gunner, art, 1.65f);
            Set(root.GetComponent<VisionCone>(), ("eyeOffset", new Vector2(0f, 1f)), ("tilt", -30f));

            Set(ai, ("config", config), ("startFacing", -1),
                ("groundMask", new LayerMask { value = Mask("Ground") }), ("playerMask", new LayerMask { value = Mask("Player") }),
                ("visualRoot", visual), ("bodySprite", bodySprite), ("alertIcon", alert), ("deathVfx", vfx.InkSplatter),
                ("dartPrefab", dart.GetComponent<Projectile>()), ("muzzleOffset", new Vector2(1.15f, 1.08f)));
            return SavePrefab(root, $"{PrefabRoot}/Enemies/Gunner.prefab");
        }

        private static GameObject BuildBoss(Art art, Vfx vfx, EnemyConfig config, GameObject dart)
        {
            const float scale = 1.7f;
            GameObject root = EnemyRoot("Boss", null, dynamic: true, new Vector2(1.3f, 3.1f));
            root.GetComponent<Rigidbody2D>().mass = 50f;
            var ai = root.AddComponent<BossAI>();
            (Transform visual, SpriteRenderer bodySprite, GameObject alert) = EnemyVisuals(root, art.Swordsman, art, 3.8f);
            visual.localScale = new Vector3(scale, scale, 1f);
            Set(root.GetComponent<VisionCone>(), ("eyeOffset", new Vector2(0f, 2.4f)));

            // World-space health bar above the head; on the root so it doesn't flip with the boss.
            const float barWidth = 2.6f;
            GameObject bar = Child(root.transform, "HealthBar", new Vector3(0f, 4.4f, 0f));
            SpriteChild(bar.transform, "Back", art.Square, Vector3.zero, 14, new Color(0.05f, 0.05f, 0.05f, 0.85f)).transform.localScale = new Vector3(barWidth + 0.12f, 0.3f, 1f);
            SpriteRenderer fill = SpriteChild(bar.transform, "Fill", art.Square, Vector3.zero, 15, new Color(0.85f, 0.12f, 0.1f));
            fill.transform.localScale = new Vector3(barWidth, 0.18f, 1f);

            Set(ai, ("config", config), ("startFacing", -1), ("bodyColor", new Color(0.85f, 0.5f, 0.55f)),
                ("groundMask", new LayerMask { value = Mask("Ground") }), ("playerMask", new LayerMask { value = Mask("Player") }),
                ("visualRoot", visual), ("bodySprite", bodySprite), ("alertIcon", alert), ("deathVfx", vfx.InkSplatter),
                ("killHitStop", 0.25f), ("killShake", 1.2f), ("healthFill", fill.transform), ("healthBar", bar),
                ("dartPrefab", dart.GetComponent<Projectile>()), ("muzzleOffset", new Vector2(0.9f, 2f)));
            return SavePrefab(root, $"{PrefabRoot}/Enemies/Boss.prefab");
        }

        private static GameObject EnemyRoot(string name, PhysicsMaterial2D material, bool dynamic, Vector2 size)
        {
            var root = new GameObject(name) { layer = Layer("Enemy") };
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = dynamic ? RigidbodyType2D.Dynamic : RigidbodyType2D.Kinematic;
            body.gravityScale = 3f;
            body.mass = 5f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            var capsule = root.AddComponent<CapsuleCollider2D>();
            capsule.size = size;
            capsule.offset = new Vector2(0f, size.y / 2f);
            capsule.sharedMaterial = material;

            var vision = root.AddComponent<VisionCone>();
            Set(vision, ("obstacleMask", new LayerMask { value = Mask("Ground") }));
            return root;
        }

        private static (Transform visual, SpriteRenderer body, GameObject alert) EnemyVisuals(GameObject root, EnemySprites sprites, Art art, float alertHeight)
        {
            Transform visual = Child(root.transform, "Visual", Vector3.zero).transform;
            SpriteRenderer body = SpriteChild(visual, "Sprite", sprites.Idle, Vector3.zero, 8);
            var animator = root.AddComponent<EnemyAnimator>();
            Set(animator, ("body", body), ("idle", sprites.Idle), ("windUp", sprites.WindUp), ("strike", sprites.Strike));
            SetArray(animator, "walk", sprites.Walk);

            SpriteRenderer alert = SpriteChild(root.transform, "Alert", art.Alert, new Vector3(0f, alertHeight, 0f), 15);
            alert.gameObject.SetActive(false);
            return (visual, body, alert.gameObject);
        }

        // ---------------------------------------------------------------- traps

        private static GameObject BuildSwingingBall(Art art)
        {
            const float length = 4.5f;
            var root = new GameObject("SwingingBall");
            root.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
            root.AddComponent<SwingingHazard>();

            SpriteChild(root.transform, "Anchor", art.Square, Vector3.zero, 3, new Color(0.1f, 0.1f, 0.11f)).transform.localScale = new Vector3(0.35f, 0.35f, 1f);
            SpriteRenderer chain = SpriteChild(root.transform, "Chain", art.Square, new Vector3(0f, -length / 2f, 0f), 3, new Color(0.16f, 0.16f, 0.17f));
            chain.transform.localScale = new Vector3(0.08f, length, 1f);

            SpriteRenderer ball = SpriteChild(root.transform, "Ball", art.SpikedBall, new Vector3(0f, -length, 0f), 6);
            ball.gameObject.layer = Layer("Hazard");
            var collider = ball.gameObject.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.55f;
            ball.gameObject.AddComponent<Hazard>();
            return SavePrefab(root, $"{PrefabRoot}/Traps/SwingingBall.prefab");
        }

        private static GameObject BuildSpearTrap(Art art)
        {
            var root = new GameObject("SpearTrap");
            var trap = root.AddComponent<SpearTrap>();
            SpriteChild(root.transform, "Slot", art.Square, new Vector3(0f, 0.06f, 0f), 2, new Color(0.1f, 0.1f, 0.11f)).transform.localScale = new Vector3(0.6f, 0.12f, 1f);

            // Retracted the tip sits just below the ground; it draws behind the ground blocks.
            SpriteRenderer spear = SpriteChild(root.transform, "Spear", art.Spear, new Vector3(0f, -2.6f, 0f), -1);
            spear.gameObject.layer = Layer("Hazard");
            var body = spear.gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            var collider = spear.gameObject.AddComponent<BoxCollider2D>();
            collider.isTrigger = true;
            collider.size = new Vector2(0.22f, 1.3f);
            collider.offset = new Vector2(0f, 1.85f);
            spear.gameObject.AddComponent<Hazard>();

            Set(trap, ("spear", body), ("spearHazard", collider), ("travel", 1.9f));
            return SavePrefab(root, $"{PrefabRoot}/Traps/SpearTrap.prefab");
        }

        // ---------------------------------------------------------------- level objects

        private static GameObject BuildCheckpoint(Art art, Vfx vfx)
        {
            var root = new GameObject("Checkpoint") { layer = Layer("Trigger") };
            var trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.5f, 3f);
            trigger.offset = new Vector2(0f, 1.5f);

            SpriteChild(root.transform, "Torch", art.Torch, Vector3.zero, 5);
            GameObject flame = SpriteChild(root.transform, "Flame", art.Flame, new Vector3(0f, 1.28f, 0f), 6).gameObject;
            var particles = (GameObject)PrefabUtility.InstantiatePrefab(vfx.CheckpointFlame, flame.transform);
            particles.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            Transform respawn = Child(root.transform, "RespawnPoint", new Vector3(0f, 0.05f, 0f)).transform;

            Set(root.AddComponent<Checkpoint>(), ("respawnPoint", respawn), ("flame", flame));
            return SavePrefab(root, $"{PrefabRoot}/LevelObjects/Checkpoint.prefab");
        }

        private static GameObject BuildExitShrine(Art art)
        {
            var root = new GameObject("ExitShrine") { layer = Layer("Trigger") };
            var trigger = root.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(2.6f, 3.5f);
            trigger.offset = new Vector2(0f, 1.75f);
            SpriteChild(root.transform, "Torii", art.Torii, Vector3.zero, -5);
            root.AddComponent<ExitShrine>();
            return SavePrefab(root, $"{PrefabRoot}/LevelObjects/ExitShrine.prefab");
        }

        private static GameObject BuildGate(Art art)
        {
            var root = new GameObject("Gate") { layer = Layer("Ground") };
            var blocker = root.AddComponent<BoxCollider2D>();
            blocker.size = new Vector2(0.75f, 4f);
            blocker.offset = new Vector2(0f, 2f);
            SpriteChild(root.transform, "Bars", art.Gate, Vector3.zero, 3);
            Set(root.AddComponent<Gate>(), ("blocker", blocker), ("openHeight", 4.2f));
            return SavePrefab(root, $"{PrefabRoot}/LevelObjects/Gate.prefab");
        }

        private static GameObject BuildSwitch(Art art)
        {
            var root = new GameObject("ShurikenSwitch") { layer = Layer("Interactable") };
            var target = root.AddComponent<CircleCollider2D>();
            target.radius = 0.45f;
            target.offset = new Vector2(0f, 1.2f);
            SpriteChild(root.transform, "Post", art.Square, new Vector3(0f, 0.55f, 0f), 3, new Color(0.18f, 0.12f, 0.08f)).transform.localScale = new Vector3(0.14f, 1.1f, 1f);
            SpriteRenderer face = SpriteChild(root.transform, "Target", art.SwitchTarget, new Vector3(0f, 1.2f, 0f), 4);
            Set(root.AddComponent<ShurikenSwitch>(), ("target", face));
            return SavePrefab(root, $"{PrefabRoot}/LevelObjects/ShurikenSwitch.prefab");
        }

        // ---------------------------------------------------------------- collectibles

        private static GameObject BuildCollectible(string name, Sprite sprite, CollectibleKind kind, GameObject vfx, Vector2 pickupSize)
        {
            var root = new GameObject(name) { layer = Layer("Collectible") };
            var pickup = root.AddComponent<BoxCollider2D>();
            pickup.isTrigger = true;
            pickup.size = pickupSize;

            SpriteRenderer visual = SpriteChild(root.transform, "Visual", sprite, Vector3.zero, 5);
            Set(root.AddComponent<Collectible>(), ("kind", kind), ("visual", visual.transform), ("collectVfx", vfx));
            return SavePrefab(root, $"{PrefabRoot}/Collectibles/{name}.prefab");
        }
    }
}
