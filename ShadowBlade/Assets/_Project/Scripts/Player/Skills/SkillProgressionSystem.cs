using Game.Core;
using Game.Data;
using Game.Save;
using UnityEngine;

namespace Game.Player.Skills
{
    public enum SkillTier
    {
        Tier1_Apprentice = 1,
        Tier2_Shinobi = 2,
        Tier3_ShadowAdept = 3,
        Tier4_MasterAssassin = 4,
        Tier5_LegendaryShinobi = 5,
    }

    /// <summary>
    /// Level-based skill progression: as the ninja advances through the levels (and in Hard Mode),
    /// skills unlock enhanced capabilities (multi-shuriken fans, longer dash slashes with katana wave,
    /// and stun-smoke disguise decoy).
    /// Defaults to Tier 1 when no LevelManager is active so isolated tests use the base config.
    /// </summary>
    public static class SkillProgressionSystem
    {
        public static SkillTier CurrentTier
        {
            get
            {
                LevelManager level = LevelManager.Current;
                if (level == null)
                    level = Object.FindFirstObjectByType<LevelManager>();

                if (level == null || string.IsNullOrEmpty(level.LevelId))
                    return SkillTier.Tier1_Apprentice;

                int baseTier = GetTierForLevelId(level.LevelId);

                // In Hard Mode, player has honed reflexes to match the extreme challenge.
                if (SettingsStore.HardMode)
                    baseTier = Mathf.Clamp(baseTier + 1, 1, 5);

                return (SkillTier)baseTier;
            }
        }

        public static string TierTitle => CurrentTier switch
        {
            SkillTier.Tier1_Apprentice => "Apprentice",
            SkillTier.Tier2_Shinobi => "Shinobi",
            SkillTier.Tier3_ShadowAdept => "Shadow Adept",
            SkillTier.Tier4_MasterAssassin => "Master Assassin",
            _ => "Legendary Shinobi",
        };

        private static int GetTierForLevelId(string levelId)
        {
            if (levelId == SaveManager.TrainingLevelId || levelId == "level_01")
                return 1;
            if (levelId == "level_02")
                return 2;
            if (levelId == "level_03")
                return 3;
            if (levelId == "level_04")
                return 4;
            if (levelId == "level_05" || levelId == "level_06")
                return 5;

            return 1;
        }

        // ---------- Shuriken Tuning ----------

        public static int GetShurikenCount(SkillsConfig config)
        {
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice or SkillTier.Tier2_Shinobi => 1,
                SkillTier.Tier3_ShadowAdept => 2,
                _ => 3, // Tier 4 and 5 throw 3 shurikens in a fan
            };
        }

        public static float GetShurikenSpeed(SkillsConfig config)
        {
            float baseSpeed = config != null ? config.ShurikenSpeed : 18f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseSpeed,
                SkillTier.Tier2_Shinobi => baseSpeed * 1.15f,
                SkillTier.Tier3_ShadowAdept => baseSpeed * 1.25f,
                SkillTier.Tier4_MasterAssassin => baseSpeed * 1.35f,
                _ => baseSpeed * 1.5f,
            };
        }

        public static float GetShurikenCooldown(SkillsConfig config)
        {
            float baseCooldown = config != null ? config.ShurikenCooldown : 1f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseCooldown,
                SkillTier.Tier2_Shinobi => baseCooldown * 0.88f,
                SkillTier.Tier3_ShadowAdept => baseCooldown * 0.8f,
                SkillTier.Tier4_MasterAssassin => baseCooldown * 0.72f,
                _ => baseCooldown * 0.65f,
            };
        }

        public static float[] GetShurikenAngles(int count)
        {
            if (count <= 1)
                return new[] { 0f };
            if (count == 2)
                return new[] { -6f, 8f };
            return new[] { 0f, 14f, -14f }; // 3-shuriken fan
        }

        // ---------- Dash Slash Tuning ----------

        public static float GetDashDistance(SkillsConfig config)
        {
            float baseDistance = config != null ? config.DashDistance : 4f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseDistance,
                SkillTier.Tier2_Shinobi => baseDistance + 0.5f,
                SkillTier.Tier3_ShadowAdept => baseDistance + 1.0f,
                SkillTier.Tier4_MasterAssassin => baseDistance + 1.5f,
                _ => baseDistance + 2.0f,
            };
        }

        public static float GetDashCooldown(SkillsConfig config)
        {
            float baseCooldown = config != null ? config.DashCooldown : 2f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseCooldown,
                SkillTier.Tier2_Shinobi => baseCooldown * 0.88f,
                SkillTier.Tier3_ShadowAdept => baseCooldown * 0.78f,
                SkillTier.Tier4_MasterAssassin => baseCooldown * 0.68f,
                _ => baseCooldown * 0.58f,
            };
        }

        public static Vector2 GetDashHitSize(SkillsConfig config)
        {
            Vector2 baseSize = config != null ? config.DashHitSize : new Vector2(1.4f, 1.6f);
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseSize,
                SkillTier.Tier2_Shinobi => new Vector2(baseSize.x * 1.15f, baseSize.y * 1.15f),
                SkillTier.Tier3_ShadowAdept => new Vector2(baseSize.x * 1.3f, baseSize.y * 1.25f),
                _ => new Vector2(baseSize.x * 1.5f, baseSize.y * 1.35f),
            };
        }

        public static bool HasDashResetOnKill => CurrentTier >= SkillTier.Tier5_LegendaryShinobi;

        // ---------- Disguise Tuning ----------

        public static float GetDisguiseDuration(SkillsConfig config)
        {
            float baseDuration = config != null ? config.DisguiseDuration : 3f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseDuration,
                SkillTier.Tier2_Shinobi => baseDuration + 0.5f,
                SkillTier.Tier3_ShadowAdept => baseDuration + 1.0f,
                _ => baseDuration + 1.5f,
            };
        }

        public static float GetDisguiseCooldown(SkillsConfig config)
        {
            float baseCooldown = config != null ? config.DisguiseCooldown : 5f;
            return CurrentTier switch
            {
                SkillTier.Tier1_Apprentice => baseCooldown,
                SkillTier.Tier2_Shinobi => baseCooldown * 0.9f,
                SkillTier.Tier3_ShadowAdept => baseCooldown * 0.8f,
                SkillTier.Tier4_MasterAssassin => baseCooldown * 0.7f,
                _ => baseCooldown * 0.6f,
            };
        }

        public static bool HasSmokeStun => CurrentTier >= SkillTier.Tier3_ShadowAdept;
        public static float SmokeStunRadius => 3.6f;
    }
}
