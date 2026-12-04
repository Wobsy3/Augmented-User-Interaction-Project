// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using UnityEditor;
using UnityEngine;

namespace ARLingo.EditorTools
{
    /// <summary>
    /// The 30 placeholder models, built from Unity primitives. Each model sits on the card at y = 0,
    /// is roughly 1 unit across, and is scaled to the card by "3 Setup Selected Target".
    /// Reminder: Unity cylinders are 2 units tall, so a cylinder's scale.y is HALF its height.
    /// </summary>
    public static partial class ARLingoEditorTools
    {
        private const PrimitiveType Cube = PrimitiveType.Cube;
        private const PrimitiveType Cyl = PrimitiveType.Cylinder;
        private const PrimitiveType Sph = PrimitiveType.Sphere;
        private const PrimitiveType Cap = PrimitiveType.Capsule;

        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        [MenuItem("ARLingo/1 Build Placeholder Models")]
        public static void BuildModels()
        {
            EnsureFolder(Root, "Prefabs");
            EnsureFolder(Root, "Materials");

            // ---------------- materials (textured ones get their maps from "4 Apply Textures")
            Material ceramic = Mat("Mug_Ceramic", new Color(0.86f, 0.30f, 0.25f));
            Material coffee  = Mat("Mug_Coffee",  new Color(0.25f, 0.14f, 0.08f));
            Material cover   = Mat("Book_Cover",  new Color(0.16f, 0.40f, 0.75f));
            Material pages   = Mat("Book_Pages",  new Color(0.96f, 0.94f, 0.88f));
            Material chairWood = Mat("Chair_Wood", new Color(0.60f, 0.38f, 0.20f));
            Material cushion = Mat("Chair_Cushion", new Color(0.55f, 0.27f, 0.62f));
            Material metal   = Mat("Lamp_Metal",  new Color(0.20f, 0.20f, 0.22f));
            Material shade   = Mat("Lamp_Shade",  new Color(0.95f, 0.78f, 0.25f));
            Material bulb    = Mat("Lamp_Bulb",   new Color(1.0f, 0.95f, 0.6f), true);
            Material silver  = Mat("Laptop_Body", new Color(0.72f, 0.74f, 0.78f));
            Material keys    = Mat("Laptop_Keys", new Color(0.20f, 0.20f, 0.22f));
            Material screen  = Mat("Laptop_Screen", new Color(0.15f, 0.55f, 0.85f), true);

            Material wood    = Mat("Wood", new Color(0.60f, 0.38f, 0.20f));
            Material steel   = Mat("Steel", new Color(0.80f, 0.82f, 0.85f));
            Material brass   = Mat("Brass", new Color(0.87f, 0.70f, 0.35f));
            Material darkMetal = Mat("Dark_Metal", new Color(0.18f, 0.18f, 0.20f));
            Material sofaFabric = Mat("Sofa_Fabric", new Color(0.25f, 0.59f, 0.59f));
            Material sheet   = Mat("Bed_Sheet", Color.white);
            Material blanket = Mat("Bed_Blanket", new Color(0.27f, 0.43f, 0.78f));
            Material towel   = Mat("Towel_Cotton", new Color(0.94f, 0.47f, 0.39f));
            Material bagFabric = Mat("Backpack_Fabric", new Color(0.82f, 0.24f, 0.20f));
            Material felt    = Mat("Hat_Felt", new Color(0.47f, 0.31f, 0.20f));

            Material white   = Plain("White_Gloss", new Color(0.97f, 0.97f, 0.95f), 0.85f);
            Material black   = Plain("Black_Plastic", new Color(0.08f, 0.08f, 0.09f), 0.6f);
            Material glass   = Glass("Glass_Clear", new Color(0.85f, 0.95f, 1.0f, 0.28f));
            Material water   = Glass("Water", new Color(0.45f, 0.75f, 0.95f, 0.45f));
            Material greenGlass = Glass("Glass_Green", new Color(0.20f, 0.60f, 0.30f, 0.55f));
            Material red     = Plain("Red_Gloss", new Color(0.82f, 0.10f, 0.12f), 0.75f);
            Material leaf    = Plain("Leaf_Green", new Color(0.24f, 0.62f, 0.22f), 0.45f);
            Material stem    = Plain("Stem_Brown", new Color(0.36f, 0.23f, 0.12f), 0.2f);
            Material banana  = Plain("Banana_Yellow", new Color(0.98f, 0.85f, 0.25f), 0.35f);
            Material orange  = Plain("Orange_Peel", new Color(0.98f, 0.55f, 0.08f), 0.45f);
            Material terracotta = Plain("Terracotta", new Color(0.78f, 0.42f, 0.28f), 0.15f);
            Material soil    = Plain("Soil", new Color(0.22f, 0.15f, 0.10f), 0.05f);
            Material wax     = Plain("Candle_Wax", new Color(0.98f, 0.94f, 0.84f), 0.35f);
            Material flame   = Mat("Flame", new Color(1.0f, 0.62f, 0.15f), true);
            Material label   = Plain("Label_Cream", new Color(0.96f, 0.91f, 0.78f), 0.2f);
            Material blue    = Plain("Blue_Plastic", new Color(0.12f, 0.32f, 0.78f), 0.7f);
            Material navy    = Plain("Navy_Plastic", new Color(0.07f, 0.14f, 0.38f), 0.7f);
            Material yellow  = Plain("Pencil_Yellow", new Color(0.99f, 0.78f, 0.10f), 0.55f);
            Material rawWood = Plain("Raw_Wood", new Color(0.93f, 0.80f, 0.62f), 0.1f);
            Material graphite = Plain("Graphite", new Color(0.15f, 0.15f, 0.16f), 0.5f);
            Material pink    = Plain("Eraser_Pink", new Color(0.97f, 0.55f, 0.62f), 0.1f);
            Material leather = Plain("Leather_Brown", new Color(0.45f, 0.24f, 0.12f), 0.55f);
            Material canopy  = Plain("Umbrella_Canopy", new Color(0.20f, 0.45f, 0.85f), 0.5f);

            // ---------------- the original five
            Save(Build("Model_mug", r =>
            {
                Prim(Cyl, "Body", r, V(0, 0.25f, 0), V(0.40f, 0.25f, 0.40f), ceramic);
                Prim(Cyl, "Coffee", r, V(0, 0.503f, 0), V(0.34f, 0.005f, 0.34f), coffee);
                Prim(Cube, "HandleTop", r, V(0.28f, 0.38f, 0), V(0.14f, 0.05f, 0.06f), ceramic);
                Prim(Cube, "HandleSide", r, V(0.34f, 0.27f, 0), V(0.05f, 0.24f, 0.06f), ceramic);
                Prim(Cube, "HandleBottom", r, V(0.28f, 0.16f, 0), V(0.14f, 0.05f, 0.06f), ceramic);
            }), "Model_mug");

            Save(Build("Model_book", r =>
            {
                Prim(Cube, "Pages", r, V(0.01f, 0.12f, 0), V(0.58f, 0.16f, 0.82f), pages);
                Prim(Cube, "CoverTop", r, V(0, 0.215f, 0), V(0.62f, 0.03f, 0.86f), cover);
                Prim(Cube, "CoverBottom", r, V(0, 0.025f, 0), V(0.62f, 0.03f, 0.86f), cover);
                Prim(Cube, "Spine", r, V(-0.30f, 0.12f, 0), V(0.04f, 0.22f, 0.86f), cover);
            }), "Model_book");

            Save(Build("Model_chair", r =>
            {
                Prim(Cube, "Seat", r, V(0, 0.34f, 0), V(0.50f, 0.05f, 0.50f), chairWood);
                Prim(Cube, "Cushion", r, V(0, 0.38f, 0), V(0.44f, 0.04f, 0.44f), cushion);
                foreach (float x in new[] { -0.21f, 0.21f })
                    foreach (float z in new[] { -0.21f, 0.21f })
                        Prim(Cube, "Leg", r, V(x, 0.155f, z), V(0.05f, 0.31f, 0.05f), chairWood);
                Prim(Cube, "Backrest", r, V(0, 0.68f, -0.23f), V(0.50f, 0.50f, 0.04f), chairWood);
            }), "Model_chair");

            Save(Build("Model_lamp", r =>
            {
                Prim(Cyl, "Base", r, V(0, 0.02f, 0), V(0.34f, 0.02f, 0.34f), metal);
                Prim(Cyl, "Stem", r, V(0, 0.30f, 0), V(0.04f, 0.28f, 0.04f), metal);
                Prim(Cyl, "Shade", r, V(0, 0.66f, 0), V(0.40f, 0.12f, 0.40f), shade);
                Prim(Sph, "Bulb", r, V(0, 0.50f, 0), V(0.14f, 0.14f, 0.14f), bulb);
            }), "Model_lamp");

            Save(Build("Model_laptop", r =>
            {
                Prim(Cube, "Base", r, V(0, 0.03f, 0), V(0.78f, 0.05f, 0.54f), silver);
                Prim(Cube, "Keys", r, V(0, 0.06f, 0.04f), V(0.64f, 0.01f, 0.30f), keys);
                Prim(Cube, "Lid", r, V(0, 0.30f, -0.26f), V(0.78f, 0.52f, 0.03f), silver).localRotation = Quaternion.Euler(-12f, 0, 0);
                Prim(Cube, "Screen", r, V(0, 0.30f, -0.238f), V(0.70f, 0.45f, 0.01f), screen).localRotation = Quaternion.Euler(-12f, 0, 0);
            }), "Model_laptop");

            // ---------------- kitchen
            Save(Build("Model_glass", r =>
            {
                Prim(Cyl, "Glass", r, V(0, 0.32f, 0), V(0.34f, 0.32f, 0.34f), glass);
                Prim(Cyl, "Water", r, V(0, 0.20f, 0), V(0.31f, 0.19f, 0.31f), water);
                Prim(Cyl, "Base", r, V(0, 0.015f, 0), V(0.34f, 0.015f, 0.34f), glass);
            }), "Model_glass");

            Save(Build("Model_plate", r =>
            {
                Prim(Cyl, "Plate", r, V(0, 0.03f, 0), V(0.95f, 0.03f, 0.95f), white);
                Prim(Cyl, "Well", r, V(0, 0.045f, 0), V(0.62f, 0.02f, 0.62f), label);
                Prim(Cyl, "Rim", r, V(0, 0.062f, 0), V(0.96f, 0.004f, 0.96f), cover);
            }), "Model_plate");

            Save(Build("Model_spoon", r =>
            {
                Prim(Cube, "Handle", r, V(0.20f, 0.03f, 0), V(0.62f, 0.03f, 0.08f), steel);
                Prim(Sph, "Bowl", r, V(-0.24f, 0.05f, 0), V(0.32f, 0.08f, 0.24f), steel);
            }), "Model_spoon");

            Save(Build("Model_fork", r =>
            {
                Prim(Cube, "Handle", r, V(0.22f, 0.03f, 0), V(0.58f, 0.03f, 0.08f), steel);
                Prim(Cube, "Neck", r, V(-0.12f, 0.03f, 0), V(0.14f, 0.03f, 0.18f), steel);
                for (int i = 0; i < 4; i++)
                    Prim(Cube, "Tine", r, V(-0.30f, 0.03f, -0.066f + i * 0.044f), V(0.24f, 0.025f, 0.022f), steel);
            }), "Model_fork");

            Save(Build("Model_knife", r =>
            {
                Prim(Cube, "Handle", r, V(0.26f, 0.045f, 0), V(0.38f, 0.08f, 0.10f), black);
                Prim(Cube, "Blade", r, V(-0.18f, 0.035f, 0.01f), V(0.52f, 0.02f, 0.13f), steel);
                Prim(Cube, "Tip", r, V(-0.46f, 0.035f, 0.03f), V(0.10f, 0.02f, 0.08f), steel).localRotation = Quaternion.Euler(0, 25f, 0);
            }), "Model_knife");

            Save(Build("Model_bottle", r =>
            {
                Prim(Cyl, "Body", r, V(0, 0.34f, 0), V(0.32f, 0.34f, 0.32f), greenGlass);
                Prim(Cyl, "Label", r, V(0, 0.34f, 0), V(0.325f, 0.12f, 0.325f), label);
                Prim(Sph, "Shoulder", r, V(0, 0.68f, 0), V(0.32f, 0.20f, 0.32f), greenGlass);
                Prim(Cyl, "Neck", r, V(0, 0.84f, 0), V(0.12f, 0.12f, 0.12f), greenGlass);
                Prim(Cyl, "Cap", r, V(0, 0.97f, 0), V(0.14f, 0.03f, 0.14f), red);
            }), "Model_bottle");

            // ---------------- food
            Save(Build("Model_apple", r =>
            {
                Prim(Sph, "Apple", r, V(0, 0.30f, 0), V(0.60f, 0.56f, 0.60f), red);
                Prim(Cyl, "Stem", r, V(0, 0.62f, 0), V(0.03f, 0.07f, 0.03f), stem).localRotation = Quaternion.Euler(0, 0, 10f);
                Prim(Sph, "Leaf", r, V(0.09f, 0.65f, 0), V(0.18f, 0.03f, 0.09f), leaf).localRotation = Quaternion.Euler(0, 0, -25f);
            }), "Model_apple");

            Save(Build("Model_banana", r =>
            {
                const int n = 9;
                for (int i = 0; i < n; i++)
                {
                    float t = Mathf.Lerp(-0.75f, 0.75f, i / (float)(n - 1));          // along an arc
                    Vector3 p = V(Mathf.Sin(t) * 0.55f, 0.62f - Mathf.Cos(t) * 0.55f + 0.06f, 0);
                    float thick = 0.18f - Mathf.Abs(t) * 0.07f;
                    Prim(Sph, "Segment", r, p, V(0.20f, thick, thick), banana).localRotation = Quaternion.Euler(0, 0, t * Mathf.Rad2Deg);
                }
                Prim(Sph, "TipA", r, V(Mathf.Sin(-0.8f) * 0.55f, 0.62f - Mathf.Cos(0.8f) * 0.55f + 0.06f, 0), V(0.05f, 0.05f, 0.05f), stem);
                Prim(Cyl, "StemEnd", r, V(Mathf.Sin(0.82f) * 0.57f, 0.62f - Mathf.Cos(0.82f) * 0.57f + 0.08f, 0), V(0.05f, 0.05f, 0.05f), stem)
                    .localRotation = Quaternion.Euler(0, 0, 45f);
            }), "Model_banana");

            Save(Build("Model_lemon", r =>
            {
                Prim(Sph, "Orange", r, V(0, 0.29f, 0), V(0.60f, 0.57f, 0.60f), orange);
                Prim(Sph, "Navel", r, V(0, 0.575f, 0), V(0.07f, 0.02f, 0.07f), leaf);
                Prim(Sph, "Leaf", r, V(0.08f, 0.59f, 0), V(0.16f, 0.025f, 0.08f), leaf).localRotation = Quaternion.Euler(0, 30f, -15f);
            }), "Model_lemon");

            // ---------------- home
            Save(Build("Model_table", r =>
            {
                Prim(Cube, "Top", r, V(0, 0.60f, 0), V(1.0f, 0.06f, 0.70f), wood);
                foreach (float x in new[] { -0.43f, 0.43f })
                    foreach (float z in new[] { -0.28f, 0.28f })
                        Prim(Cube, "Leg", r, V(x, 0.285f, z), V(0.07f, 0.57f, 0.07f), wood);
            }), "Model_table");

            Save(Build("Model_sofa", r =>
            {
                Prim(Cube, "Base", r, V(0, 0.18f, 0), V(1.10f, 0.22f, 0.52f), sofaFabric);
                foreach (float x in new[] { -0.26f, 0.26f })
                    Prim(Cube, "Cushion", r, V(x, 0.33f, 0.04f), V(0.50f, 0.10f, 0.44f), sofaFabric);
                Prim(Cube, "Back", r, V(0, 0.48f, -0.21f), V(1.10f, 0.46f, 0.12f), sofaFabric);
                foreach (float x in new[] { -0.60f, 0.60f })
                    Prim(Cube, "Arm", r, V(x, 0.32f, 0), V(0.12f, 0.36f, 0.52f), sofaFabric);
                foreach (float x in new[] { -0.55f, 0.55f })
                    foreach (float z in new[] { -0.2f, 0.2f })
                        Prim(Cube, "Foot", r, V(x, 0.03f, z), V(0.06f, 0.06f, 0.06f), wood);
            }), "Model_sofa");

            Save(Build("Model_bed", r =>
            {
                Prim(Cube, "Frame", r, V(0, 0.14f, 0), V(0.76f, 0.14f, 1.02f), wood);
                Prim(Cube, "Mattress", r, V(0, 0.27f, 0.01f), V(0.70f, 0.12f, 0.96f), sheet);
                Prim(Cube, "Blanket", r, V(0, 0.34f, 0.14f), V(0.73f, 0.04f, 0.70f), blanket);
                Prim(Sph, "Pillow", r, V(0, 0.37f, -0.34f), V(0.48f, 0.10f, 0.20f), sheet);
                Prim(Cube, "Headboard", r, V(0, 0.42f, -0.52f), V(0.76f, 0.62f, 0.06f), wood);
            }), "Model_bed");

            Save(Build("Model_clock", r =>
            {
                Quaternion upright = Quaternion.Euler(90f, 0, 0);
                Prim(Cyl, "Frame", r, V(0, 0.46f, -0.01f), V(0.90f, 0.035f, 0.90f), black).localRotation = upright;
                Prim(Cyl, "Face", r, V(0, 0.46f, 0.015f), V(0.80f, 0.02f, 0.80f), white).localRotation = upright;
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f * Mathf.Deg2Rad;
                    Transform tick = Prim(Cube, "Tick", r, V(Mathf.Sin(a) * 0.34f, 0.46f + Mathf.Cos(a) * 0.34f, 0.04f),
                                          V(0.025f, i % 3 == 0 ? 0.09f : 0.05f, 0.01f), black);
                    tick.localRotation = Quaternion.Euler(0, 0, -i * 30f);
                }
                Prim(Cube, "HourHand", r, V(0.05f, 0.53f, 0.045f), V(0.04f, 0.18f, 0.01f), black).localRotation = Quaternion.Euler(0, 0, -35f);
                Prim(Cube, "MinuteHand", r, V(-0.10f, 0.40f, 0.05f), V(0.03f, 0.28f, 0.01f), black).localRotation = Quaternion.Euler(0, 0, -125f);
                Prim(Cyl, "Pin", r, V(0, 0.46f, 0.055f), V(0.05f, 0.01f, 0.05f), red).localRotation = upright;
                Prim(Cube, "Stand", r, V(0, 0.02f, -0.02f), V(0.40f, 0.04f, 0.20f), black);
            }), "Model_clock");

            Save(Build("Model_plant", r =>
            {
                Prim(Cyl, "Pot", r, V(0, 0.18f, 0), V(0.40f, 0.18f, 0.40f), terracotta);
                Prim(Cyl, "Rim", r, V(0, 0.35f, 0), V(0.45f, 0.03f, 0.45f), terracotta);
                Prim(Cyl, "Soil", r, V(0, 0.37f, 0), V(0.38f, 0.01f, 0.38f), soil);
                for (int i = 0; i < 8; i++)
                {
                    float a = i * 45f + (i % 2) * 20f;
                    float tilt = i % 2 == 0 ? 30f : 50f;
                    Transform l = Prim(Sph, "Leaf", r, V(0, 0.38f, 0), V(0.14f, 0.55f, 0.05f), leaf);
                    l.localRotation = Quaternion.Euler(0, a, tilt);
                    l.localPosition += l.up * 0.26f;                       // pivot from the soil outwards
                }
            }), "Model_plant");

            Save(Build("Model_candle", r =>
            {
                Prim(Cyl, "Holder", r, V(0, 0.02f, 0), V(0.46f, 0.02f, 0.46f), brass);
                Prim(Cyl, "Wax", r, V(0, 0.32f, 0), V(0.24f, 0.30f, 0.24f), wax);
                Prim(Cyl, "Wick", r, V(0, 0.65f, 0), V(0.015f, 0.04f, 0.015f), black);
                Prim(Sph, "Flame", r, V(0, 0.74f, 0), V(0.09f, 0.16f, 0.09f), flame);
            }), "Model_candle");

            Save(Build("Model_key", r =>
            {
                Prim(Cyl, "Bow", r, V(-0.30f, 0.03f, 0), V(0.32f, 0.03f, 0.32f), brass);
                Prim(Cyl, "Hole", r, V(-0.36f, 0.032f, 0), V(0.09f, 0.031f, 0.09f), black);
                Prim(Cube, "Shaft", r, V(0.10f, 0.03f, 0), V(0.56f, 0.05f, 0.08f), brass);
                foreach (float x in new[] { 0.16f, 0.25f, 0.34f })
                    Prim(Cube, "Tooth", r, V(x, 0.03f, 0.065f), V(0.05f, 0.05f, x == 0.25f ? 0.07f : 0.10f), brass);
            }), "Model_key");

            Save(Build("Model_towel", r =>
            {
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.05f + i * 0.08f;
                    Prim(Cube, "Fold", r, V(0, y, 0), V(0.72f, 0.07f, 0.48f), towel);
                    Prim(Cyl, "Roll", r, V(0, y, 0.24f), V(0.07f, 0.36f, 0.07f), towel).localRotation = Quaternion.Euler(0, 0, 90f);
                    Prim(Cube, "Stripe", r, V(0.25f, y, 0), V(0.06f, 0.072f, 0.482f), sheet);
                }
            }), "Model_towel");

            // ---------------- study
            Save(Build("Model_pen", r =>
            {
                Quaternion lying = Quaternion.Euler(0, 0, 90f);
                Prim(Cap, "Barrel", r, V(-0.05f, 0.05f, 0), V(0.09f, 0.36f, 0.09f), blue).localRotation = lying;
                Prim(Cap, "Cap", r, V(0.24f, 0.05f, 0), V(0.10f, 0.16f, 0.10f), navy).localRotation = lying;
                Prim(Cube, "Clip", r, V(0.24f, 0.105f, 0), V(0.22f, 0.012f, 0.03f), steel);
                Prim(Sph, "Tip", r, V(-0.42f, 0.05f, 0), V(0.035f, 0.035f, 0.035f), steel);
            }), "Model_pen");

            Save(Build("Model_pencil", r =>
            {
                Quaternion lying = Quaternion.Euler(0, 0, 90f);
                Prim(Cyl, "Body", r, V(0, 0.05f, 0), V(0.09f, 0.34f, 0.09f), yellow).localRotation = lying;
                Prim(Sph, "WoodTip", r, V(-0.36f, 0.05f, 0), V(0.14f, 0.088f, 0.088f), rawWood);
                Prim(Sph, "Lead", r, V(-0.43f, 0.05f, 0), V(0.035f, 0.03f, 0.03f), graphite);
                Prim(Cyl, "Ferrule", r, V(0.37f, 0.05f, 0), V(0.095f, 0.03f, 0.095f), steel).localRotation = lying;
                Prim(Cyl, "Eraser", r, V(0.43f, 0.05f, 0), V(0.09f, 0.035f, 0.09f), pink).localRotation = lying;
            }), "Model_pencil");

            Save(Build("Model_phone", r =>
            {
                Prim(Cube, "Body", r, V(0, 0.03f, 0), V(0.42f, 0.05f, 0.84f), black);
                Prim(Cube, "Screen", r, V(0, 0.056f, 0.01f), V(0.38f, 0.004f, 0.74f), screen);
                Prim(Cyl, "Camera", r, V(0, 0.058f, -0.38f), V(0.03f, 0.004f, 0.03f), darkMetal);
            }), "Model_phone");

            Save(Build("Model_suitcase", r =>
            {
                Prim(Cube, "Body", r, V(0, 0.36f, 0), V(0.56f, 0.66f, 0.30f), bagFabric);
                Prim(Sph, "Top", r, V(0, 0.69f, 0), V(0.56f, 0.20f, 0.30f), bagFabric);
                Prim(Cube, "Pocket", r, V(0, 0.22f, 0.17f), V(0.42f, 0.30f, 0.08f), bagFabric);
                Prim(Cube, "Zip", r, V(0, 0.37f, 0.212f), V(0.40f, 0.015f, 0.01f), black);
                foreach (float x in new[] { -0.15f, 0.15f })
                    Prim(Cube, "Strap", r, V(x, 0.40f, -0.17f), V(0.07f, 0.62f, 0.03f), black);
                Prim(Cube, "Handle", r, V(0, 0.80f, 0), V(0.18f, 0.03f, 0.04f), black);
            }), "Model_suitcase");

            // ---------------- out and about
            Save(Build("Model_umbrella", r =>
            {
                Prim(Sph, "Canopy", r, V(0, 0.74f, 0), V(1.0f, 0.36f, 1.0f), canopy);
                Prim(Cyl, "Shaft", r, V(0, 0.46f, 0), V(0.03f, 0.46f, 0.03f), black);
                Prim(Sph, "Tip", r, V(0, 0.93f, 0), V(0.05f, 0.05f, 0.05f), black);
                Prim(Cube, "Handle", r, V(0.05f, 0.02f, 0), V(0.14f, 0.04f, 0.04f), wood);
            }), "Model_umbrella");

            Save(Build("Model_hat", r =>
            {
                Prim(Cyl, "Brim", r, V(0, 0.03f, 0), V(0.92f, 0.02f, 0.92f), felt);
                Prim(Cyl, "Crown", r, V(0, 0.22f, 0), V(0.50f, 0.18f, 0.50f), felt);
                Prim(Cyl, "Band", r, V(0, 0.09f, 0), V(0.51f, 0.04f, 0.51f), black);
            }), "Model_hat");

            Save(Build("Model_boots", r =>
            {
                Prim(Cube, "Sole", r, V(0, 0.03f, 0.02f), V(0.38f, 0.05f, 0.88f), white);
                Prim(Cube, "Upper", r, V(0, 0.16f, 0.06f), V(0.34f, 0.22f, 0.52f), leather);
                Prim(Cube, "Heel", r, V(0, 0.22f, -0.24f), V(0.34f, 0.34f, 0.30f), leather);
                Prim(Sph, "Toe", r, V(0, 0.13f, 0.30f), V(0.34f, 0.20f, 0.32f), leather);
                for (int i = 0; i < 4; i++)
                    Prim(Cube, "Lace", r, V(0, 0.275f, -0.02f + i * 0.07f), V(0.22f, 0.012f, 0.02f), white);
            }), "Model_boots");

            Save(Build("Model_ball", r =>
            {
                Prim(Sph, "Ball", r, V(0, 0.36f, 0), V(0.72f, 0.72f, 0.72f), red);
                Prim(Cyl, "Stripe", r, V(0, 0.36f, 0), V(0.725f, 0.05f, 0.725f), white);
                Prim(Cyl, "Stripe2", r, V(0, 0.36f, 0), V(0.725f, 0.05f, 0.725f), white).localRotation = Quaternion.Euler(90f, 0, 0);
            }), "Model_ball");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            ApplyTexturesQuiet();

            // swap in downloaded realistic models where we have them
            int imported = BuildImportedModels();

            Info($"Built {Words.Length} models in Assets/ARLingo/Prefabs ({imported} realistic imported models).\n\n" +
                 "Next: ARLingo > 2 Build Managers and UI.");
        }

        // ------------------------------------------------------------------ imported (realistic) models

        private const string ImportedDir = Root + "/ImportedModels";

        private struct ImportDef
        {
            public string word, folder;
            public string[] keep;      // only these parts of the FBX (null = everything); for picking one item out of a set
            public Vector3 rotation;   // extra rotation so the object sits naturally on the card
            public ImportDef(string word, string folder, string[] keep = null, Vector3 rotation = default)
            { this.word = word; this.folder = folder; this.keep = keep; this.rotation = rotation; }
        }

        /// <summary>Word id -> folder under ImportedModels holding one FBX + its textures (all Poly Haven, CC0).</summary>
        private static readonly ImportDef[] ImportedModels =
        {
            new ImportDef("chair",    "PolyHaven/GreenChair_01"),
            new ImportDef("table",    "PolyHaven/CoffeeTable_01"),
            new ImportDef("sofa",     "PolyHaven/Sofa_01"),
            new ImportDef("bed",      "PolyHaven/vintage_day_bed"),
            new ImportDef("lamp",     "PolyHaven/desk_lamp_arm_01"),
            new ImportDef("clock",    "PolyHaven/alarm_clock_01"),
            new ImportDef("candle",   "PolyHaven/wooden_candlestick"),
            new ImportDef("laptop",   "PolyHaven/classic_laptop"),
            new ImportDef("apple",    "PolyHaven/food_apple_01"),
            new ImportDef("banana",   "PolyHaven/bananas"),
            new ImportDef("spoon",    "PolyHaven/wooden_spoon"),
            new ImportDef("knife",    "PolyHaven/fish_knife"),
            new ImportDef("plate",    "PolyHaven/carved_wooden_plate"),
            new ImportDef("hat",      "PolyHaven/fishermans_hat"),
            new ImportDef("mug",      "PolyHaven/tea_set_01", new[] { "tea_set_01_cup_small_01" }),
            new ImportDef("pen",      "PolyHaven/stationery_supplies", new[] { "stationery_supplies_pen_blue" }),
            new ImportDef("pencil",   "PolyHaven/stationery_supplies", new[] { "stationery_supplies_pencil_new_a" }),
            new ImportDef("book",     "PolyHaven/book_encyclopedia_set_01", new[] { "book_encyclopedia_set_01_book01" }, new Vector3(0, 0, 90)),
            new ImportDef("ball",     "PolyHaven/dirty_football"),
            new ImportDef("plant",    "PolyHaven/potted_plant_04", new[] { "potted_plant_04_dirt", "potted_plant_04_plant", "potted_plant_04_pot" }),
            new ImportDef("lemon",    "PolyHaven/lemon"),
            new ImportDef("boots",    "PolyHaven/rubber_boots", new[] { "-dirt" }),   // drop the muddy overlay copies
            new ImportDef("suitcase", "PolyHaven/vintage_suitcase", new[] { "vintage_suitcase_01_bottom", "vintage_suitcase_01_clasp",
                                                                            "vintage_suitcase_01_handle", "vintage_suitcase_01_top" }),

            // Sketchfab (CC BY 4.0 - credited in CREDITS.md), imported as .glb through glTFast with their own materials
            new ImportDef("glass",    "Sketchfab/glass"),
            new ImportDef("fork",     "Sketchfab/fork", new[] { "Object_10" }),      // fork1 from the cutlery set
            new ImportDef("bottle",   "Sketchfab/bottle"),
            new ImportDef("key",      "Sketchfab/key"),
            new ImportDef("towel",    "Sketchfab/towel"),
            new ImportDef("phone",    "Sketchfab/phone"),
            new ImportDef("umbrella", "Sketchfab/umbrella"),
        };

        private static int BuildImportedModels()
        {
            int count = 0;
            foreach (ImportDef def in ImportedModels)
            {
                string dir = $"{ImportedDir}/{def.folder}";
                string word = def.word;
                if (!AssetDatabase.IsValidFolder(dir)) continue;
                try
                {
                    if (BuildImportedModel(def, dir)) count++;
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"ARLingo: couldn't use the imported model for '{word}' ({dir}); keeping the simple one.\n{e}");
                }
            }
            AssetDatabase.SaveAssets();
            return count;
        }

        /// <summary>Builds Model_&lt;word&gt;.prefab from the FBX in <paramref name="dir"/>: own PBR material,
        /// centred, sitting on y = 0 and scaled so its largest side is ~0.9 units like the simple models.</summary>
        private static bool BuildImportedModel(ImportDef def, string dir)
        {
            string word = def.word;
            // the model file: an FBX (Poly Haven; we make the materials) or a glTF/GLB (Sketchfab, imported by
            // glTFast with its own materials, which handle transparency such as glass and water correctly)
            string fbxPath = null;
            foreach (string p in System.IO.Directory.GetFiles(dir))
            {
                string ext = System.IO.Path.GetExtension(p).ToLowerInvariant();
                if (ext == ".fbx" || ext == ".glb" || ext == ".gltf") { fbxPath = p.Replace('\\', '/'); break; }
            }
            if (fbxPath == null) return false;
            bool isGltf = !fbxPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);

            // model import: no cameras/lights/animation. Materials are imported only so each slot keeps its
            // name (e.g. "..._cover" / "..._paper"); every slot is then replaced by our own PBR material.
            if (AssetImporter.GetAtPath(fbxPath) is ModelImporter mi)
            {
                bool changed = false;
                if (mi.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription)
                { mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription; changed = true; }
                if (mi.importAnimation) { mi.importAnimation = false; changed = true; }
                if (mi.importCameras) { mi.importCameras = false; changed = true; }
                if (mi.importLights) { mi.importLights = false; changed = true; }
                if (!mi.bakeAxisConversion) { mi.bakeAxisConversion = true; changed = true; }
                if (changed) mi.SaveAndReimport();
            }

            string assetId = System.IO.Path.GetFileName(dir);
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null)
            {
                if (isGltf) Debug.LogWarning($"ARLingo: {fbxPath} isn't imported yet - is the glTFast package installed?");
                return false;
            }

            GameObject root = new GameObject($"Model_{word}");
            GameObject inst = PrefabUtility.InstantiatePrefab(fbx) as GameObject;
            if (inst != null) PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            else inst = Object.Instantiate(fbx);
            inst.name = fbx.name;
            inst.transform.SetParent(root.transform, false);

            // pick one item out of a set: keep only the listed parts. Entries starting with "-" instead
            // remove any part whose name contains that text (e.g. "-dirt").
            if (def.keep != null)
            {
                string[] include = System.Array.FindAll(def.keep, k => !k.StartsWith("-"));
                string[] exclude = System.Array.ConvertAll(System.Array.FindAll(def.keep, k => k.StartsWith("-")), k => k.Substring(1));
                foreach (Renderer r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    string n = r.gameObject.name;
                    bool included = include.Length == 0 ||
                                    System.Array.Exists(include, k => n.Equals(k, System.StringComparison.OrdinalIgnoreCase) ||
                                                                      n.StartsWith(k + ".", System.StringComparison.OrdinalIgnoreCase));
                    bool excluded = System.Array.Exists(exclude, k => n.IndexOf(k, System.StringComparison.OrdinalIgnoreCase) >= 0);
                    if (!included || excluded) Object.DestroyImmediate(r.gameObject);
                }
            }

            Renderer[] renderers = inst.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogWarning($"ARLingo: no parts named {string.Join(", ", def.keep ?? new string[0])} in {fbxPath}.");
                Object.DestroyImmediate(root);
                return false;
            }

            // one PBR material per slot, matched to the textures named after the slot (falls back to the asset's set).
            // glTF models keep the materials glTFast made for them.
            var cache = new System.Collections.Generic.Dictionary<string, Material>();
            foreach (Renderer r in isGltf ? new Renderer[0] : renderers)
            {
                Material[] src = r.sharedMaterials;
                Material[] mats = new Material[Mathf.Max(1, src.Length)];
                for (int i = 0; i < mats.Length; i++)
                {
                    string slot = i < src.Length && src[i] != null ? src[i].name : assetId;
                    if (!cache.TryGetValue(slot, out Material m))
                        cache[slot] = m = ImportedMaterial(dir, assetId, slot);
                    mats[i] = m;
                }
                r.sharedMaterials = mats;
            }

            if (def.rotation != Vector3.zero) inst.transform.localRotation = Quaternion.Euler(def.rotation) * inst.transform.localRotation;

            // normalise: largest side 0.9 units, centred on x/z, resting on y = 0
            Bounds b = renderers[0].bounds;
            foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
            float largest = Mathf.Max(b.size.x, b.size.y, b.size.z);
            if (largest < 1e-5f) { Object.DestroyImmediate(root); return false; }
            float s = 0.9f / largest;
            inst.transform.localScale *= s;
            b = renderers[0].bounds;
            foreach (Renderer r in renderers) b.Encapsulate(r.bounds);
            inst.transform.localPosition -= new Vector3(b.center.x, b.min.y, b.center.z);

            root.AddComponent<ModelAnimator>();
            Save(root, $"Model_{word}");
            return true;
        }

        /// <summary>A Standard/URP material from Poly Haven style maps: &lt;prefix&gt;_diff, _nor_gl, _rough(ness), _metal(lic).
        /// Uses the textures named after the material slot if there are any, otherwise the asset's main set.</summary>
        private static Material ImportedMaterial(string dir, string assetId, string slot)
        {
            string tex = $"{dir}/textures";
            string prefix = FindTex(tex, slot + "_diff_") != null ? slot : assetId;
            if (FindTex(tex, prefix + "_diff_") == null) prefix = "";      // unusual names: any diffuse map will do

            Texture2D diff = FindTex(tex, prefix + "_diff_");
            Texture2D nor = FindTex(tex, prefix + "_nor_gl_");
            Texture2D rough = FindTex(tex, prefix + "_rough_") ?? FindTex(tex, prefix + "_roughness_");
            Texture2D metal = FindTex(tex, prefix + "_metal_") ?? FindTex(tex, prefix + "_metallic_");

            SetImport(nor, TextureImporterType.NormalMap, srgb: false, readable: false);
            SetImport(rough, TextureImporterType.Default, srgb: false, readable: true);
            SetImport(metal, TextureImporterType.Default, srgb: false, readable: true);

            string name = string.IsNullOrEmpty(prefix) ? assetId : prefix;
            Texture2D ms = rough != null ? MetallicSmoothness(tex, name, metal, rough) : null;

            string matPath = $"{dir}/{name}_ARLingo.mat";
            Material m = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (m == null) { m = new Material(LitShader()); AssetDatabase.CreateAsset(m, matPath); }
            else if (m.shader != LitShader()) m.shader = LitShader();

            SetColor(m, Color.white, "_BaseColor", "_Color");
            if (diff != null) SetTex(m, diff, "_BaseMap", "_MainTex");
            if (nor != null && m.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", nor);
                if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", 1f);
                m.EnableKeyword("_NORMALMAP");
            }
            if (ms != null && m.HasProperty("_MetallicGlossMap"))
            {
                m.SetTexture("_MetallicGlossMap", ms);       // R = metallic, A = smoothness
                m.EnableKeyword("_METALLICGLOSSMAP");        // Built-in Standard
                m.EnableKeyword("_METALLICSPECGLOSSMAP");    // URP Lit
                if (m.HasProperty("_GlossMapScale")) m.SetFloat("_GlossMapScale", 1f);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 1f);
            }
            else
            {
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.35f);
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.35f);
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Texture2D FindTex(string folder, string marker)
        {
            if (!AssetDatabase.IsValidFolder(folder)) return null;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileName(p).IndexOf(marker, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            return null;
        }

        private static void SetImport(Texture2D t, TextureImporterType type, bool srgb, bool readable)
        {
            if (t == null || !(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)) is TextureImporter ti)) return;
            if (ti.textureType == type && ti.sRGBTexture == srgb && ti.isReadable == readable) return;
            ti.textureType = type;
            ti.sRGBTexture = srgb;
            ti.isReadable = readable;
            ti.SaveAndReimport();
        }

        /// <summary>Packs metal (R) and 1 - roughness (A) into one PNG, the format Standard/URP expect.</summary>
        private static Texture2D MetallicSmoothness(string folder, string assetId, Texture2D metal, Texture2D rough)
        {
            string path = $"{folder}/{assetId}_metal_smooth.png";
            Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;

            int w = rough.width, h = rough.height;
            Color[] r = rough.GetPixels();
            Color[] mt = metal != null ? Resized(metal, w, h) : null;
            var outTex = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
            var px = new Color[w * h];
            for (int i = 0; i < px.Length; i++)
            {
                float m = mt != null ? Mathf.Clamp01(mt[i].r) : 0f;
                px[i] = new Color(m, m, m, 1f - Mathf.Clamp01(r[i].r));
            }
            outTex.SetPixels(px);
            System.IO.File.WriteAllBytes(path, outTex.EncodeToPNG());
            Object.DestroyImmediate(outTex);
            AssetDatabase.ImportAsset(path);
            SetImport(AssetDatabase.LoadAssetAtPath<Texture2D>(path), TextureImporterType.Default, srgb: false, readable: false);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Color[] Resized(Texture2D t, int w, int h)
        {
            if (t.width == w && t.height == h) return t.GetPixels();
            var c = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    c[y * w + x] = t.GetPixelBilinear((x + 0.5f) / w, (y + 0.5f) / h);
            return c;
        }

        /// <summary>A plain coloured material with the given smoothness.</summary>
        private static Material Plain(string name, Color color, float smoothness, float metallic = 0f)
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialDir}/{name}.mat") == null;
            Material m = Mat(name, color);
            if (isNew)
            {
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
                EditorUtility.SetDirty(m);
            }
            return m;
        }

        /// <summary>A see-through material (alpha from the colour), for Built-in Standard or URP Lit.</summary>
        private static Material Glass(string name, Color color)
        {
            Material m = Plain(name, color, 0.95f);
            if (m.shader.name == "Standard")
            {
                m.SetFloat("_Mode", 3f);                                  // Transparent
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.DisableKeyword("_ALPHATEST_ON");
                m.DisableKeyword("_ALPHABLEND_ON");
                m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                m.SetOverrideTag("RenderType", "Transparent");
            }
            else if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f);                               // URP Transparent
                m.SetFloat("_Blend", 0f);
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                m.SetOverrideTag("RenderType", "Transparent");
            }
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            SetColor(m, color, "_BaseColor", "_Color");
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
