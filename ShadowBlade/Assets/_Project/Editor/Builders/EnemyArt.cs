using UnityEngine;
using static Game.Editor.Builders.Sdf;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Enemy characters, drawn the same way as the ninja (posed ink silhouettes at 128 px per unit,
    /// facing right) but clearly different from him: a warm red rim instead of the ninja's cool
    /// blue one, red eyes, armour, and their own headgear and weapons.
    /// - Spearman: ashigaru foot soldier, flat jingasa hat, lacquered armour, long yari.
    /// - Swordsman: bulky samurai, horned kabuto, face mask, big shoulder plates, katana (+ shield sprite).
    /// - Gunner: kneeling hooded assassin with a cloth mask and a long bamboo blowgun.
    /// </summary>
    internal static class EnemyArt
    {
        public const float PixelsPerUnit = 128f;

        private static readonly Color Ink = new(0.06f, 0.05f, 0.055f);
        private static readonly Color Rim = new(0.46f, 0.16f, 0.12f);
        private static readonly Color Eye = new(1f, 0.32f, 0.18f);
        private static readonly Color Lacquer = new(0.36f, 0.07f, 0.06f);
        private static readonly Color Crest = new(0.70f, 0.13f, 0.08f);
        private static readonly Color Gold = new(0.66f, 0.52f, 0.22f);
        private static readonly Color Steel = new(0.80f, 0.82f, 0.87f);
        private static readonly Color Shaft = new(0.33f, 0.22f, 0.13f);
        private static readonly Color Bamboo = new(0.52f, 0.47f, 0.24f);

        /// <summary>Joints for one frame. Hands, elbows and the weapon tip are absolute; Lean and Bob move the head and torso.</summary>
        public struct Pose
        {
            public Vector2 BackKnee, BackFoot, FrontKnee, FrontFoot;
            public Vector2 BackElbow, BackHand, FrontElbow, FrontHand;
            public Vector2 WeaponTip;
            public float Lean, Bob;
            public bool Puff;
        }

        public sealed class Design
        {
            public string Name;
            public int Width, Height;
            public float FeetX;
            public Pose Idle, WindUp, Strike;
            public Pose[] Walk;
            public System.Func<Vector2, Pose, Color> Draw;

            public Vector2 Pivot => new(FeetX / Width, 0f);
        }

        // ---------------------------------------------------------------- Spearman

        public static readonly Design Spearman = new()
        {
            Name = "Spearman", Width = 288, Height = 256, FeetX = 96f, Draw = DrawSpearman,
            Idle = new()
            {
                BackKnee = new(86f, 54f), BackFoot = new(80f, 8f), FrontKnee = new(110f, 54f), FrontFoot = new(116f, 8f),
                BackElbow = new(78f, 126f), BackHand = new(92f, 116f), FrontElbow = new(126f, 128f), FrontHand = new(136f, 126f),
                WeaponTip = new(250f, 156f),
            },
            Walk = new Pose[]
            {
                new()
                {
                    BackKnee = new(80f, 58f), BackFoot = new(62f, 22f), FrontKnee = new(118f, 60f), FrontFoot = new(130f, 12f),
                    BackElbow = new(80f, 128f), BackHand = new(94f, 118f), FrontElbow = new(128f, 130f), FrontHand = new(138f, 128f),
                    WeaponTip = new(252f, 160f), Lean = 3f,
                },
                new()
                {
                    BackKnee = new(92f, 62f), BackFoot = new(80f, 36f), FrontKnee = new(106f, 56f), FrontFoot = new(104f, 8f),
                    BackElbow = new(80f, 124f), BackHand = new(94f, 114f), FrontElbow = new(128f, 126f), FrontHand = new(138f, 124f),
                    WeaponTip = new(252f, 154f), Lean = 3f, Bob = 3f,
                },
                new()
                {
                    BackKnee = new(118f, 60f), BackFoot = new(130f, 12f), FrontKnee = new(80f, 58f), FrontFoot = new(62f, 22f),
                    BackElbow = new(80f, 128f), BackHand = new(94f, 118f), FrontElbow = new(128f, 130f), FrontHand = new(138f, 128f),
                    WeaponTip = new(252f, 160f), Lean = 3f,
                },
                new()
                {
                    BackKnee = new(106f, 56f), BackFoot = new(104f, 8f), FrontKnee = new(92f, 62f), FrontFoot = new(80f, 36f),
                    BackElbow = new(80f, 124f), BackHand = new(94f, 114f), FrontElbow = new(128f, 126f), FrontHand = new(138f, 124f),
                    WeaponTip = new(252f, 154f), Lean = 3f, Bob = 3f,
                },
            },
            WindUp = new()
            {
                BackKnee = new(80f, 56f), BackFoot = new(68f, 8f), FrontKnee = new(112f, 56f), FrontFoot = new(122f, 8f),
                BackElbow = new(62f, 128f), BackHand = new(70f, 118f), FrontElbow = new(106f, 136f), FrontHand = new(114f, 126f),
                WeaponTip = new(228f, 150f), Lean = -6f,
            },
            Strike = new()
            {
                BackKnee = new(78f, 52f), BackFoot = new(56f, 10f), FrontKnee = new(132f, 50f), FrontFoot = new(146f, 8f),
                BackElbow = new(104f, 132f), BackHand = new(120f, 124f), FrontElbow = new(150f, 136f), FrontHand = new(166f, 130f),
                WeaponTip = new(284f, 148f), Lean = 12f, Bob = 4f,
            },
        };

        private static Color DrawSpearman(Vector2 p, Pose pose)
        {
            float lean = pose.Lean, drop = -pose.Bob;
            var hipBack = new Vector2(88f, 100f);
            var hipFront = new Vector2(104f, 100f);
            var shoulderBack = new Vector2(76f + lean, 154f + drop);
            var shoulderFront = new Vector2(116f + lean, 154f + drop);
            var head = new Vector2(101f + lean, 182f + drop);

            float Torso(Vector2 q) => Min(
                Convex(q, new Vector2(80f, 98f), new Vector2(112f, 98f), new Vector2(126f + lean, 160f + drop), new Vector2(66f + lean, 160f + drop)),
                Convex(q, new Vector2(73f, 70f), new Vector2(119f, 70f), new Vector2(113f, 102f), new Vector2(79f, 102f)));

            float Body(Vector2 q) => Min(
                Legs(q, hipBack, hipFront, pose, 10f, 6f),
                Torso(q),
                RoundRect(q, new Vector2(68f + lean, 150f + drop), new Vector2(11f, 8f), 3f),
                RoundRect(q, new Vector2(124f + lean, 150f + drop), new Vector2(11f, 8f), 3f),
                Arms(q, shoulderBack, shoulderFront, pose, 7f),
                Capsule(q, new Vector2(96f + lean, 160f + drop), head, 7f),
                Circle(q, head, 14f),
                // Jingasa: a flat, wide lacquered cone.
                Convex(q, new Vector2(60f + lean, 190f + drop), new Vector2(142f + lean, 190f + drop), new Vector2(101f + lean, 205f + drop)),
                RoundRect(q, new Vector2(101f + lean, 190f + drop), new Vector2(43f, 2.5f), 2.5f));

            // Yari: shaft through both hands, steel blade and a red tassel at the tip.
            Vector2 direction = (pose.WeaponTip - pose.BackHand).normalized;
            Vector2 butt = pose.BackHand - direction * 40f;
            Vector2 bladeBase = pose.WeaponTip - direction * 26f;

            Color c = Paint(Color.clear, Shaft, Capsule(p, butt, bladeBase, 3f));
            c = Paint(c, Rim, Body(p + new Vector2(1.6f, -1.6f)));
            c = Paint(c, Ink, Body(p));
            c = Paint(c, Lacquer, Mathf.Max(Torso(p), Min(
                Capsule(p, new Vector2(60f, 142f + drop), new Vector2(130f + lean, 142f + drop), 1.5f),
                Capsule(p, new Vector2(60f, 126f + drop), new Vector2(130f + lean, 126f + drop), 1.5f),
                Capsule(p, new Vector2(86f, 72f), new Vector2(87f, 100f), 1.2f),
                Capsule(p, new Vector2(106f, 72f), new Vector2(105f, 100f), 1.2f))));
            c = Paint(c, Shaft, Mathf.Max(Capsule(p, butt, bladeBase, 3f), -Arms(p, shoulderBack, shoulderFront, pose, 7f)));
            c = Paint(c, Steel, TaperedCapsule(p, bladeBase, pose.WeaponTip, 4.5f, 0.6f));
            c = Paint(c, Crest, Circle(p, bladeBase - direction * 3f, 4f));
            c = Paint(c, Crest, Circle(p, new Vector2(101f + lean, 197f + drop), 3.5f));
            return Eyes(c, p, new Vector2(107f + lean, 181f + drop), new Vector2(116f + lean, 181f + drop));
        }

        // ---------------------------------------------------------------- Swordsman

        public static readonly Design Swordsman = new()
        {
            Name = "Swordsman", Width = 256, Height = 256, FeetX = 96f, Draw = DrawSwordsman,
            Idle = new()
            {
                BackKnee = new(84f, 58f), BackFoot = new(76f, 8f), FrontKnee = new(112f, 58f), FrontFoot = new(120f, 8f),
                BackElbow = new(68f, 136f), BackHand = new(76f, 162f), FrontElbow = new(128f, 132f), FrontHand = new(138f, 120f),
                WeaponTip = new(48f, 234f),
            },
            Walk = new Pose[]
            {
                new()
                {
                    BackKnee = new(78f, 60f), BackFoot = new(60f, 24f), FrontKnee = new(120f, 62f), FrontFoot = new(132f, 12f),
                    BackElbow = new(68f, 136f), BackHand = new(76f, 162f), FrontElbow = new(128f, 132f), FrontHand = new(138f, 120f),
                    WeaponTip = new(48f, 234f), Lean = 3f,
                },
                new()
                {
                    BackKnee = new(92f, 64f), BackFoot = new(80f, 38f), FrontKnee = new(108f, 58f), FrontFoot = new(106f, 8f),
                    BackElbow = new(68f, 132f), BackHand = new(76f, 158f), FrontElbow = new(128f, 128f), FrontHand = new(138f, 116f),
                    WeaponTip = new(48f, 230f), Lean = 3f, Bob = 3f,
                },
                new()
                {
                    BackKnee = new(120f, 62f), BackFoot = new(132f, 12f), FrontKnee = new(78f, 60f), FrontFoot = new(60f, 24f),
                    BackElbow = new(68f, 136f), BackHand = new(76f, 162f), FrontElbow = new(128f, 132f), FrontHand = new(138f, 120f),
                    WeaponTip = new(48f, 234f), Lean = 3f,
                },
                new()
                {
                    BackKnee = new(108f, 58f), BackFoot = new(106f, 8f), FrontKnee = new(92f, 64f), FrontFoot = new(80f, 38f),
                    BackElbow = new(68f, 132f), BackHand = new(76f, 158f), FrontElbow = new(128f, 128f), FrontHand = new(138f, 116f),
                    WeaponTip = new(48f, 230f), Lean = 3f, Bob = 3f,
                },
            },
            WindUp = new()
            {
                BackKnee = new(80f, 58f), BackFoot = new(68f, 8f), FrontKnee = new(114f, 58f), FrontFoot = new(124f, 8f),
                BackElbow = new(84f, 186f), BackHand = new(102f, 212f), FrontElbow = new(126f, 136f), FrontHand = new(134f, 124f),
                WeaponTip = new(30f, 222f), Lean = -8f,
            },
            Strike = new()
            {
                BackKnee = new(78f, 54f), BackFoot = new(58f, 10f), FrontKnee = new(130f, 54f), FrontFoot = new(142f, 8f),
                BackElbow = new(122f, 152f), BackHand = new(152f, 140f), FrontElbow = new(118f, 124f), FrontHand = new(124f, 110f),
                WeaponTip = new(236f, 92f), Lean = 14f, Bob = 5f,
            },
        };

        private static Color DrawSwordsman(Vector2 p, Pose pose)
        {
            float lean = pose.Lean, drop = -pose.Bob;
            var hipBack = new Vector2(87f, 104f);
            var hipFront = new Vector2(105f, 104f);
            var shoulderBack = new Vector2(74f + lean, 158f + drop);
            var shoulderFront = new Vector2(118f + lean, 158f + drop);
            var head = new Vector2(100f + lean, 188f + drop);

            float Torso(Vector2 q) => Min(
                Convex(q, new Vector2(77f, 102f), new Vector2(115f, 102f), new Vector2(130f + lean, 168f + drop), new Vector2(62f + lean, 168f + drop)),
                Convex(q, new Vector2(69f, 72f), new Vector2(123f, 72f), new Vector2(117f, 106f), new Vector2(75f, 106f)));

            float Body(Vector2 q) => Min(
                Legs(q, hipBack, hipFront, pose, 11.5f, 7f),
                Torso(q),
                RoundRect(q, new Vector2(62f + lean, 156f + drop), new Vector2(14f, 12f), 3f),
                RoundRect(q, new Vector2(130f + lean, 156f + drop), new Vector2(14f, 12f), 3f),
                Arms(q, shoulderBack, shoulderFront, pose, 8f),
                Capsule(q, new Vector2(96f + lean, 166f + drop), head, 8f),
                Circle(q, head, 14.5f),
                // Kabuto: dome over a flared neck guard.
                Mathf.Max(Circle(q, new Vector2(100f + lean, 192f + drop), 17f), (188f + drop) - q.y),
                Convex(q, new Vector2(80f + lean, 178f + drop), new Vector2(120f + lean, 178f + drop), new Vector2(126f + lean, 189f + drop), new Vector2(74f + lean, 189f + drop)),
                // Katana grip (the blade is drawn in steel on top).
                Capsule(q, pose.BackHand - (pose.WeaponTip - pose.BackHand).normalized * 14f, pose.BackHand, 3.5f));

            Vector2 direction = (pose.WeaponTip - pose.BackHand).normalized;
            Color c = Paint(Color.clear, Rim, Body(p + new Vector2(1.6f, -1.6f)));
            c = Paint(c, Ink, Body(p));
            c = Paint(c, Lacquer, Mathf.Max(Torso(p), Min(
                Capsule(p, new Vector2(56f, 148f + drop), new Vector2(136f + lean, 148f + drop), 1.6f),
                Capsule(p, new Vector2(56f, 132f + drop), new Vector2(136f + lean, 132f + drop), 1.6f),
                Capsule(p, new Vector2(56f, 116f + drop), new Vector2(136f + lean, 116f + drop), 1.6f),
                Capsule(p, new Vector2(84f, 74f), new Vector2(85f, 104f), 1.3f),
                Capsule(p, new Vector2(96f, 74f), new Vector2(96f, 104f), 1.3f),
                Capsule(p, new Vector2(108f, 74f), new Vector2(107f, 104f), 1.3f))));
            // Kuwagata: golden horns rising from the helmet front.
            c = Paint(c, Gold, Min(
                TaperedCapsule(p, new Vector2(97f + lean, 204f + drop), new Vector2(80f + lean, 232f + drop), 3.5f, 1.4f),
                TaperedCapsule(p, new Vector2(80f + lean, 232f + drop), new Vector2(72f + lean, 238f + drop), 1.4f, 0.6f),
                TaperedCapsule(p, new Vector2(103f + lean, 204f + drop), new Vector2(122f + lean, 232f + drop), 3.5f, 1.4f),
                TaperedCapsule(p, new Vector2(122f + lean, 232f + drop), new Vector2(130f + lean, 238f + drop), 1.4f, 0.6f),
                Circle(p, new Vector2(100f + lean, 204f + drop), 4f)));
            c = Paint(c, Lacquer, RoundRect(p, new Vector2(111f + lean, 180f + drop), new Vector2(8f, 3.5f), 1.5f));
            c = Paint(c, Gold, Circle(p, pose.BackHand + direction * 6f, 5f));
            c = Paint(c, Steel, TaperedCapsule(p, pose.BackHand + direction * 9f, pose.WeaponTip, 3f, 1f));
            return Eyes(c, p, new Vector2(106f + lean, 189f + drop), new Vector2(115f + lean, 189f + drop));
        }

        // ---------------------------------------------------------------- Gunner

        public static readonly Design Gunner = new()
        {
            Name = "Gunner", Width = 256, Height = 176, FeetX = 88f, Draw = DrawGunner,
            Idle = new()
            {
                BackKnee = new(70f, 10f), BackFoot = new(36f, 10f), FrontKnee = new(118f, 62f), FrontFoot = new(122f, 8f),
                BackElbow = new(110f, 100f), BackHand = new(126f, 126f), FrontElbow = new(140f, 108f), FrontHand = new(156f, 130f),
                WeaponTip = new(234f, 138f),
            },
            Walk = new Pose[0],
            WindUp = new()
            {
                BackKnee = new(70f, 10f), BackFoot = new(36f, 10f), FrontKnee = new(118f, 62f), FrontFoot = new(122f, 8f),
                BackElbow = new(106f, 102f), BackHand = new(122f, 128f), FrontElbow = new(136f, 112f), FrontHand = new(152f, 134f),
                WeaponTip = new(228f, 150f), Lean = -4f,
            },
            Strike = new()
            {
                BackKnee = new(70f, 10f), BackFoot = new(36f, 10f), FrontKnee = new(118f, 62f), FrontFoot = new(122f, 8f),
                BackElbow = new(114f, 100f), BackHand = new(130f, 124f), FrontElbow = new(144f, 106f), FrontHand = new(160f, 128f),
                WeaponTip = new(240f, 136f), Lean = 5f, Puff = true,
            },
        };

        private static Color DrawGunner(Vector2 p, Pose pose)
        {
            float lean = pose.Lean;
            var hipBack = new Vector2(80f, 62f);
            var hipFront = new Vector2(94f, 62f);
            var shoulderBack = new Vector2(100f + lean, 108f);
            var shoulderFront = new Vector2(112f + lean, 110f);
            var head = new Vector2(122f + lean, 128f);

            float Body(Vector2 q) => Min(
                Legs(q, hipBack, hipFront, pose, 9f, 5f),
                // Torso leaning forward over the knee.
                Convex(q, new Vector2(72f, 56f), new Vector2(100f, 56f), new Vector2(124f + lean, 112f), new Vector2(92f + lean, 120f)),
                Arms(q, shoulderBack, shoulderFront, pose, 6f),
                Circle(q, head, 12.5f),
                // Hood with a tail of cloth flowing back.
                Circle(q, head + new Vector2(-2f, 3f), 15f),
                TaperedCapsule(q, head + new Vector2(-12f, 6f), head + new Vector2(-40f, -6f), 8f, 2f),
                // Quiver of darts on the back.
                Capsule(q, new Vector2(86f + lean, 98f), new Vector2(74f + lean, 124f), 5f));

            Vector2 mouth = head + new Vector2(8f, -4f);
            Vector2 direction = (pose.WeaponTip - mouth).normalized;

            Color c = Paint(Color.clear, Rim, Body(p + new Vector2(1.6f, -1.6f)));
            c = Paint(c, Ink, Body(p));
            c = Paint(c, Crest, Min(Circle(p, new Vector2(72f + lean, 128f), 2.6f), Circle(p, new Vector2(77f + lean, 130f), 2.6f)));
            c = Paint(c, Lacquer, RoundRect(p, head + new Vector2(7f, -6f), new Vector2(8f, 3.5f), 2f));
            c = Paint(c, Bamboo, Capsule(p, mouth, pose.WeaponTip, 2.8f));
            for (int i = 1; i <= 3; i++)
                c = Paint(c, Shaft, Capsule(p, mouth + direction * (28f * i), mouth + direction * (28f * i + 2f), 3.2f));
            c = Paint(c, Ink, Min(Circle(p, pose.BackHand, 5.5f), Circle(p, pose.FrontHand, 5.5f)));
            if (pose.Puff)
                c = Over(c, Color.white, 0.55f * Coverage(Min(Circle(p, pose.WeaponTip + new Vector2(8f, 0f), 6f), Circle(p, pose.WeaponTip + new Vector2(14f, 4f), 4f))));
            return Eyes(c, p, head + new Vector2(5f, 1f), head + new Vector2(12f, 1f));
        }

        // ---------------------------------------------------------------- shared parts

        private static float Legs(Vector2 q, Vector2 hipBack, Vector2 hipFront, Pose pose, float thigh, float foot)
        {
            float shin = thigh * 0.8f;
            return Min(
                TaperedCapsule(q, hipBack, pose.BackKnee, thigh, shin),
                TaperedCapsule(q, pose.BackKnee, pose.BackFoot, shin, foot),
                Capsule(q, pose.BackFoot, pose.BackFoot + new Vector2(11f, -1f), foot),
                TaperedCapsule(q, hipFront, pose.FrontKnee, thigh, shin),
                TaperedCapsule(q, pose.FrontKnee, pose.FrontFoot, shin, foot),
                Capsule(q, pose.FrontFoot, pose.FrontFoot + new Vector2(11f, -1f), foot));
        }

        private static float Arms(Vector2 q, Vector2 shoulderBack, Vector2 shoulderFront, Pose pose, float width)
        {
            return Min(
                TaperedCapsule(q, shoulderBack, pose.BackElbow, width, width * 0.85f),
                TaperedCapsule(q, pose.BackElbow, pose.BackHand, width * 0.85f, width * 0.7f),
                Circle(q, pose.BackHand, width * 0.8f),
                TaperedCapsule(q, shoulderFront, pose.FrontElbow, width, width * 0.85f),
                TaperedCapsule(q, pose.FrontElbow, pose.FrontHand, width * 0.85f, width * 0.7f),
                Circle(q, pose.FrontHand, width * 0.8f));
        }

        private static Color Eyes(Color c, Vector2 p, Vector2 left, Vector2 right)
        {
            float glow = Mathf.Min(Circle(p, left, 7f), Circle(p, right, 7f));
            c = Over(c, Eye, 0.3f * Mathf.Clamp01(-glow / 7f));
            return Paint(c, Eye, Mathf.Min(RoundRect(p, left, new Vector2(3.6f, 1.5f), 1.3f), RoundRect(p, right, new Vector2(3.6f, 1.5f), 1.3f)));
        }
    }
}
