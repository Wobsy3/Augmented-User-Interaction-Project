// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace ARLingo.EditorTools
{
    /// <summary>
    /// Adds an "ARLingo" menu to the Unity Editor:
    ///   0 Build Whole Scene             - everything below, for all 30 cards, in one go
    ///   1 Build Placeholder Models      - makes 30 simple 3D models (prefabs) from Unity primitives (ARLingoModels.cs)
    ///   2 Build Managers and UI         - makes the audio manager, GUI buttons and wires up the sounds
    ///   3 Setup Selected Target         - with an Image Target selected, adds the model, label and scripts for its card
    ///   4 Apply Textures to Models      - textures + shader fix for the current render pipeline
    /// Expects this kit to live in Assets/ARLingo/ (Scripts, Editor, Audio, Markers, Textures).
    /// </summary>
    public static partial class ARLingoEditorTools
    {
        private const string Root = "Assets/ARLingo";
        private const string PrefabDir = Root + "/Prefabs";
        private const string MaterialDir = Root + "/Materials";
        private const string AudioDir = Root + "/Audio";

        private struct WordDef
        {
            public string id, spanish, english, audioId;
            public WordDef(string id, string spanish, string english)
            {
                this.id = id; this.spanish = spanish; this.english = english; this.audioId = id;
            }
        }

        // Spanish includes the article so learners pick up the noun's gender.
        private static readonly WordDef[] Words =
        {
            // kitchen
            new WordDef("mug",      "la taza",      "mug"),
            new WordDef("glass",    "el vaso",      "glass"),
            new WordDef("plate",    "el plato",     "plate"),
            new WordDef("spoon",    "la cuchara",   "spoon"),
            new WordDef("fork",     "el tenedor",   "fork"),
            new WordDef("knife",    "el cuchillo",  "knife"),
            new WordDef("bottle",   "la botella",   "bottle"),
            // food
            new WordDef("apple",    "la manzana",   "apple"),
            new WordDef("banana",   "el plátano",   "banana"),
            new WordDef("lemon",    "el limón",     "lemon"),
            // home
            new WordDef("chair",    "la silla",     "chair"),
            new WordDef("table",    "la mesa",      "table"),
            new WordDef("sofa",     "el sofá",      "sofa"),
            new WordDef("bed",      "la cama",      "bed"),
            new WordDef("lamp",     "la lámpara",   "lamp"),
            new WordDef("clock",    "el reloj",     "clock"),
            new WordDef("plant",    "la planta",    "plant"),
            new WordDef("candle",   "la vela",      "candle"),
            new WordDef("key",      "la llave",     "key"),
            new WordDef("towel",    "la toalla",    "towel"),
            // study
            new WordDef("book",     "el libro",     "book"),
            new WordDef("pen",      "el bolígrafo", "pen"),
            new WordDef("pencil",   "el lápiz",     "pencil"),
            new WordDef("laptop",   "el portátil",  "laptop"),
            new WordDef("phone",    "el teléfono",  "phone"),
            new WordDef("suitcase", "la maleta",    "suitcase"),
            // out and about
            new WordDef("umbrella", "el paraguas",  "umbrella"),
            new WordDef("hat",      "el sombrero",  "hat"),
            new WordDef("boots",    "las botas",    "boots"),
            new WordDef("ball",     "la pelota",    "ball"),
        };

        // ------------------------------------------------------------------ 4. TEXTURES

        private const string TextureDir = Root + "/Textures";

        private struct TexDef
        {
            public string material, albedo, normal;
            public Vector2 tiling;
            public float smoothness, metallic, normalStrength;
            public bool emissive;
            public Color tint;
            public TexDef(string material, string albedo, string normal, Vector2 tiling,
                          float smoothness, float metallic = 0f, float normalStrength = 1f, bool emissive = false, Color? tint = null)
            {
                this.material = material; this.albedo = albedo; this.normal = normal; this.tiling = tiling;
                this.smoothness = smoothness; this.metallic = metallic; this.normalStrength = normalStrength; this.emissive = emissive;
                this.tint = tint ?? Color.white;
            }
        }

        private static Color Rgb(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);

        private static readonly TexDef[] TexDefs =
        {
            new TexDef("Mug_Ceramic",   "ceramic_albedo",    null,                Vector2.one,           0.85f),
            new TexDef("Mug_Coffee",    "coffee_albedo",     null,                Vector2.one,           0.70f),
            new TexDef("Book_Cover",    "book_cover_albedo", "book_cover_normal", Vector2.one,           0.25f, 0f, 1.0f),
            new TexDef("Book_Pages",    "pages_albedo",      "pages_normal",      Vector2.one,           0.10f, 0f, 0.6f),
            new TexDef("Chair_Wood",    "wood_albedo",       "wood_normal",       Vector2.one,           0.35f, 0f, 0.8f),
            new TexDef("Chair_Cushion", "cushion_albedo",    "cushion_normal",    new Vector2(2, 2),     0.10f, 0f, 1.0f),
            new TexDef("Lamp_Metal",    "metal_dark_albedo", "metal_dark_normal", Vector2.one,           0.65f, 0.8f, 0.5f),
            new TexDef("Lamp_Shade",    "linen_albedo",      "linen_normal",      new Vector2(3, 1),     0.10f, 0f, 0.8f),
            new TexDef("Laptop_Body",   "aluminium_albedo",  "aluminium_normal",  Vector2.one,           0.70f, 0.9f, 0.4f),
            new TexDef("Laptop_Keys",   "keyboard_albedo",   null,                Vector2.one,           0.30f),
            new TexDef("Laptop_Screen", "screen_albedo",     null,                Vector2.one,           0.90f, 0f, 1f, true),

            // shared by the 25 newer models (fabric_neutral is a grey weave tinted per material)
            new TexDef("Wood",            "wood_albedo",       "wood_normal",       Vector2.one,       0.35f, 0f, 0.8f),
            new TexDef("Steel",           "aluminium_albedo",  "aluminium_normal",  Vector2.one,       0.80f, 0.9f, 0.4f),
            new TexDef("Brass",           "aluminium_albedo",  "aluminium_normal",  Vector2.one,       0.75f, 0.9f, 0.4f, false, Rgb(222, 180, 90)),
            new TexDef("Dark_Metal",      "metal_dark_albedo", "metal_dark_normal", Vector2.one,       0.60f, 0.7f, 0.5f),
            new TexDef("Sofa_Fabric",     "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(2, 2), 0.10f, 0f, 1.0f, false, Rgb(64, 150, 150)),
            new TexDef("Bed_Sheet",       "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(3, 3), 0.10f, 0f, 0.6f, false, Rgb(250, 250, 250)),
            new TexDef("Bed_Blanket",     "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(3, 3), 0.10f, 0f, 1.0f, false, Rgb(70, 110, 200)),
            new TexDef("Towel_Cotton",    "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(4, 4), 0.05f, 0f, 1.5f, false, Rgb(240, 120, 100)),
            new TexDef("Backpack_Fabric", "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(3, 3), 0.15f, 0f, 1.0f, false, Rgb(210, 60, 50)),
            new TexDef("Hat_Felt",        "fabric_neutral_albedo", "fabric_neutral_normal", new Vector2(3, 3), 0.10f, 0f, 0.5f, false, Rgb(120, 80, 50)),
        };

        [MenuItem("ARLingo/4 Apply Textures to Models")]
        public static void ApplyTextures()
        {
            string report = ApplyTexturesInternal();
            Debug.Log("ARLingo: " + report);
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("ARLingo", report, "OK");
        }

        private static void ApplyTexturesQuiet() { ApplyTexturesInternal(); }

        /// <summary>
        /// After every script reload, quietly fix materials that the current render pipeline can't draw
        /// (they show up magenta) or that haven't had their textures applied yet.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void AutoFixMaterialsOnLoad()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!AssetDatabase.IsValidFolder(MaterialDir) || !AssetDatabase.IsValidFolder(TextureDir)) return;

                Shader lit = LitShader();
                bool needsFix = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialDir}/Laptop_Keys.mat") == null;
                foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { MaterialDir }))
                {
                    Material m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                    if (m != null && m.shader != lit) { needsFix = true; break; }
                }
                if (!needsFix) return;

                try
                {
                    Debug.Log("ARLingo: fixing model materials automatically...\n" + ApplyTexturesInternal());
                }
                catch (System.Exception e)
                {
                    Debug.LogError("ARLingo: automatic material fix failed: " + e);
                }
            };
        }

        private static string ApplyTexturesInternal()
        {
            if (!AssetDatabase.IsValidFolder(TextureDir)) return "No textures found in " + TextureDir;
            EnsureFolder(Root, "Materials");

            // Make every ARLingo material use a shader the project's render pipeline can draw
            // (URP materials show up magenta in a Built-in pipeline project, and vice versa).
            int fixedShaders = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { MaterialDir }))
            {
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (mat != null && EnsureLitShader(mat)) fixedShaders++;
            }

            // importer settings: tiling, sRGB albedo, real normal maps
            foreach (TexDef t in TexDefs)
            {
                ConfigureTexture(t.albedo, false);
                if (t.normal != null) ConfigureTexture(t.normal, true);
            }

            int applied = 0;
            foreach (TexDef t in TexDefs)
            {
                Material m = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialDir}/{t.material}.mat");
                if (m == null) m = Mat(t.material, Color.white);
                Texture2D albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/{t.albedo}.png");
                if (albedo == null) continue;

                SetTex(m, albedo, "_BaseMap", "_MainTex");
                SetTiling(m, t.tiling, "_BaseMap", "_MainTex");
                SetColor(m, t.tint, "_BaseColor", "_Color");   // white = the texture's real colour
                if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", t.smoothness);
                if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", t.smoothness);
                if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", t.metallic);

                if (t.normal != null)
                {
                    Texture2D normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureDir}/{t.normal}.png");
                    if (normal != null && m.HasProperty("_BumpMap"))
                    {
                        m.SetTexture("_BumpMap", normal);
                        SetTiling(m, t.tiling, "_BumpMap");
                        if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", t.normalStrength);
                        m.EnableKeyword("_NORMALMAP");
                    }
                }

                if (t.emissive && m.HasProperty("_EmissionMap"))
                {
                    m.SetTexture("_EmissionMap", albedo);
                    m.SetColor("_EmissionColor", Color.white * 0.9f);
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }

                EditorUtility.SetDirty(m);
                applied++;
            }

            // the laptop keyboard used the dark metal material; give it the keyboard texture
            string laptopPath = $"{PrefabDir}/Model_laptop.prefab";
            Material keys = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialDir}/Laptop_Keys.mat");
            if (keys != null && AssetDatabase.LoadAssetAtPath<GameObject>(laptopPath) != null)
            {
                GameObject root = PrefabUtility.LoadPrefabContents(laptopPath);
                Transform k = root.transform.Find("Keys");
                if (k != null) k.GetComponent<MeshRenderer>().sharedMaterial = keys;
                PrefabUtility.SaveAsPrefabAsset(root, laptopPath);
                PrefabUtility.UnloadPrefabContents(root);
            }

            AssetDatabase.SaveAssets();
            string pipeline = GraphicsSettings.currentRenderPipeline == null ? "Built-in" : "URP";
            return $"Applied textures to {applied} materials.\n" +
                   $"Switched {fixedShaders} materials to the {pipeline} shader '{LitShader().name}'.\n\n" +
                   "Press Play to see them on the models.";
        }

        /// <summary>The standard lit shader for whichever render pipeline the project is using.</summary>
        private static Shader LitShader()
        {
            Shader s = null;
            if (GraphicsSettings.currentRenderPipeline != null) s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            return s;
        }

        /// <summary>Switches a material to LitShader(), carrying its colour and emission across. True if changed.</summary>
        private static bool EnsureLitShader(Material m)
        {
            Shader target = LitShader();
            if (target == null || m.shader == target) return false;

            Color baseColor = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor")
                            : m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            Color emission = m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor") : Color.black;
            bool emissive = m.IsKeywordEnabled("_EMISSION");

            m.shader = target;
            SetColor(m, baseColor, "_BaseColor", "_Color");
            if (emissive && m.HasProperty("_EmissionColor"))
            {
                m.SetColor("_EmissionColor", emission);
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            }
            EditorUtility.SetDirty(m);
            return true;
        }

        private static void ConfigureTexture(string name, bool isNormal)
        {
            string path = $"{TextureDir}/{name}.png";
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) return;
            bool changed = false;
            TextureImporterType type = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (ti.textureType != type) { ti.textureType = type; changed = true; }
            if (ti.wrapMode != TextureWrapMode.Repeat) { ti.wrapMode = TextureWrapMode.Repeat; changed = true; }
            if (ti.anisoLevel != 4) { ti.anisoLevel = 4; changed = true; }
            if (ti.maxTextureSize != 1024) { ti.maxTextureSize = 1024; changed = true; }
            if (changed) ti.SaveAndReimport();
        }

        private static void SetTex(Material m, Texture t, params string[] props)
        { foreach (string p in props) if (m.HasProperty(p)) m.SetTexture(p, t); }
        private static void SetTiling(Material m, Vector2 tiling, params string[] props)
        { foreach (string p in props) if (m.HasProperty(p)) m.SetTextureScale(p, tiling); }
        private static void SetColor(Material m, Color c, params string[] props)
        { foreach (string p in props) if (m.HasProperty(p)) m.SetColor(p, c); }

        private static GameObject Build(string name, System.Action<Transform> addParts)
        {
            GameObject root = new GameObject(name);
            addParts(root.transform);
            root.AddComponent<ModelAnimator>();
            return root;
        }

        private static void Save(GameObject root, string prefabName)
        {
            PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabDir}/{prefabName}.prefab");
            Object.DestroyImmediate(root);
        }

        private static Transform Prim(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            // Note: Unity cylinders are 2 units tall, so for cylinders 'scale.y' below is half the real height.
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go.transform;
        }

        private static Material Mat(string name, Color color, bool emissive = false)
        {
            string path = $"{MaterialDir}/{name}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;

            Material m = new Material(LitShader());
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (emissive)
            {
                m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", color * 1.4f);
            }
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        // ------------------------------------------------------------------ 2. MANAGERS + UI

        [MenuItem("ARLingo/2 Build Managers and UI")]
        public static void BuildManagersAndUI()
        {
            if (Object.FindAnyObjectByType<WordManager>() != null)
            {
                EditorUtility.DisplayDialog("ARLingo", "This scene already has a WordManager. Delete it first if you want to rebuild.", "OK");
                return;
            }

            // --- manager object with three AudioSources
            GameObject mgrGo = new GameObject("ARLingo Managers");
            Undo.RegisterCreatedObjectUndo(mgrGo, "Build ARLingo managers");
            WordManager mgr = mgrGo.AddComponent<WordManager>();
            AudioSource sfx = mgrGo.AddComponent<AudioSource>();
            AudioSource voice = mgrGo.AddComponent<AudioSource>();
            AudioSource ambient = mgrGo.AddComponent<AudioSource>();
            foreach (AudioSource a in new[] { sfx, voice, ambient }) { a.playOnAwake = false; a.spatialBlend = 0f; }
            ambient.loop = true;
            ambient.clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/ambient_loop.wav");

            // --- canvas
            GameObject canvasGo = new GameObject("ARLingo UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Build ARLingo UI");
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            Sprite rounded = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

            // top bar: words learned today
            RectTransform topBar = Panel("TopBar", canvasGo.transform, rounded, new Color(0, 0, 0, 0.45f));
            topBar.anchorMin = new Vector2(0.5f, 1); topBar.anchorMax = new Vector2(0.5f, 1); topBar.pivot = new Vector2(0.5f, 1);
            topBar.sizeDelta = new Vector2(520, 100); topBar.anchoredPosition = new Vector2(0, -70);
            TMP_Text countLabel = Label("WordCount", topBar, "0 words today", 44);
            Stretch(countLabel.rectTransform);

            // hint / current word, above the button
            RectTransform hintPanel = Panel("HintPanel", canvasGo.transform, rounded, new Color(0, 0, 0, 0.45f));
            hintPanel.anchorMin = new Vector2(0.5f, 0); hintPanel.anchorMax = new Vector2(0.5f, 0); hintPanel.pivot = new Vector2(0.5f, 0);
            hintPanel.sizeDelta = new Vector2(900, 120); hintPanel.anchoredPosition = new Vector2(0, 300);
            TMP_Text hintLabel = Label("Hint", hintPanel, "Point the camera at a card", 52);
            Stretch(hintLabel.rectTransform);

            // speaker button (large, thumb-friendly, bottom centre)
            GameObject btnGo = new GameObject("SpeakerButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(canvasGo.transform, false);
            RectTransform btnRt = (RectTransform)btnGo.transform;
            btnRt.anchorMin = new Vector2(0.5f, 0); btnRt.anchorMax = new Vector2(0.5f, 0); btnRt.pivot = new Vector2(0.5f, 0);
            btnRt.sizeDelta = new Vector2(560, 150); btnRt.anchoredPosition = new Vector2(0, 110);
            Image btnImg = btnGo.GetComponent<Image>();
            btnImg.sprite = rounded; btnImg.type = Image.Type.Sliced; btnImg.color = new Color(0.23f, 0.43f, 0.65f, 1f);
            Button btn = btnGo.GetComponent<Button>();
            btn.targetGraphic = btnImg;
            TMP_Text btnLabel = Label("Label", btnRt, "Hear it", 56);
            Stretch(btnLabel.rectTransform);
            UnityEventTools.AddPersistentListener(btn.onClick, new UnityAction(mgr.PlaySpanish));

            // event system (needed for UI buttons)
            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
                Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
            }

            // wire WordManager fields
            SerializedObject so = new SerializedObject(mgr);
            so.FindProperty("sfxSource").objectReferenceValue = sfx;
            so.FindProperty("voiceSource").objectReferenceValue = voice;
            so.FindProperty("ambientSource").objectReferenceValue = ambient;
            so.FindProperty("foundClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/sfx_found.wav");
            so.FindProperty("tapClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/sfx_tap.wav");
            so.FindProperty("hintLabel").objectReferenceValue = hintLabel;
            so.FindProperty("wordCountLabel").objectReferenceValue = countLabel;
            so.FindProperty("speakerButton").objectReferenceValue = btnGo;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(mgrGo.scene);
            Info("Built managers, audio sources and the GUI.\n\nNext: add an Image Target for each card, then use ARLingo > 3 Setup Selected Target.");
        }

        private static RectTransform Panel(string name, Transform parent, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Image img = go.GetComponent<Image>();
            img.sprite = sprite; img.type = Image.Type.Sliced; img.color = color; img.raycastTarget = false;
            return (RectTransform)go.transform;
        }

        private static TMP_Text Label(string name, Transform parent, string text, float size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.alignment = TextAlignmentOptions.Center;
            t.color = Color.white; t.raycastTarget = false;
            return t;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        // ------------------------------------------------------------------ 3. SETUP A TARGET

        /// <summary>Sets up the selected Image Target for whichever card image (marker_&lt;id&gt;.jpg) it uses.</summary>
        [MenuItem("ARLingo/3 Setup Selected Target (from its marker image)")]
        public static void SetupSelectedTarget()
        {
            GameObject target = Selection.activeGameObject;
            Component itb = target != null ? FindImageTarget(target) : null;
            if (itb == null)
            {
                EditorUtility.DisplayDialog("ARLingo", "Select an Image Target in the Hierarchy first.", "OK");
                return;
            }
            if (target.GetComponent<WordTarget>() != null)
            {
                EditorUtility.DisplayDialog("ARLingo", $"'{target.name}' is already set up.", "OK");
                return;
            }
            Object tex = new SerializedObject(itb).FindProperty("mRuntimeTexture")?.objectReferenceValue;
            string texName = tex != null ? tex.name : "";
            int index = System.Array.FindIndex(Words, w => texName == $"marker_{w.id}");
            if (index < 0)
            {
                EditorUtility.DisplayDialog("ARLingo", "Set the Image Target's Type to 'From Image' and give it one of the " +
                                            "marker_xxx.jpg cards from Assets/ARLingo/Markers first.", "OK");
                return;
            }
            SetupTarget(index, target);
        }

        private static bool SetupTarget(int index, GameObject target)
        {
            WordDef def = Words[index];
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/Model_{def.id}.prefab");
            if (prefab == null)
            {
                EditorUtility.DisplayDialog("ARLingo", $"Model_{def.id}.prefab not found. Run ARLingo > 1 Build Placeholder Models first.", "OK");
                return false;
            }

            Undo.IncrementCurrentGroup();

            // Vuforia image targets are sized in metres (a 10 cm card is 0.10 wide), but the
            // placeholder models are ~1 unit wide, so scale everything to the card's width.
            Vector2 cardSize = EditorCardSize(target);
            float cardWidth = cardSize.x * CardSize.LocalPerMetre(target, cardSize);

            // model
            GameObject model = (GameObject)PrefabUtility.InstantiatePrefab(prefab, target.transform);
            Undo.RegisterCreatedObjectUndo(model, "Add model");
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one * (cardWidth * 0.7f);

            // floating word label, beside the model rather than on top of it
            GameObject labelGo = new GameObject("WordLabel", typeof(TextMeshPro), typeof(Billboard));
            Undo.RegisterCreatedObjectUndo(labelGo, "Add label");
            labelGo.transform.SetParent(target.transform, false);
            labelGo.transform.localPosition = new Vector3(0.65f, 0.30f, 0f) * cardWidth;
            labelGo.transform.localScale = Vector3.one * cardWidth;
            TextMeshPro label = labelGo.GetComponent<TextMeshPro>();
            label.text = def.spanish;
            label.fontSize = 3f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(1f, 0.96f, 0.7f);
            label.rectTransform.sizeDelta = new Vector2(1.4f, 0.5f);

            // scripts + fields
            WordTarget wt = Undo.AddComponent<WordTarget>(target);
            TranslateVirtualButton tvb = Undo.AddComponent<TranslateVirtualButton>(target);
            SerializedObject tso = new SerializedObject(tvb);
            SerializedProperty sizeProp = tso.FindProperty("cardSizeMetres");
            if (sizeProp != null) { sizeProp.vector2Value = cardSize; tso.ApplyModifiedPropertiesWithoutUndo(); }

            SerializedObject so = new SerializedObject(wt);
            so.FindProperty("spanishWord").stringValue = def.spanish;
            so.FindProperty("englishWord").stringValue = def.english;
            so.FindProperty("spanishClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/word_{def.audioId}_es.wav");
            so.FindProperty("englishClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>($"{AudioDir}/word_{def.audioId}_en.wav");
            so.FindProperty("model").objectReferenceValue = model.GetComponent<ModelAnimator>();
            so.FindProperty("worldLabel").objectReferenceValue = label;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(target);
            EditorSceneManager.MarkSceneDirty(target.scene);
            return true;
        }

        // ------------------------------------------------------------------ 0. EVERYTHING

        private const string ScenePath = Root + "/ARLingo.unity";
        private const float CardWidthMetres = 0.10f;   // the PDF prints the cards 10 cm wide, 4 per A4 page

        /// <summary>The card's printed size in metres, read from Vuforia's serialized fields.</summary>
        private static Vector2 EditorCardSize(GameObject target)
        {
            Component itb = FindImageTarget(target);
            if (itb != null)
            {
                SerializedObject so = new SerializedObject(itb);
                SerializedProperty w = so.FindProperty("mWidth"), h = so.FindProperty("mHeight");
                if (w != null && h != null && w.floatValue > 0.001f) return new Vector2(w.floatValue, h.floatValue);
            }
            return CardSize.Get(target);
        }

        /// <summary>
        /// Builds the complete scene in one go: AR Camera, light, models, managers + GUI,
        /// and one fully set-up Image Target per marker card. Saves it as Assets/ARLingo/ARLingo.unity
        /// and puts it first in the build list. Also runnable from the command line with
        /// -executeMethod ARLingo.EditorTools.ARLingoEditorTools.BuildWholeSceneBatch
        /// </summary>
        [MenuItem("ARLingo/0 Build Whole Scene (all-in-one)", priority = 0)]
        public static void BuildWholeScene()
        {
            if (!Application.isBatchMode &&
                !EditorUtility.DisplayDialog("ARLingo", $"This creates a new scene at {ScenePath} (replacing it if it exists). Continue?", "Build it", "Cancel"))
                return;
            string report = BuildWholeSceneInternal();
            if (!Application.isBatchMode) EditorUtility.DisplayDialog("ARLingo", report, "OK");
        }

        // A one-shot request file (project root, git-ignored): if it exists when scripts reload,
        // the editor builds the whole scene once and deletes the file. Lets the scene be rebuilt
        // without hunting for the menu.
        private const string RebuildRequestFile = "ARLingo_rebuild.request";

        [InitializeOnLoadMethod]
        private static void RebuildIfRequested()
        {
            EditorApplication.delayCall += () =>
            {
                if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (!System.IO.File.Exists(RebuildRequestFile)) return;
                System.IO.File.Delete(RebuildRequestFile);
                try
                {
                    Debug.Log("ARLingo: rebuild requested - building the whole scene...\n" + BuildWholeSceneInternal());
                    EditorSceneManager.OpenScene(ScenePath);
                }
                catch (System.Exception e)
                {
                    Debug.LogError("ARLingo BUILD FAILED: " + e);
                }
            };
        }

        public static void BuildWholeSceneBatch()
        {
            try
            {
                Debug.Log("ARLingo BUILD REPORT:\n" + BuildWholeSceneInternal());
                EditorApplication.Exit(0);
            }
            catch (System.Exception e)
            {
                Debug.LogError("ARLingo BUILD FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static string BuildWholeSceneInternal()
        {
            var log = new System.Text.StringBuilder();

            ConfigureMarkerTextures();
            BuildModelsQuiet();
            log.AppendLine($"Built {Words.Length} placeholder models.");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // light
            GameObject lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            // AR camera
            if (!EditorApplication.ExecuteMenuItem("GameObject/Vuforia Engine/AR Camera"))
                throw new System.Exception("Couldn't run 'GameObject > Vuforia Engine > AR Camera'.");
            GameObject arCam = Object.FindAnyObjectByType<Camera>()?.gameObject;
            if (arCam == null) throw new System.Exception("AR Camera wasn't created.");
            arCam.tag = "MainCamera";
            log.AppendLine($"Added AR Camera ('{arCam.name}').");

            // managers + UI (reuses menu 2)
            BuildManagersAndUIQuiet();
            log.AppendLine("Built audio manager, counter, hint and 'Hear it' button.");

            // one image target per card
            var created = new System.Collections.Generic.List<(GameObject go, Texture2D tex, string name)>();
            for (int i = 0; i < Words.Length; i++)
            {
                WordDef def = Words[i];
                Selection.activeGameObject = null;
                if (!EditorApplication.ExecuteMenuItem("GameObject/Vuforia Engine/Image Target"))
                    throw new System.Exception("Couldn't run 'GameObject > Vuforia Engine > Image Target'.");
                GameObject target = Selection.activeGameObject;
                if (target == null) throw new System.Exception("Image Target wasn't created.");

                target.name = $"ImageTarget_{def.id} ({def.spanish})";
                // lay the cards out in a 6 x 5 grid (editor only; tracking ignores this)
                target.transform.position = new Vector3((i % 6 - 2.5f) * 0.14f, 0f, -(i / 6 - 2f) * 0.14f);

                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Root}/Markers/marker_{def.id}.jpg");
                if (tex == null) throw new System.Exception($"marker_{def.id}.jpg not found in {Root}/Markers.");
                ConfigureImageTarget(target, tex, $"marker_{def.id}", CardWidthMetres);

                SetupTarget(i, target);
                created.Add((target, tex, $"marker_{def.id}"));
                log.AppendLine($"Image Target '{def.spanish}' set up from marker_{def.id}.jpg.");
            }

            // A "From Image" target only works at runtime once Vuforia's Inspector has initialised it
            // (mInitializedInEditor = 1). That normally happens when you click the target, so do it for each.
            Selection.activeGameObject = null;
            foreach (var c in created) InitialiseInInspector(c.go);

            // Initialising (and Vuforia's own delayed set-up) resets the size to the 0.2 m default,
            // so apply every card's settings last, just before saving.
            int ok = 0;
            foreach (var c in created)
            {
                ConfigureImageTarget(c.go, c.tex, c.name, CardWidthMetres);
                if (IsInitialisedInEditor(c.go) && Mathf.Abs(EditorCardSize(c.go).x - CardWidthMetres) < 0.0001f) ok++;
            }
            log.AppendLine($"{ok}/{created.Count} image targets initialised at {CardWidthMetres * 100:0} cm.");

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildFirst(ScenePath);
            AssetDatabase.SaveAssets();
            log.AppendLine($"Saved {ScenePath} and put it first in the build list.");
            return log.ToString();
        }

        /// <summary>Sets an Image Target to "From Image" with the given texture and size.</summary>
        private static void ConfigureImageTarget(GameObject target, Texture2D tex, string trackableName, float width)
        {
            Component itb = null;
            foreach (Component c in target.GetComponents<Component>())
                if (c != null && c.GetType().Name == "ImageTargetBehaviour") { itb = c; break; }
            if (itb == null) throw new System.Exception("No ImageTargetBehaviour on the new Image Target.");

            float aspect = (float)tex.height / tex.width;
            SerializedObject so = new SerializedObject(itb);
            SetInt(so, "mImageTargetType", 3);            // 3 = From Image (runtime texture)
            SetObj(so, "mRuntimeTexture", tex);
            SetString(so, "mTrackableName", trackableName);
            SetFloat(so, "mWidth", width);
            SetFloat(so, "mHeight", width * aspect);
            SetFloat(so, "mAspectRatio", aspect);
            SerializedProperty init = so.FindProperty("mInitializedInEditor");   // what clicking the target would set
            if (init != null) init.boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(itb);
        }

        private static Component FindImageTarget(GameObject go)
        {
            foreach (Component c in go.GetComponents<Component>())
                if (c != null && c.GetType().Name == "ImageTargetBehaviour") return c;
            return null;
        }

        /// <summary>Runs Vuforia's Image Target inspector on the target, as if you had clicked it.</summary>
        private static void InitialiseInInspector(GameObject go)
        {
            Component itb = FindImageTarget(go);
            if (itb == null) return;
            Selection.activeGameObject = go;
            UnityEditor.Editor ed = UnityEditor.Editor.CreateEditor(itb);
            try
            {
                // Some Vuforia versions initialise in OnEnable, others on the first inspector draw.
                var rect = new Rect(0, 0, 400, 800);
                try { GUI.BeginGroup(rect); ed.OnInspectorGUI(); } catch { /* drawing outside a real GUI pass */ }
                finally { try { GUI.EndGroup(); } catch { } }
            }
            finally { Object.DestroyImmediate(ed); }
            EditorUtility.SetDirty(itb);
            Selection.activeGameObject = null;
        }

        private static bool IsInitialisedInEditor(GameObject go)
        {
            Component itb = FindImageTarget(go);
            if (itb == null) return false;
            SerializedProperty p = new SerializedObject(itb).FindProperty("mInitializedInEditor");
            return p != null && p.boolValue;
        }

        private static void SetInt(SerializedObject so, string name, int v)
        { SerializedProperty p = so.FindProperty(name); if (p == null) throw new System.Exception($"Vuforia field '{name}' not found."); p.intValue = v; }
        private static void SetFloat(SerializedObject so, string name, float v)
        { SerializedProperty p = so.FindProperty(name); if (p == null) throw new System.Exception($"Vuforia field '{name}' not found."); p.floatValue = v; }
        private static void SetString(SerializedObject so, string name, string v)
        { SerializedProperty p = so.FindProperty(name); if (p == null) throw new System.Exception($"Vuforia field '{name}' not found."); p.stringValue = v; }
        private static void SetObj(SerializedObject so, string name, Object v)
        { SerializedProperty p = so.FindProperty(name); if (p == null) throw new System.Exception($"Vuforia field '{name}' not found."); p.objectReferenceValue = v; }

        /// <summary>Vuforia needs marker textures readable and uncompressed, with no resizing.</summary>
        private static void ConfigureMarkerTextures()
        {
            foreach (WordDef def in Words)
            {
                string path = $"{Root}/Markers/marker_{def.id}.jpg";
                if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
                ti.isReadable = true;
                ti.mipmapEnabled = false;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.maxTextureSize = 2048;
                ti.SaveAndReimport();
            }
        }

        private static void BuildModelsQuiet()
        {
            _quiet = true;   // always rebuild so model changes are picked up
            try { BuildModels(); } finally { _quiet = false; }
        }

        private static void BuildManagersAndUIQuiet()
        {
            _quiet = true;
            try { BuildManagersAndUI(); } finally { _quiet = false; }
        }

        private static bool _quiet;
        private static void Info(string message)
        {
            if (!_quiet && !Application.isBatchMode) EditorUtility.DisplayDialog("ARLingo", message, "OK");
        }

        private static void AddSceneToBuildFirst(string path)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            list.Add(new EditorBuildSettingsScene(path, true));
            foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
                if (s.path != path) list.Add(new EditorBuildSettingsScene(s.path, false));   // keep labs listed but untick them
            EditorBuildSettings.scenes = list.ToArray();
        }

        // ------------------------------------------------------------------ helpers

        private static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}
