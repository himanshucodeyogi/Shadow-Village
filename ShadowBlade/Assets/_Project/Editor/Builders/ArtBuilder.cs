using UnityEngine;
using static Game.Editor.Builders.Sdf;

namespace Game.Editor.Builders
{
    /// <summary>One enemy's poses.</summary>
    internal sealed class EnemySprites
    {
        public Sprite Idle, WindUp, Strike;
        public Sprite[] Walk;
    }

    /// <summary>All placeholder sprites, by role (PRD Sec. 11).</summary>
    internal sealed class Art
    {
        public Sprite Ninja, NinjaLog, Square;
        public Sprite[] NinjaRun;
        public Sprite NinjaJump, NinjaFall, NinjaDash, NinjaTitle;
        public EnemySprites Spearman, Swordsman, Gunner;
        public Sprite Shield, Alert;
        public Sprite Shuriken, Dart;
        public Sprite Spikes, SpikedBall, Spear;
        public Sprite Torch, Flame, Torii, Gate, SwitchTarget;
        public Sprite Coin, Gem, Scroll;
        public Sprite GrassTop, Bamboo, Mountains, Fog;
        public Sprite SoftDot, InkBlob, Spark, Sparkle;
        public Sprite UiPanel, UiButtonRed, UiButtonDark, Heart, Star, Lock, Pause, InkSplash, BrushStroke;
        public Sprite JoystickRing, SkillButton, IconJump, IconDash, IconShuriken, IconDisguise;
    }

    /// <summary>
    /// Draws the original placeholder art in the reference game's ink-silhouette style. Every
    /// sprite keeps the size and pivot (feet) the final art should use (PRD Sec. 11).
    /// </summary>
    internal static class ArtBuilder
    {
        private const float World = 64f;   // pixels per unit for world sprites
        private const float Ui = 100f;

        private static readonly Vector2 Center = new(0.5f, 0.5f);
        private static readonly Vector2 Feet = new(0.5f, 0f);

        private static readonly Color Ink = new(0.07f, 0.07f, 0.08f);
        private static readonly Color Ground = new(0.06f, 0.07f, 0.07f);
        private static readonly Color EnemyEye = new(1f, 0.25f, 0.15f);
        private static readonly Color Steel = new(0.74f, 0.77f, 0.82f);
        private static readonly Color Wood = new(0.30f, 0.20f, 0.12f);
        private static readonly Color DarkWood = new(0.18f, 0.12f, 0.08f);
        private static readonly Color Gold = new(1f, 0.79f, 0.24f);
        private static readonly Color Vermilion = new(0.72f, 0.11f, 0.07f);

        public static Art Build()
        {
            var art = new Art
            {
                // Made in M1.
                Square = SpriteFactory.Load("Square"),
                SkillButton = SpriteFactory.Load("SkillButton"),
                IconJump = SpriteFactory.Load("IconJump"),
                IconDash = SpriteFactory.Load("IconDash"),
                IconShuriken = SpriteFactory.Load("IconShuriken"),
                IconDisguise = SpriteFactory.Load("IconDisguise"),
            };

            BuildNinja(art);
            art.NinjaLog = SpriteFactory.Create("NinjaLog", 112, 56, World, Feet, DrawLog);
            art.Spearman = BuildEnemy(EnemyArt.Spearman);
            art.Swordsman = BuildEnemy(EnemyArt.Swordsman);
            art.Gunner = BuildEnemy(EnemyArt.Gunner);
            art.Shield = SpriteFactory.Create("Shield", 48, 80, World, Center, DrawShield);
            art.Alert = SpriteFactory.Create("Alert", 24, 56, World, Feet, DrawAlert);

            art.Shuriken = SpriteFactory.Create("ShurikenProjectile", 32, 32, World, Center, p => Paint(Color.clear, Steel, ShurikenShape(p, new Vector2(16f, 16f), 15f, 4.5f, 5f, 2f)));
            art.Dart = SpriteFactory.Create("Dart", 48, 8, World, Center, DrawDart);

            art.Spikes = SpriteFactory.Create("Spikes", 64, 40, World, Feet, DrawSpikes);
            art.SpikedBall = SpriteFactory.Create("SpikedBall", 96, 96, World, Center, DrawSpikedBall);
            art.Spear = SpriteFactory.Create("Spear", 16, 160, World, Feet, DrawSpear);

            art.Torch = SpriteFactory.Create("Torch", 32, 96, World, Feet, DrawTorch);
            art.Flame = SpriteFactory.Create("Flame", 32, 48, World, Feet, DrawFlame);
            art.Torii = SpriteFactory.Create("Torii", 224, 240, World, Feet, DrawTorii);
            art.Gate = SpriteFactory.Create("Gate", 48, 256, World, Feet, DrawGate);
            art.SwitchTarget = SpriteFactory.Create("SwitchTarget", 48, 48, World, Center, DrawSwitch);

            art.Coin = SpriteFactory.Create("Coin", 32, 32, World, Center, DrawCoin);
            art.Gem = SpriteFactory.Create("Gem", 32, 36, World, Center, DrawGem);
            art.Scroll = SpriteFactory.Create("Scroll", 48, 32, World, Center, DrawScroll);

            art.GrassTop = SpriteFactory.Create("GrassTop", 128, 32, World, Center, DrawGrass);
            art.Bamboo = SpriteFactory.Create("Bamboo", 1024, 768, World, Center, BambooShader());
            art.Mountains = SpriteFactory.Create("Mountains", 2048, 512, World, Center, DrawMountains);
            art.Fog = SpriteFactory.Create("Fog", 1024, 384, World, Center, FogShader());

            art.SoftDot = SpriteFactory.Create("FxSoftDot", 32, 32, World, Center, p => new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - (p - new Vector2(16f, 16f)).magnitude / 15f), 1.6f)));
            art.InkBlob = SpriteFactory.Create("FxInkBlob", 64, 64, World, Center, DrawInkBlob);
            art.Spark = SpriteFactory.Create("FxSpark", 64, 16, World, Center, p => Paint(Color.clear, Color.white, TaperedCapsule(p, new Vector2(6f, 8f), new Vector2(58f, 8f), 1f, 4.5f)));
            art.Sparkle = SpriteFactory.Create("FxSparkle", 32, 32, World, Center, DrawSparkle);

            art.UiPanel = SpriteFactory.Create("UiPanel", 128, 128, Ui, Center, DrawUiPanel, new Vector4(40f, 40f, 40f, 40f));
            art.UiButtonRed = SpriteFactory.Create("UiButtonRed", 128, 64, Ui, Center,
                p => DrawUiButton(p, new Color(0.74f, 0.15f, 0.1f), new Color(0.44f, 0.06f, 0.05f)), new Vector4(28f, 28f, 28f, 28f));
            art.UiButtonDark = SpriteFactory.Create("UiButtonDark", 128, 64, Ui, Center,
                p => DrawUiButton(p, new Color(0.26f, 0.25f, 0.27f), new Color(0.12f, 0.11f, 0.12f)), new Vector4(28f, 28f, 28f, 28f));
            art.Heart = SpriteFactory.Create("Heart", 64, 56, Ui, Center, DrawHeart);
            art.Star = SpriteFactory.Create("Star", 64, 64, Ui, Center, DrawStar);
            art.Lock = SpriteFactory.Create("Lock", 48, 56, Ui, Center, DrawLock);
            art.Pause = SpriteFactory.Create("PauseIcon", 96, 96, Ui, Center, DrawPause);
            art.JoystickRing = SpriteFactory.Create("JoystickRing", 256, 256, Ui, Center, DrawJoystickRing);
            art.InkSplash = SpriteFactory.Create("InkSplash", 512, 384, Ui, Center, InkSplashShader());
            art.BrushStroke = SpriteFactory.Create("BrushStroke", 1024, 160, Ui, Center, DrawBrushStroke);
            return art;
        }

        // ---------------------------------------------------------------- characters

        private static void BuildNinja(Art art)
        {
            Sprite Pose(string name, NinjaArt.Pose pose) =>
                SpriteFactory.Create(name, NinjaArt.Width, NinjaArt.Height, NinjaArt.PixelsPerUnit, Feet, NinjaArt.Shader(pose));

            art.Ninja = Pose("Ninja", NinjaArt.Idle);
            art.NinjaRun = new Sprite[NinjaArt.Run.Length];
            for (int i = 0; i < NinjaArt.Run.Length; i++)
                art.NinjaRun[i] = Pose($"NinjaRun{i + 1}", NinjaArt.Run[i]);
            art.NinjaJump = Pose("NinjaJump", NinjaArt.Jump);
            art.NinjaFall = Pose("NinjaFall", NinjaArt.Fall);
            art.NinjaDash = Pose("NinjaDash", NinjaArt.Dash);

            const float titleScale = 3f;
            art.NinjaTitle = SpriteFactory.Create("NinjaTitle", (int)(NinjaArt.Width * titleScale), (int)(NinjaArt.Height * titleScale),
                Ui, Feet, NinjaArt.Shader(NinjaArt.Idle, titleScale));
        }

        private static EnemySprites BuildEnemy(EnemyArt.Design design)
        {
            Sprite Pose(string suffix, EnemyArt.Pose pose) => SpriteFactory.Create($"{design.Name}{suffix}", design.Width, design.Height,
                EnemyArt.PixelsPerUnit, design.Pivot, p => design.Draw(p, pose));

            var sprites = new EnemySprites
            {
                Idle = Pose("", design.Idle),
                WindUp = Pose("WindUp", design.WindUp),
                Strike = Pose("Strike", design.Strike),
                Walk = new Sprite[design.Walk.Length],
            };
            for (int i = 0; i < design.Walk.Length; i++)
                sprites.Walk[i] = Pose($"Walk{i + 1}", design.Walk[i]);
            return sprites;
        }

        private static Color DrawLog(Vector2 p)
        {
            var bark = new Color(0.42f, 0.28f, 0.16f);
            var endWood = new Color(0.78f, 0.60f, 0.38f);
            var ring = new Color(0.55f, 0.38f, 0.22f);
            var dark = new Color(0.27f, 0.17f, 0.10f);

            Color c = Paint(Color.clear, bark, RoundRect(p, new Vector2(52f, 26f), new Vector2(46f, 22f), 20f));
            c = Paint(c, dark, Capsule(p, new Vector2(16f, 32f), new Vector2(78f, 32f), 1.5f));
            c = Paint(c, dark, Capsule(p, new Vector2(24f, 18f), new Vector2(68f, 18f), 1.2f));
            c = Paint(c, endWood, Circle(p, new Vector2(92f, 26f), 21f));
            c = Paint(c, ring, Ring(p, new Vector2(92f, 26f), 12f, 2f));
            return Paint(c, ring, Circle(p, new Vector2(92f, 26f), 3f));
        }



        private static Color DrawShield(Vector2 p)
        {
            var center = new Vector2(24f, 40f);
            Color c = Paint(Color.clear, new Color(0.24f, 0.13f, 0.08f), RoundRect(p, center, new Vector2(20f, 36f), 16f));
            c = Paint(c, new Color(0.62f, 0.10f, 0.08f), Mathf.Abs(RoundRect(p, center, new Vector2(20f, 36f), 16f)) - 2.5f);
            c = Paint(c, new Color(0.78f, 0.6f, 0.25f), Ring(p, center, 9f, 2f));
            return Paint(c, new Color(0.78f, 0.6f, 0.25f), Circle(p, center, 3f));
        }


        private static Color DrawAlert(Vector2 p)
        {
            var red = new Color(0.95f, 0.2f, 0.15f);
            Color c = Paint(Color.clear, Ink, Min(Capsule(p, new Vector2(12f, 24f), new Vector2(12f, 48f), 7f), Circle(p, new Vector2(12f, 9f), 7f)));
            return Paint(c, red, Min(Capsule(p, new Vector2(12f, 24f), new Vector2(12f, 48f), 4.5f), Circle(p, new Vector2(12f, 9f), 4.5f)));
        }

        // ---------------------------------------------------------------- projectiles and traps

        private static float ShurikenShape(Vector2 p, Vector2 center, float tipRadius, float baseRadius, float hubRadius, float holeRadius)
        {
            float shape = Circle(p, center, hubRadius);
            for (int k = 0; k < 4; k++)
            {
                float angle = 45f + 90f * k;
                shape = Mathf.Min(shape, Convex(p, Polar(center, baseRadius, angle - 90f), Polar(center, tipRadius, angle), Polar(center, baseRadius, angle + 90f)));
            }
            return Mathf.Max(shape, -Circle(p, center, holeRadius));
        }

        private static Color DrawDart(Vector2 p)
        {
            Color c = Paint(Color.clear, Wood, Capsule(p, new Vector2(4f, 4f), new Vector2(36f, 4f), 1.3f));
            c = Paint(c, Steel, Convex(p, new Vector2(36f, 1.5f), new Vector2(46f, 4f), new Vector2(36f, 6.5f)));
            return Paint(c, new Color(0.8f, 0.15f, 0.1f), Convex(p, new Vector2(2f, 1f), new Vector2(10f, 4f), new Vector2(2f, 7f)));
        }

        private static Color DrawSpikes(Vector2 p)
        {
            var spike = new Color(0.13f, 0.13f, 0.15f);
            var shine = new Color(0.5f, 0.52f, 0.56f, 0.8f);
            Color c = Color.clear;
            for (int i = 0; i < 4; i++)
            {
                float x = i * 16f;
                c = Paint(c, spike, Convex(p, new Vector2(x + 1f, 0f), new Vector2(x + 15f, 0f), new Vector2(x + 8f, 38f)));
                c = Paint(c, shine, Capsule(p, new Vector2(x + 8f, 34f), new Vector2(x + 10.5f, 10f), 0.8f));
            }
            return c;
        }

        private static Color DrawSpikedBall(Vector2 p)
        {
            var center = new Vector2(48f, 48f);
            var iron = new Color(0.12f, 0.12f, 0.13f);
            float shape = Circle(p, center, 26f);
            for (int k = 0; k < 8; k++)
            {
                float angle = 22.5f + 45f * k;
                shape = Mathf.Min(shape, Convex(p, Polar(center, 20f, angle - 18f), Polar(center, 46f, angle), Polar(center, 20f, angle + 18f)));
            }
            Color c = Paint(Color.clear, iron, shape);
            return Paint(c, new Color(1f, 1f, 1f, 0.15f), Circle(p, new Vector2(40f, 56f), 8f));
        }

        private static Color DrawSpear(Vector2 p)
        {
            Color c = Paint(Color.clear, Wood, Capsule(p, new Vector2(8f, 0f), new Vector2(8f, 128f), 2.4f));
            return Paint(c, Steel, Convex(p, new Vector2(2f, 126f), new Vector2(14f, 126f), new Vector2(8f, 158f)));
        }

        // ---------------------------------------------------------------- level objects

        private static Color DrawTorch(Vector2 p)
        {
            Color c = Paint(Color.clear, DarkWood, Capsule(p, new Vector2(16f, 2f), new Vector2(16f, 70f), 3.5f));
            return Paint(c, Ink, Convex(p, new Vector2(10f, 70f), new Vector2(22f, 70f), new Vector2(27f, 82f), new Vector2(5f, 82f)));
        }

        private static Color DrawFlame(Vector2 p)
        {
            float outer = Mathf.Min(Circle(p, new Vector2(16f, 13f), 11f), Convex(p, new Vector2(5f, 13f), new Vector2(27f, 13f), new Vector2(16f, 46f)));
            float inner = Mathf.Min(Circle(p, new Vector2(16f, 12f), 6f), Convex(p, new Vector2(10f, 12f), new Vector2(22f, 12f), new Vector2(16f, 32f)));
            Color c = Paint(Color.clear, new Color(0.25f, 0.6f, 1f), outer);
            return Paint(c, new Color(0.85f, 0.95f, 1f), inner);
        }

        private static Color DrawTorii(Vector2 p)
        {
            var beam = new Color(0.12f, 0.05f, 0.04f);
            Color c = Paint(Color.clear, Vermilion, RoundRect(p, new Vector2(52f, 100f), new Vector2(9f, 100f), 3f));
            c = Paint(c, Vermilion, RoundRect(p, new Vector2(172f, 100f), new Vector2(9f, 100f), 3f));
            c = Paint(c, Ink, RoundRect(p, new Vector2(52f, 6f), new Vector2(12f, 6f), 2f));
            c = Paint(c, Ink, RoundRect(p, new Vector2(172f, 6f), new Vector2(12f, 6f), 2f));
            c = Paint(c, Vermilion, RoundRect(p, new Vector2(112f, 166f), new Vector2(96f, 7f), 2f));
            c = Paint(c, Vermilion, RoundRect(p, new Vector2(112f, 184f), new Vector2(7f, 12f), 1f));
            c = Paint(c, Vermilion, RoundRect(p, new Vector2(112f, 200f), new Vector2(104f, 5f), 2f));
            return Paint(c, beam, Convex(p, new Vector2(0f, 204f), new Vector2(224f, 204f), new Vector2(216f, 222f), new Vector2(8f, 222f)));
        }

        private static Color DrawGate(Vector2 p)
        {
            Color c = Color.clear;
            foreach (float x in new[] { 10f, 24f, 38f })
                c = Paint(c, new Color(0.22f, 0.15f, 0.09f), RoundRect(p, new Vector2(x, 128f), new Vector2(5f, 126f), 3f));
            foreach (float y in new[] { 40f, 128f, 216f })
                c = Paint(c, DarkWood, RoundRect(p, new Vector2(24f, y), new Vector2(23f, 4f), 2f));
            return c;
        }

        private static Color DrawSwitch(Vector2 p)
        {
            var center = new Vector2(24f, 24f);
            Color c = Paint(Color.clear, new Color(0.55f, 0.40f, 0.15f), Circle(p, center, 22f));
            c = Paint(c, new Color(0.30f, 0.20f, 0.08f), Ring(p, center, 21f, 1.5f));
            c = Paint(c, new Color(0.75f, 0.12f, 0.10f), Circle(p, center, 10f));
            return Paint(c, new Color(0.95f, 0.90f, 0.80f), Circle(p, center, 4f));
        }

        // ---------------------------------------------------------------- collectibles

        private static Color DrawCoin(Vector2 p)
        {
            var center = new Vector2(16f, 16f);
            Color c = Paint(Color.clear, Gold, Circle(p, center, 14f));
            c = Paint(c, new Color(0.75f, 0.5f, 0.1f), Ring(p, center, 13f, 1.4f));
            c = Paint(c, new Color(1f, 1f, 1f, 0.6f), Capsule(p, new Vector2(9f, 20f), new Vector2(12f, 25f), 1.5f));
            return Cut(c, RoundRect(p, center, new Vector2(4f, 4f), 0.5f));
        }

        private static Color DrawGem(Vector2 p)
        {
            Color c = Paint(Color.clear, new Color(0.2f, 0.6f, 0.95f),
                Convex(p, new Vector2(16f, 1f), new Vector2(31f, 22f), new Vector2(25f, 35f), new Vector2(7f, 35f), new Vector2(1f, 22f)));
            c = Paint(c, new Color(0.55f, 0.88f, 1f), Convex(p, new Vector2(1f, 22f), new Vector2(31f, 22f), new Vector2(25f, 35f), new Vector2(7f, 35f)));
            c = Paint(c, new Color(0.75f, 0.95f, 1f, 0.6f), Capsule(p, new Vector2(16f, 2f), new Vector2(16f, 22f), 0.8f));
            return Paint(c, Color.white, Circle(p, new Vector2(10f, 28f), 2.5f));
        }

        private static Color DrawScroll(Vector2 p)
        {
            var paper = new Color(0.93f, 0.85f, 0.64f);
            var roll = new Color(0.82f, 0.70f, 0.50f);
            var tie = new Color(0.75f, 0.10f, 0.10f);
            Color c = Paint(Color.clear, paper, RoundRect(p, new Vector2(24f, 16f), new Vector2(15f, 10f), 3f));
            c = Paint(c, roll, Circle(p, new Vector2(8f, 16f), 9.5f));
            c = Paint(c, roll, Circle(p, new Vector2(40f, 16f), 9.5f));
            c = Paint(c, new Color(0.55f, 0.42f, 0.28f), Circle(p, new Vector2(8f, 16f), 3f));
            c = Paint(c, new Color(0.55f, 0.42f, 0.28f), Circle(p, new Vector2(40f, 16f), 3f));
            c = Paint(c, tie, RoundRect(p, new Vector2(18f, 16f), new Vector2(1.6f, 10.5f), 0.5f));
            return Paint(c, tie, RoundRect(p, new Vector2(30f, 16f), new Vector2(1.6f, 10.5f), 0.5f));
        }

        // ---------------------------------------------------------------- environment (tileable horizontally)

        private static Color DrawGrass(Vector2 p)
        {
            var random = new System.Random(11);
            float shape = p.y - 6f;
            for (int i = 0; i < 46; i++)
            {
                float x = (float)random.NextDouble() * 128f;
                float height = 8f + (float)random.NextDouble() * 22f;
                float lean = ((float)random.NextDouble() - 0.5f) * 10f;
                float width = 1.6f + (float)random.NextDouble() * 1.6f;
                Vector2 q = WrapNear(p, x, 128f);
                shape = Mathf.Min(shape, TaperedCapsule(q, new Vector2(x, 4f), new Vector2(x + lean, height), width, 0.4f));
            }
            return Paint(Color.clear, Ground, shape);
        }

        private struct Leaf
        {
            public Vector2 A, B;
            public float Width;
            public Rect Bounds;
        }

        private static System.Func<Vector2, Color> BambooShader()
        {
            const float width = 1024f;
            var random = new System.Random(5);
            int stalkCount = 16;
            var stalkX = new float[stalkCount];
            var stalkHalf = new float[stalkCount];
            var stalkShade = new float[stalkCount];
            var nodeSpacing = new float[stalkCount];
            var nodePhase = new float[stalkCount];
            for (int i = 0; i < stalkCount; i++)
            {
                stalkX[i] = (i + (float)random.NextDouble() * 0.8f) * width / stalkCount;
                stalkHalf[i] = 3.5f + (float)random.NextDouble() * 5f;
                stalkShade[i] = (float)random.NextDouble();
                nodeSpacing[i] = 60f + (float)random.NextDouble() * 50f;
                nodePhase[i] = (float)random.NextDouble() * 100f;
            }

            var leaves = new Leaf[70];
            for (int i = 0; i < leaves.Length; i++)
            {
                int stalk = random.Next(stalkCount);
                float y = 300f + (float)random.NextDouble() * 460f;
                float side = random.Next(2) == 0 ? -1f : 1f;
                float angle = (-20f - (float)random.NextDouble() * 45f) * Mathf.Deg2Rad;
                float length = 40f + (float)random.NextDouble() * 35f;
                var a = new Vector2(stalkX[stalk], y);
                var b = a + new Vector2(Mathf.Cos(angle) * side, Mathf.Sin(angle)) * length;
                float leafWidth = 4f + (float)random.NextDouble() * 3f;
                leaves[i] = new Leaf
                {
                    A = a,
                    B = b,
                    Width = leafWidth,
                    Bounds = Rect.MinMaxRect(Mathf.Min(a.x, b.x) - leafWidth, Mathf.Min(a.y, b.y) - leafWidth, Mathf.Max(a.x, b.x) + leafWidth, Mathf.Max(a.y, b.y) + leafWidth),
                };
            }

            var leafColor = new Color(0.10f, 0.21f, 0.15f);
            return p =>
            {
                Color c = Color.clear;
                for (int i = 0; i < stalkCount; i++)
                {
                    Vector2 q = WrapNear(p, stalkX[i], width);
                    bool node = Mathf.Repeat(p.y + nodePhase[i], nodeSpacing[i]) < 4f;
                    float half = stalkHalf[i] + (node ? 1.5f : 0f);
                    float d = Mathf.Abs(q.x - stalkX[i]) - half;
                    if (d > 1f)
                        continue;
                    float shade = 0.85f + stalkShade[i] * 0.3f;
                    var stalk = new Color(0.13f * shade, 0.26f * shade, 0.18f * shade);
                    if (node)
                        stalk *= 0.7f;
                    if (q.x < stalkX[i] - half * 0.3f)
                        stalk *= 1.15f;
                    stalk.a = 1f;
                    c = Paint(c, stalk, d);
                }
                foreach (Leaf leaf in leaves)
                {
                    Vector2 q = WrapNear(p, leaf.Bounds.center.x, width);
                    if (!leaf.Bounds.Contains(q))
                        continue;
                    c = Paint(c, leafColor, TaperedCapsule(q, leaf.A, leaf.B, leaf.Width, 0.5f));
                }
                return c;
            };
        }

        private static Color DrawMountains(Vector2 p)
        {
            const float w = 2048f;
            float t = 2f * Mathf.PI * p.x / w;
            float far = 300f + 70f * Mathf.Sin(2f * t + 0.3f) + 45f * Mathf.Sin(5f * t + 1.1f) + 20f * Mathf.Sin(11f * t + 2f) + 8f * Mathf.Sin(23f * t);
            float near = 190f + 80f * Mathf.Sin(3f * t + 2.2f) + 35f * Mathf.Sin(7f * t + 0.5f) + 12f * Mathf.Sin(17f * t + 1.4f);
            Color c = Paint(Color.clear, new Color(0.63f, 0.73f, 0.69f, 0.75f), p.y - far);
            return Paint(c, new Color(0.50f, 0.62f, 0.56f, 0.9f), p.y - near);
        }

        private static System.Func<Vector2, Color> FogShader()
        {
            const float w = 1024f;
            var random = new System.Random(3);
            var blobs = new Vector4[36];
            for (int i = 0; i < blobs.Length; i++)
                blobs[i] = new Vector4((float)random.NextDouble() * w, 60f + (float)random.NextDouble() * 260f,
                    80f + (float)random.NextDouble() * 140f, 30f + (float)random.NextDouble() * 40f);

            return p =>
            {
                float alpha = 0f;
                foreach (Vector4 blob in blobs)
                {
                    Vector2 q = WrapNear(p, blob.x, w);
                    float dx = (q.x - blob.x) / blob.z;
                    float dy = (q.y - blob.y) / blob.w;
                    float d = dx * dx + dy * dy;
                    if (d < 1f)
                        alpha += 0.16f * (1f - d) * (1f - d);
                }
                return new Color(1f, 1f, 1f, Mathf.Min(alpha, 0.6f));
            };
        }

        // ---------------------------------------------------------------- particle sprites

        private static Color DrawInkBlob(Vector2 p)
        {
            var center = new Vector2(32f, 32f);
            Vector2 d = p - center;
            float angle = Mathf.Atan2(d.y, d.x);
            float radius = 22f + 3.5f * Mathf.Sin(3f * angle + 0.4f) + 2.5f * Mathf.Sin(5f * angle + 1.3f) + 1.6f * Mathf.Sin(9f * angle + 2.1f);
            float shape = Min(d.magnitude - radius, Circle(p, new Vector2(54f, 52f), 4f), Circle(p, new Vector2(9f, 13f), 3f), Circle(p, new Vector2(55f, 11f), 2.5f));
            return Paint(Color.clear, Color.white, shape);
        }

        private static Color DrawSparkle(Vector2 p)
        {
            float vertical = Convex(p, new Vector2(16f, 1f), new Vector2(19f, 16f), new Vector2(16f, 31f), new Vector2(13f, 16f));
            float horizontal = Convex(p, new Vector2(1f, 16f), new Vector2(16f, 13f), new Vector2(31f, 16f), new Vector2(16f, 19f));
            return Paint(Color.clear, Color.white, Min(vertical, horizontal, Circle(p, new Vector2(16f, 16f), 3f)));
        }

        // ---------------------------------------------------------------- UI

        private static Color DrawUiPanel(Vector2 p)
        {
            var center = new Vector2(64f, 64f);
            float outer = RoundRect(p, center, new Vector2(62f, 62f), 24f);
            Color c = Paint(Color.clear, new Color(0.05f, 0.04f, 0.04f, 0.96f), outer);
            c = Paint(c, new Color(0.11f, 0.09f, 0.09f, 0.96f), RoundRect(p, center, new Vector2(58f, 58f), 21f));
            return Paint(c, new Color(0.82f, 0.62f, 0.30f), Mathf.Abs(RoundRect(p, center, new Vector2(53f, 53f), 17f)) - 1.5f);
        }

        private static Color DrawUiButton(Vector2 p, Color top, Color bottom)
        {
            var center = new Vector2(64f, 32f);
            Color fill = Color.Lerp(bottom, top, p.y / 64f);
            Color c = Paint(Color.clear, new Color(0.05f, 0.04f, 0.04f), RoundRect(p, center, new Vector2(62f, 30f), 18f));
            c = Paint(c, fill, RoundRect(p, center, new Vector2(59f, 27f), 16f));
            return Paint(c, new Color(0.85f, 0.66f, 0.32f), Mathf.Abs(RoundRect(p, center, new Vector2(55f, 23f), 13f)) - 1.2f);
        }

        private static Color DrawHeart(Vector2 p)
        {
            float shape = Min(Circle(p, new Vector2(20f, 36f), 16f), Circle(p, new Vector2(44f, 36f), 16f),
                Convex(p, new Vector2(6f, 32f), new Vector2(32f, 4f), new Vector2(58f, 32f)));
            Color c = Paint(Color.clear, new Color(0.05f, 0.03f, 0.03f), shape - 2f);
            c = Paint(c, new Color(0.88f, 0.12f, 0.16f), shape);
            return Paint(c, new Color(1f, 1f, 1f, 0.5f), Circle(p, new Vector2(19f, 41f), 5f));
        }

        private static Color DrawStar(Vector2 p)
        {
            var center = new Vector2(32f, 31f);
            var inner = new Vector2[5];
            for (int k = 0; k < 5; k++)
                inner[k] = Polar(center, 12f, 90f + 36f + 72f * k);
            float shape = Convex(p, inner);
            for (int k = 0; k < 5; k++)
            {
                float angle = 90f + 72f * k;
                shape = Mathf.Min(shape, Convex(p, Polar(center, 12f, angle - 36f), Polar(center, 30f, angle), Polar(center, 12f, angle + 36f)));
            }
            Color c = Paint(Color.clear, new Color(0.35f, 0.22f, 0.05f), shape - 2f);
            return Paint(c, Gold, shape);
        }

        private static Color DrawLock(Vector2 p)
        {
            var grey = new Color(0.75f, 0.75f, 0.78f);
            float shackle = Mathf.Max(Ring(p, new Vector2(24f, 34f), 11f, 3.5f), 30f - p.y);
            Color c = Paint(Color.clear, grey, Min(shackle, RoundRect(p, new Vector2(24f, 18f), new Vector2(17f, 15f), 4f)));
            return Paint(c, new Color(0.15f, 0.15f, 0.17f), Min(Circle(p, new Vector2(24f, 21f), 3.5f), Capsule(p, new Vector2(24f, 21f), new Vector2(24f, 12f), 1.6f)));
        }

        private static Color DrawPause(Vector2 p)
        {
            var center = new Vector2(48f, 48f);
            Color c = Paint(Color.clear, new Color(0f, 0f, 0f, 0.55f), Circle(p, center, 44f));
            c = Paint(c, new Color(0.85f, 0.62f, 0.3f, 0.9f), Ring(p, center, 42f, 1.5f));
            return Paint(c, Color.white, Min(RoundRect(p, new Vector2(37f, 48f), new Vector2(6f, 20f), 2.5f), RoundRect(p, new Vector2(59f, 48f), new Vector2(6f, 20f), 2.5f)));
        }

        // Silver ring with left / right chevrons (movement is horizontal), in the touch buttons' style.
        private static Color DrawJoystickRing(Vector2 p)
        {
            var center = new Vector2(128f, 128f);
            var silver = new Color(0.86f, 0.88f, 0.92f);
            Color c = Paint(Color.clear, new Color(0f, 0f, 0f, 0.28f), Circle(p, center, 112f));
            c = Paint(c, new Color(0f, 0f, 0f, 0.45f), Ring(p, center, 112f, 7f));
            c = Paint(c, silver, Ring(p, center, 111f, 4f));
            c = Paint(c, new Color(1f, 1f, 1f, 0.35f), Ring(p, center, 96f, 1.2f));
            float chevrons = Min(
                Convex(p, new Vector2(18f, 128f), new Vector2(40f, 110f), new Vector2(40f, 146f)),
                Convex(p, new Vector2(238f, 128f), new Vector2(216f, 146f), new Vector2(216f, 110f)),
                Circle(p, new Vector2(128f, 236f), 5f),
                Circle(p, new Vector2(128f, 20f), 5f));
            return Paint(c, silver, chevrons);
        }

        private static System.Func<Vector2, Color> InkSplashShader()
        {
            var center = new Vector2(256f, 192f);
            var random = new System.Random(21);
            var drops = new Vector3[44];
            for (int i = 0; i < drops.Length; i++)
            {
                float angle = (float)random.NextDouble() * 360f;
                float distance = 130f + (float)random.NextDouble() * 100f;
                Vector2 at = Polar(center, distance, angle);
                drops[i] = new Vector3(at.x, at.y, 3f + (float)random.NextDouble() * 11f);
            }
            var streaks = new Vector4[7];
            for (int i = 0; i < streaks.Length; i++)
            {
                Vector2 end = Polar(center, 170f + (float)random.NextDouble() * 60f, (float)random.NextDouble() * 360f);
                streaks[i] = new Vector4(end.x, end.y, 0f, 0f);
            }

            return p =>
            {
                Vector2 d = p - center;
                float angle = Mathf.Atan2(d.y, d.x);
                float radius = 120f + 25f * Mathf.Sin(3f * angle) + 18f * Mathf.Sin(7f * angle + 1f) + 12f * Mathf.Sin(13f * angle + 2f);
                float shape = d.magnitude - radius;
                foreach (Vector3 drop in drops)
                    shape = Mathf.Min(shape, Circle(p, drop, drop.z));
                foreach (Vector4 streak in streaks)
                    shape = Mathf.Min(shape, TaperedCapsule(p, center, streak, 14f, 2f));
                return Paint(Color.clear, Color.white, shape);
            };
        }

        private static Color DrawBrushStroke(Vector2 p)
        {
            float stroke = TaperedCapsule(p, new Vector2(40f, 80f), new Vector2(985f, 92f), 34f, 9f);
            float dryBrush = 0.78f + 0.22f * Mathf.Sin(p.y * 1.7f + p.x * 0.015f) * Mathf.Sin(p.y * 0.6f);
            return new Color(1f, 1f, 1f, Coverage(stroke) * dryBrush);
        }
    }
}
