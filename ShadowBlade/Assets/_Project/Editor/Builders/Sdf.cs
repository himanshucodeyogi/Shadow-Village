using UnityEngine;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Signed-distance drawing helpers for the procedural placeholder art. Distances are in
    /// pixels: negative inside a shape, positive outside; Coverage turns that into 1px anti-aliasing.
    /// </summary>
    internal static class Sdf
    {
        public static float Coverage(float distance) => Mathf.Clamp01(0.5f - distance);

        public static float Circle(Vector2 p, Vector2 center, float radius) => (p - center).magnitude - radius;

        public static float Ring(Vector2 p, Vector2 center, float radius, float halfWidth) => Mathf.Abs(Circle(p, center, radius)) - halfWidth;

        public static float RoundRect(Vector2 p, Vector2 center, Vector2 halfSize, float radius)
        {
            Vector2 d = p - center;
            Vector2 q = new Vector2(Mathf.Abs(d.x), Mathf.Abs(d.y)) - halfSize + Vector2.one * radius;
            return Vector2.Max(q, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        public static float Segment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude;
        }

        public static float Capsule(Vector2 p, Vector2 a, Vector2 b, float radius) => Segment(p, a, b) - radius;

        /// <summary>A capsule whose radius goes from <paramref name="radiusA"/> at a to <paramref name="radiusB"/> at b (leaves, streaks).</summary>
        public static float TaperedCapsule(Vector2 p, Vector2 a, Vector2 b, float radiusA, float radiusB)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - Mathf.Lerp(radiusA, radiusB, h);
        }

        /// <summary>Convex polygon with counter-clockwise points; exact inside, approximate outside.</summary>
        public static float Convex(Vector2 p, params Vector2[] points)
        {
            float distance = float.MinValue;
            for (int i = 0; i < points.Length; i++)
            {
                Vector2 a = points[i];
                Vector2 edge = points[(i + 1) % points.Length] - a;
                Vector2 outward = new Vector2(edge.y, -edge.x).normalized;
                distance = Mathf.Max(distance, Vector2.Dot(p - a, outward));
            }
            return distance;
        }

        public static float Min(params float[] values) => Mathf.Min(values);

        /// <summary>Paints <paramref name="color"/> (its alpha included) over <paramref name="destination"/> where the shape is.</summary>
        public static Color Paint(Color destination, Color color, float distance)
        {
            return Over(destination, color, Coverage(distance) * color.a);
        }

        public static Color Over(Color destination, Color source, float alpha)
        {
            float outAlpha = alpha + destination.a * (1f - alpha);
            if (outAlpha <= 0f)
                return Color.clear;
            Color rgb = (source * alpha + destination * destination.a * (1f - alpha)) / outAlpha;
            return new Color(rgb.r, rgb.g, rgb.b, outAlpha);
        }

        /// <summary>Removes the shape from the image (holes).</summary>
        public static Color Cut(Color destination, float distance)
        {
            destination.a *= 1f - Coverage(distance);
            return destination;
        }

        /// <summary>Moves p horizontally to the copy nearest <paramref name="centerX"/>, for textures that tile.</summary>
        public static Vector2 WrapNear(Vector2 p, float centerX, float width)
        {
            float dx = Mathf.Repeat(p.x - centerX + width * 0.5f, width) - width * 0.5f;
            return new Vector2(centerX + dx, p.y);
        }

        public static Vector2 Polar(Vector2 center, float radius, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
        }
    }
}
