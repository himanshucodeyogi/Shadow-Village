using UnityEngine;
using static Game.Editor.Builders.Sdf;

namespace Game.Editor.Builders
{
    /// <summary>
    /// The player ninja (PRD 4, Sec. 11): a slim ink silhouette with a wide straw hat, glowing
    /// eyes, a katana on the back and a red scarf, drawn per pose so the player can animate
    /// (idle, 4-frame run, jump, fall, dash). Design space is 192×240 px with the feet centred
    /// at x = 96, y = 0, facing right; sprites use 128 px per unit (1.5 × 1.875 units).
    /// </summary>
    internal static class NinjaArt
    {
        public const int Width = 192;
        public const int Height = 240;
        public const float PixelsPerUnit = 128f;

        private static readonly Color Ink = new(0.055f, 0.055f, 0.07f);
        private static readonly Color Rim = new(0.25f, 0.33f, 0.40f);
        private static readonly Color Scarf = new(0.80f, 0.09f, 0.11f);
        private static readonly Color ScarfShade = new(0.52f, 0.05f, 0.07f);
        private static readonly Color Eye = new(0.62f, 0.96f, 1f);
        private static readonly Color Scabbard = new(0.13f, 0.13f, 0.16f);
        private static readonly Color Guard = new(0.55f, 0.45f, 0.22f);
        private static readonly Color Blade = new(0.82f, 0.86f, 0.92f);

        private static readonly Vector2 HipBack = new(89f, 96f);
        private static readonly Vector2 HipFront = new(103f, 96f);

        /// <summary>Joint positions for one frame (design space, facing right).</summary>
        public struct Pose
        {
            public Vector2 BackKnee, BackFoot, FrontKnee, FrontFoot;
            public Vector2 BackElbow, BackHand, FrontElbow, FrontHand;
            /// <summary>Upper-body shift forward (running and dashing lean in).</summary>
            public float Lean;
            /// <summary>Upper-body drop, for the run cycle's bob.</summary>
            public float Bob;
            public Vector2 ScarfTail;
            public float ScarfWave;
            public bool SwordDrawn;
        }

        public static readonly Pose Idle = new()
        {
            BackKnee = new(86f, 52f), BackFoot = new(80f, 8f), FrontKnee = new(108f, 52f), FrontFoot = new(112f, 8f),
            BackElbow = new(74f, 122f), BackHand = new(72f, 98f), FrontElbow = new(120f, 124f), FrontHand = new(124f, 100f),
            ScarfTail = new(54f, 122f), ScarfWave = 3f,
        };

        public static readonly Pose[] Run =
        {
            new()
            {
                BackKnee = new(80f, 58f), BackFoot = new(56f, 26f), FrontKnee = new(122f, 60f), FrontFoot = new(138f, 14f),
                BackElbow = new(104f, 126f), BackHand = new(122f, 112f), FrontElbow = new(96f, 124f), FrontHand = new(78f, 108f),
                Lean = 7f, Bob = 0f, ScarfTail = new(24f, 156f), ScarfWave = 7f,
            },
            new()
            {
                BackKnee = new(94f, 64f), BackFoot = new(74f, 44f), FrontKnee = new(108f, 54f), FrontFoot = new(104f, 10f),
                BackElbow = new(96f, 124f), BackHand = new(108f, 104f), FrontElbow = new(104f, 124f), FrontHand = new(96f, 102f),
                Lean = 7f, Bob = 4f, ScarfTail = new(22f, 148f), ScarfWave = -7f,
            },
            new()
            {
                BackKnee = new(120f, 60f), BackFoot = new(136f, 14f), FrontKnee = new(80f, 58f), FrontFoot = new(56f, 26f),
                BackElbow = new(86f, 124f), BackHand = new(70f, 108f), FrontElbow = new(118f, 126f), FrontHand = new(134f, 112f),
                Lean = 7f, Bob = 0f, ScarfTail = new(24f, 160f), ScarfWave = 7f,
            },
            new()
            {
                BackKnee = new(108f, 54f), BackFoot = new(104f, 10f), FrontKnee = new(96f, 64f), FrontFoot = new(76f, 44f),
                BackElbow = new(90f, 124f), BackHand = new(82f, 102f), FrontElbow = new(110f, 124f), FrontHand = new(120f, 104f),
                Lean = 7f, Bob = 4f, ScarfTail = new(22f, 150f), ScarfWave = -7f,
            },
        };

        public static readonly Pose Jump = new()
        {
            BackKnee = new(84f, 76f), BackFoot = new(76f, 40f), FrontKnee = new(118f, 78f), FrontFoot = new(110f, 42f),
            BackElbow = new(70f, 160f), BackHand = new(62f, 182f), FrontElbow = new(126f, 150f), FrontHand = new(136f, 168f),
            Lean = 3f, ScarfTail = new(46f, 102f), ScarfWave = 5f,
        };

        public static readonly Pose Fall = new()
        {
            BackKnee = new(80f, 56f), BackFoot = new(68f, 18f), FrontKnee = new(114f, 54f), FrontFoot = new(122f, 14f),
            BackElbow = new(64f, 140f), BackHand = new(50f, 150f), FrontElbow = new(130f, 140f), FrontHand = new(146f, 150f),
            ScarfTail = new(40f, 196f), ScarfWave = 6f,
        };

        public static readonly Pose Dash = new()
        {
            BackKnee = new(72f, 66f), BackFoot = new(38f, 44f), FrontKnee = new(120f, 62f), FrontFoot = new(134f, 22f),
            BackElbow = new(86f, 120f), BackHand = new(72f, 104f), FrontElbow = new(140f, 136f), FrontHand = new(160f, 134f),
            Lean = 16f, Bob = 6f, ScarfTail = new(10f, 162f), ScarfWave = 4f, SwordDrawn = true,
        };

        /// <summary>Shader for one pose; <paramref name="scale"/> enlarges it (title art).</summary>
        public static System.Func<Vector2, Color> Shader(Pose pose, float scale = 1f)
        {
            return pixel => Draw(pixel / scale, pose);
        }

        private static Color Draw(Vector2 p, Pose pose)
        {
            float lean = pose.Lean;
            float drop = -pose.Bob;
            var neck = new Vector2(96f + lean, 160f + drop);
            var head = new Vector2(100f + lean, 178f + drop);
            var shoulderBack = new Vector2(80f + lean, 148f + drop);
            var shoulderFront = new Vector2(112f + lean, 148f + drop);

            // Katana on the back, behind the body: only the grip above the left shoulder and the
            // scabbard tip below the right hip show.
            var scabbardLow = new Vector2(126f + lean * 0.5f, 100f + drop);
            var scabbardHigh = new Vector2(64f + lean, 188f + drop);
            Vector2 alongScabbard = (scabbardHigh - scabbardLow).normalized;
            Color c = Paint(Color.clear, Scabbard, Capsule(p, scabbardLow, scabbardHigh, 4f));
            c = Paint(c, Guard, Capsule(p, scabbardHigh - alongScabbard * 2f, scabbardHigh + alongScabbard * 1f, 5.5f));
            if (!pose.SwordDrawn)
                c = Paint(c, Ink, Capsule(p, scabbardHigh + alongScabbard * 2f, scabbardHigh + alongScabbard * 22f, 3.6f));

            // A thin cool rim on the upper-left edges separates the black figure from dark ground.
            c = Paint(c, Rim, Body(p + new Vector2(1.6f, -1.6f), pose, neck, head, shoulderBack, shoulderFront));
            c = Paint(c, Ink, Body(p, pose, neck, head, shoulderBack, shoulderFront));

            if (pose.SwordDrawn)
            {
                Vector2 hilt = pose.FrontHand;
                c = Paint(c, Guard, Circle(p, hilt + new Vector2(3f, 0f), 4.5f));
                c = Paint(c, Blade, TaperedCapsule(p, hilt + new Vector2(6f, 0.5f), hilt + new Vector2(30f, 2f), 2.2f, 0.8f));
            }

            c = DrawScarf(c, p, pose, neck);

            // Glowing eyes under the hat brim, on the facing side.
            var eye1 = new Vector2(108f + lean, 177f + drop);
            var eye2 = new Vector2(118f + lean, 177f + drop);
            float glow = Mathf.Min(Circle(p, eye1, 7f), Circle(p, eye2, 7f));
            c = Over(c, Eye, 0.28f * Mathf.Clamp01(-glow / 7f));
            c = Paint(c, Eye, Mathf.Min(RoundRect(p, eye1, new Vector2(3.6f, 1.6f), 1.4f), RoundRect(p, eye2, new Vector2(3.6f, 1.6f), 1.4f)));
            return c;
        }

        private static float Body(Vector2 p, Pose pose, Vector2 neck, Vector2 head, Vector2 shoulderBack, Vector2 shoulderFront)
        {
            float lean = pose.Lean;
            float drop = -pose.Bob;

            float legs = Min(
                TaperedCapsule(p, HipBack, pose.BackKnee, 9f, 7f),
                TaperedCapsule(p, pose.BackKnee, pose.BackFoot, 7f, 5f),
                Capsule(p, pose.BackFoot, pose.BackFoot + new Vector2(9f, -1f), 4.5f),
                TaperedCapsule(p, HipFront, pose.FrontKnee, 9f, 7f),
                TaperedCapsule(p, pose.FrontKnee, pose.FrontFoot, 7f, 5f),
                Capsule(p, pose.FrontFoot, pose.FrontFoot + new Vector2(9f, -1f), 4.5f));

            float torso = Min(
                Convex(p, new Vector2(83f, 94f), new Vector2(109f, 94f), new Vector2(121f + lean, 154f + drop), new Vector2(71f + lean, 154f + drop)),
                Circle(p, shoulderBack, 9.5f),
                Circle(p, shoulderFront, 9.5f),
                RoundRect(p, new Vector2(96f, 100f), new Vector2(15f, 7f), 4f));

            float arms = Min(
                TaperedCapsule(p, shoulderBack, pose.BackElbow, 6.5f, 5.5f),
                TaperedCapsule(p, pose.BackElbow, pose.BackHand, 5.5f, 4.5f),
                Circle(p, pose.BackHand, 5.5f),
                TaperedCapsule(p, shoulderFront, pose.FrontElbow, 6.5f, 5.5f),
                TaperedCapsule(p, pose.FrontElbow, pose.FrontHand, 5.5f, 4.5f),
                Circle(p, pose.FrontHand, 5.5f));

            // Straw kasa: a wide, shallow cone over a thin brim.
            float hat = Min(
                Convex(p, new Vector2(50f + lean, 184f + drop), new Vector2(156f + lean, 184f + drop), new Vector2(104f + lean, 212f + drop)),
                RoundRect(p, new Vector2(103f + lean, 184f + drop), new Vector2(60f, 3f), 3f));

            float headAndNeck = Min(Capsule(p, neck, head, 7f), Circle(p, head, 14.5f));
            return Min(legs, torso, arms, hat, headAndNeck);
        }

        private static Color DrawScarf(Color c, Vector2 p, Pose pose, Vector2 neck)
        {
            const int segments = 9;
            Vector2 start = neck + new Vector2(-6f, -2f);
            Vector2 direction = pose.ScarfTail - start;
            Vector2 normal = new Vector2(-direction.y, direction.x).normalized;

            float shape = RoundRect(p, neck + new Vector2(0f, -4f), new Vector2(12f, 4.5f), 3f);
            Vector2 previous = start;
            for (int i = 1; i <= segments; i++)
            {
                float t = i / (float)segments;
                Vector2 point = start + direction * t + normal * (Mathf.Sin(t * Mathf.PI * 1.6f) * pose.ScarfWave * t);
                shape = Mathf.Min(shape, TaperedCapsule(p, previous, point, Mathf.Lerp(5.5f, 1.5f, t - 1f / segments), Mathf.Lerp(5.5f, 1.5f, t)));
                previous = point;
            }

            // Darker edge, lighter inside (the shape shrunk by 1.2 px).
            c = Paint(c, ScarfShade, shape);
            return Paint(c, Scarf, shape + 1.2f);
        }
    }
}
