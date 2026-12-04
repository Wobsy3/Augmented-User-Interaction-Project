// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using System.Reflection;
using UnityEngine;

namespace ARLingo
{
    /// <summary>
    /// Reads an Image Target's printed size (in metres) without depending on the exact
    /// Vuforia API name, which has changed between versions (GetSize(), Size, TargetSize).
    /// Also works out how many local units one metre is under that target, in case the
    /// target's transform is itself scaled to its width.
    /// </summary>
    public static class CardSize
    {
        public const float DefaultWidth = 0.10f;

        /// <summary>Card width/height in metres. Falls back to a 10 cm square card.</summary>
        public static Vector2 Get(GameObject target)
        {
            if (target != null)
            {
                foreach (Component c in target.GetComponents<Component>())
                {
                    if (c == null || c.GetType().Name != "ImageTargetBehaviour") continue;
                    if (TryRead(c, out Vector2 size)) return size;
                }
            }
            return new Vector2(DefaultWidth, DefaultWidth);
        }

        /// <summary>Multiply a size in metres by this to get local units under the target.</summary>
        public static float LocalPerMetre(GameObject target, Vector2 size)
        {
            float sx = Mathf.Abs(target.transform.lossyScale.x);
            // If Vuforia has scaled the transform to the card width, local units are already "cards".
            if (size.x > 0.0001f && Mathf.Abs(sx - size.x) < 0.0005f && Mathf.Abs(size.x - 1f) > 0.001f)
                return 1f / size.x;
            return 1f;
        }

        private static bool TryRead(Component c, out Vector2 size)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            System.Type t = c.GetType();

            foreach (string name in new[] { "Size", "TargetSize" })
            {
                PropertyInfo p = t.GetProperty(name, flags);
                if (p != null && Convert(p.GetValue(c), out size)) return true;
            }
            MethodInfo m = t.GetMethod("GetSize", flags, null, System.Type.EmptyTypes, null);
            if (m != null && Convert(m.Invoke(c, null), out size)) return true;

            size = default;
            return false;
        }

        private static bool Convert(object value, out Vector2 size)
        {
            switch (value)
            {
                case Vector2 v2 when v2.x > 0.0001f:
                    size = v2; return true;
                case Vector3 v3 when v3.x > 0.0001f:
                    size = new Vector2(v3.x, v3.z > 0.0001f ? v3.z : v3.y); return true;
                default:
                    size = default; return false;
            }
        }
    }
}
