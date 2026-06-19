using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EnglishWords.Editor
{
    /// <summary>
    /// One-click project setup for the EnglishWords trainer.
    /// Generates scenes with explicit RectTransform layout so UI does not
    /// collapse to Unity's default centered 100x100 rectangles.
    /// </summary>
    public static class FullSetup
    {
        private const string SourceAssets = "EnglishWordsAssets";
        private const string SceneDir = "Assets/Scenes/";
        private const string PrefabDir = "Assets/Resources/Prefabs/";
        private const float HeaderHeight = 60f;
        private const float ScrollbarWidth = 18f;

        private static readonly string[] SceneNames =
        {
            "S0Main",
            "S1Learn",
            "S2Control",
            "S7Control2",
            "S4Settings",
            "S5Results",
            "S6Learn2",
            "SHelp"
        };

        [MenuItem("Tools/EnglishWords/Full Setup (One Click)")]
        public static void RunFullSetup()
        {
            Debug.Log("======================================");
            Debug.Log(" EnglishWords -- Full Setup Started");
            Debug.Log("======================================");

            try
            {
                Step1_CopyResources();
                Step2_GenerateAllScenes();
                Step3_ConfigureBuildSettings();
                Step4_WireUpReferences();
                Step5_OpenMainScene();

                Debug.Log("======================================");
                Debug.Log(" Full Setup Complete! Press Play.");
                Debug.Log("======================================");
                EditorUtility.DisplayDialog(
                    "EnglishWords Setup",
                    "All setup steps completed.\n\n" +
                    "- Resources copied\n" +
                    "- Prefabs ensured\n" +
                    "- 8 scenes generated\n" +
                    "- Build settings configured\n" +
                    "- GameData references wired\n" +
                    "- S0Main scene open",
                    "OK");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Setup failed: {ex.Message}\n{ex.StackTrace}");
                EditorUtility.DisplayDialog(
                    "EnglishWords Setup -- Error",
                    $"Setup failed.\n\nError: {ex.Message}",
                    "OK");
            }
        }

        [MenuItem("Tools/EnglishWords/Step 1: Copy Resources", priority = 10)]
        public static void Step1_CopyResources()
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string srcBase = Path.GetFullPath(Path.Combine(projectRoot, "..", SourceAssets));
            string dstResources = Path.Combine(Application.dataPath, "Resources");
            string dstSprites = Path.Combine(Application.dataPath, "Sprites");

            if (!Directory.Exists(srcBase))
                srcBase = Path.GetFullPath(Path.Combine(projectRoot, SourceAssets));

            if (!Directory.Exists(srcBase))
                throw new DirectoryNotFoundException($"Cannot find {SourceAssets}. Searched: {srcBase}");

            int fileCount = 0;
            fileCount += CopyDir(Path.Combine(srcBase, "Resources", "Data"), Path.Combine(dstResources, "Data"));
            fileCount += CopyDir(Path.Combine(srcBase, "Resources", "Sounds"), Path.Combine(dstResources, "Sounds"));
            fileCount += CopyDir(Path.Combine(srcBase, "Sprites"), dstSprites);

            string helpSrc = Path.Combine(srcBase, "Resources", "help.txt");
            string helpDst = Path.Combine(dstResources, "help.txt");
            if (File.Exists(helpSrc))
            {
                Directory.CreateDirectory(dstResources);
                File.Copy(helpSrc, helpDst, true);
                fileCount++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[Step 1/5] Copied {fileCount} resource files.");
        }

        [MenuItem("Tools/EnglishWords/Step 2: Generate All Scenes", priority = 11)]
        public static void Step2_GenerateAllScenes()
        {
            Directory.CreateDirectory(SceneDir);

            for (int i = 0; i < SceneNames.Length; i++)
                GenerateScene(SceneNames[i], i);

            AssetDatabase.Refresh();
            Debug.Log("[Step 2/5] Generated all scenes.");
        }

        [MenuItem("Tools/EnglishWords/Step 3: Configure Build Settings", priority = 12)]
        public static void Step3_ConfigureBuildSettings()
        {
            var scenes = new EditorBuildSettingsScene[SceneNames.Length];
            for (int i = 0; i < SceneNames.Length; i++)
                scenes[i] = new EditorBuildSettingsScene(SceneDir + SceneNames[i] + ".unity", true);

            EditorBuildSettings.scenes = scenes;
            Debug.Log("[Step 3/5] Build Settings configured.");
        }

        [MenuItem("Tools/EnglishWords/Step 4: Wire Up References", priority = 13)]
        public static void Step4_WireUpReferences()
        {
            EnsureListPrefabs();

            string gameDataPath = "Assets/Resources/GameData.asset";
            DataScript gameData = AssetDatabase.LoadAssetAtPath<DataScript>(gameDataPath);
            if (gameData == null)
            {
                gameData = ScriptableObject.CreateInstance<DataScript>();
                Directory.CreateDirectory("Assets/Resources");
                AssetDatabase.CreateAsset(gameData, gameDataPath);
                AssetDatabase.SaveAssets();
            }

            for (int i = 0; i < SceneNames.Length; i++)
            {
                string scenePath = SceneDir + SceneNames[i] + ".unity";
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
                {
                    Debug.LogWarning($"Scene not found: {scenePath}");
                    continue;
                }

                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                foreach (var mb in GameObject.FindObjectsOfType<MonoBehaviour>(true))
                {
                    if (mb == null)
                        continue;

                    var so = new SerializedObject(mb);
                    WireObjectReference(so, "data", gameData);
                    WirePrefabField(so, mb, "mainButton", "MainButton");
                    WirePrefabField(so, mb, "mainToggle", "MainToggle");
                    WirePrefabField(so, mb, "resultItemPrefab", "ResultItem");
                    so.ApplyModifiedPropertiesWithoutUndo();
                }

                EditorSceneManager.SaveScene(scene);
            }

            AssetDatabase.Refresh();
            Debug.Log("[Step 4/5] References wired.");
        }

        [MenuItem("Tools/EnglishWords/Step 5: Open Main Scene", priority = 14)]
        public static void Step5_OpenMainScene()
        {
            EditorSceneManager.OpenScene(SceneDir + "S0Main.unity", OpenSceneMode.Single);
            Debug.Log("[Step 5/5] S0Main opened.");
        }

        private static void GenerateScene(string sceneName, int buildIndex)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = sceneName;

            BuildCamera();

            var canvasObj = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(360, 640);
            scaler.matchWidthOrHeight = 0.5f;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            BuildHeader(canvasObj.transform, GetTitleForScene(sceneName));

            var mainPanel = NewUI("MainPanel", canvasObj.transform);
            AnchorBelowHeader(mainPanel, HeaderHeight);

            switch (sceneName)
            {
                case "S0Main":
                    BuildMainBody(mainPanel.transform);
                    break;
                case "S1Learn":
                    BuildLearnBody(mainPanel.transform);
                    break;
                case "S2Control":
                    BuildControlBody(mainPanel.transform);
                    break;
                case "S7Control2":
                    BuildTestBody(mainPanel.transform);
                    break;
                case "S4Settings":
                    BuildSettingsBody(mainPanel.transform);
                    break;
                case "S5Results":
                    BuildScrollBody(mainPanel.transform, typeof(ResultsScript));
                    break;
                case "S6Learn2":
                    BuildScrollBody(mainPanel.transform, typeof(Learn2Script));
                    break;
                case "SHelp":
                    BuildScrollBody(mainPanel.transform, typeof(HelpScript));
                    break;
            }

            EditorSceneManager.SaveScene(scene, SceneDir + sceneName + ".unity");
            Debug.Log($"Created scene: {sceneName} ({buildIndex})");
        }

        private static void BuildCamera()
        {
            var cameraObj = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(AudioSource));
            cameraObj.tag = "MainCamera";
            var camera = cameraObj.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.orthographicSize = 5f;
        }

        private static HeaderScript BuildHeader(Transform canvasT, string title)
        {
            var headerObj = NewUI("Header", canvasT);
            AnchorTop(headerObj, HeaderHeight);
            headerObj.AddComponent<Image>().color = new Color(0.12f, 0.16f, 0.20f, 0.95f);

            var layout = headerObj.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8;
            layout.padding = new RectOffset(8, 8, 5, 5);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var header = headerObj.AddComponent<HeaderScript>();

            var leftButton = CreateButton("HLButton", headerObj.transform, "<", 18, new Color(0.78f, 0.82f, 0.86f));
            AddLE(leftButton.gameObject, 40, 0, 50, 50);

            var titleText = MakeText("HText", headerObj.transform, title, 18);
            titleText.color = Color.white;
            titleText.fontStyle = FontStyle.Bold;
            AddLE(titleText.gameObject, 40, 0, -1, 50, 1);

            var rightButton = CreateButton("HRButton", headerObj.transform, "x", 18, new Color(0.78f, 0.82f, 0.86f));
            AddLE(rightButton.gameObject, 40, 0, 50, 50);

            header.titleText = titleText;
            header.leftButton = leftButton;
            header.leftButtonLabel = leftButton.GetComponentInChildren<Text>();
            header.rightButton = rightButton;
            header.rightButtonLabel = rightButton.GetComponentInChildren<Text>();
            return header;
        }

        private static void BuildMainBody(Transform mainPanelT)
        {
            var outer = mainPanelT.gameObject.AddComponent<VerticalLayoutGroup>();
            outer.childAlignment = TextAnchor.MiddleCenter;
            outer.childControlWidth = false;
            outer.childControlHeight = false;
            outer.childForceExpandWidth = false;
            outer.childForceExpandHeight = false;

            var buttonPanel = NewUI("ButtonPanel", mainPanelT);
            AddLE(buttonPanel, 298, 0, 180, 298);
            var buttons = buttonPanel.AddComponent<VerticalLayoutGroup>();
            buttons.spacing = 12;
            buttons.childAlignment = TextAnchor.MiddleCenter;
            buttons.childControlWidth = true;
            buttons.childControlHeight = true;
            buttons.childForceExpandWidth = false;
            buttons.childForceExpandHeight = false;

            var mainScript = buttonPanel.AddComponent<MainScript>();
            string[] labels = { "Learn", "Control", "Results", "Settings", "Help" };
            foreach (string label in labels)
            {
                var button = CreateButton($"Btn{label}", buttonPanel.transform, label, 16, new Color(0.86f, 0.88f, 0.97f));
                AddLE(button.gameObject, 50, 0, 180, 50);

                if (label == "Learn") mainScript.learnButton = button;
                else if (label == "Control") mainScript.controlButton = button;
                else if (label == "Results") mainScript.resultsButton = button;
                else if (label == "Settings") mainScript.settingsButton = button;
                else if (label == "Help") mainScript.helpButton = button;
            }
        }

        private static void BuildLearnBody(Transform mainPanelT)
        {
            ConfigureMainPanelVertical(mainPanelT, 10);

            var dropdownObj = CreateDropdown("MainDropdown", mainPanelT, new[] { "Level 1", "Level 2", "Level 3", "Level 4" });
            AddLE(dropdownObj, 40, 0, -1, 40);

            BuildScrollView(mainPanelT, typeof(LearnScript));
        }

        private static void BuildControlBody(Transform mainPanelT)
        {
            ConfigureMainPanelVertical(mainPanelT, 8);

            var togglePanel = NewUI("TogglePanel", mainPanelT);
            AddLE(togglePanel, 44, 0, -1, 44);
            var group = togglePanel.AddComponent<ToggleGroup>();
            var row = togglePanel.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 8;
            row.padding = new RectOffset(8, 8, 4, 4);
            row.childAlignment = TextAnchor.MiddleCenter;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = true;
            row.childForceExpandHeight = false;

            string[] types = { "En-Ru", "Ru-En", "Au-Ru" };
            for (int i = 0; i < types.Length; i++)
            {
                var toggle = CreateToggle($"Toggle{i}", togglePanel.transform, types[i]);
                toggle.group = group;
                AddLE(toggle.gameObject, 34, 0, -1, 34, 1);
            }

            BuildScrollView(mainPanelT, typeof(ControlScript));

            var startButton = CreateButton("StartButton", mainPanelT, "Start Test", 18, new Color(0.45f, 0.72f, 0.45f));
            AddLE(startButton.gameObject, 50, 0, -1, 50);
        }

        private static void BuildTestBody(Transform mainPanelT)
        {
            ConfigureMainPanelVertical(mainPanelT, 8);

            var progress = NewUI("ProgressBar", mainPanelT);
            AddLE(progress, 12, 0, -1, 12);
            var image = progress.AddComponent<Image>();
            image.color = new Color(0.25f, 0.75f, 0.35f);
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;

            var buttonPanel = NewUI("TestButtonPanel", mainPanelT);
            AddLE(buttonPanel, 100, 1, -1, -1, 1);
            var layout = buttonPanel.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;
            buttonPanel.AddComponent<Control2Script>();

            for (int i = 0; i < 6; i++)
            {
                var button = CreateButton(
                    $"Btn{i}",
                    buttonPanel.transform,
                    "",
                    14,
                    i == 0 ? new Color(0.92f, 0.90f, 0.66f) : new Color(0.92f, 0.92f, 0.94f));
                AddLE(button.gameObject, i == 0 ? 58 : 46, 1, -1, i == 0 ? 58 : 46);
            }
        }

        private static void BuildSettingsBody(Transform mainPanelT)
        {
            ConfigureMainPanelVertical(mainPanelT, 12);
            var settings = mainPanelT.gameObject.AddComponent<SettingsScript>();

            var audio = CreateToggle("AudioEnRuToggle", mainPanelT, "Auto-play audio in En-Ru tests");
            AddLE(audio.gameObject, 42, 0, -1, 42);
            settings.audioEnRuToggle = audio;

            var dropdownObj = CreateDropdown("TopicsDisplayDropdown", mainPanelT, new[] { "Full topic name", "Russian name", "English name" });
            AddLE(dropdownObj, 40, 0, -1, 40);
            settings.topicsDisplayDropdown = dropdownObj.GetComponent<Dropdown>();

            var valueText = MakeText("FontSizeValue", mainPanelT, "Font Size: 9", 14);
            valueText.color = Color.white;
            AddLE(valueText.gameObject, 28, 0, -1, 28);
            settings.fontSizeValue = valueText;

            var sliderObj = CreateSlider("FontSizeSlider", mainPanelT);
            AddLE(sliderObj, 34, 0, -1, 34);
            settings.fontSizeSlider = sliderObj.GetComponent<Slider>();
        }

        private static void BuildScrollBody(Transform mainPanelT, System.Type contentScript)
        {
            ConfigureMainPanelVertical(mainPanelT, 0);
            BuildScrollView(mainPanelT, contentScript);
        }

        private static GameObject BuildScrollView(Transform parent, System.Type contentScript)
        {
            var scrollView = NewUI("Scroll View", parent);
            AddLE(scrollView, 100, 1, -1, -1, 1);
            scrollView.AddComponent<Image>().color = new Color(0.96f, 0.96f, 0.96f);
            var scrollRect = scrollView.AddComponent<ScrollRect>();

            var viewport = NewUI("Viewport", scrollView.transform);
            Stretch(viewport, 0, ScrollbarWidth, 0, 0);
            viewport.AddComponent<Image>().color = Color.white;
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            scrollRect.viewport = RT(viewport);

            var content = NewUI("Content", viewport.transform);
            AnchorTopStretch(content);
            var layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 4;
            layout.padding = new RectOffset(6, 6, 6, 6);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scrollRect.content = RT(content);

            if (contentScript == typeof(HelpScript))
            {
                var text = content.AddComponent<Text>();
                text.font = BuiltinFont();
                text.fontSize = 14;
                text.color = Color.black;
                text.alignment = TextAnchor.UpperLeft;
                text.horizontalOverflow = HorizontalWrapMode.Wrap;
                text.verticalOverflow = VerticalWrapMode.Overflow;
                var help = content.AddComponent<HelpScript>();
                help.scrollRect = scrollRect;
                help.contentText = text;
            }
            else if (contentScript != null)
            {
                content.AddComponent(contentScript);
            }

            var scrollbarObj = NewUI("Scrollbar Vertical", scrollView.transform);
            AnchorRight(scrollbarObj, ScrollbarWidth);
            var scrollbarImage = scrollbarObj.AddComponent<Image>();
            scrollbarImage.color = new Color(0.88f, 0.88f, 0.88f);
            var scrollbar = scrollbarObj.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            var slidingArea = NewUI("Sliding Area", scrollbarObj.transform);
            Stretch(slidingArea, 2, 2, 2, 2);

            var handle = NewUI("Handle", slidingArea.transform);
            FillParent(handle);
            handle.AddComponent<Image>().color = new Color(0.42f, 0.42f, 0.42f);
            scrollbar.handleRect = RT(handle);
            scrollRect.verticalScrollbar = scrollbar;
            scrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            scrollRect.horizontal = false;

            return content;
        }

        private static Button CreateButton(string name, Transform parent, string label, int fontSize, Color color)
        {
            var obj = NewUI(name, parent);
            var image = obj.AddComponent<Image>();
            image.color = color;
            var button = obj.AddComponent<Button>();
            button.targetGraphic = image;
            var text = MakeText("Text", obj.transform, label, fontSize);
            text.color = Color.black;
            return button;
        }

        private static Toggle CreateToggle(string name, Transform parent, string label)
        {
            var obj = NewUI(name, parent);
            var background = obj.AddComponent<Image>();
            background.color = new Color(0.90f, 0.90f, 0.94f);
            var toggle = obj.AddComponent<Toggle>();
            toggle.targetGraphic = background;

            var checkmark = NewUI("Checkmark", obj.transform);
            AnchorLeft(checkmark, 22, 22, 6);
            checkmark.AddComponent<Image>().color = new Color(0.12f, 0.45f, 0.80f);
            toggle.graphic = checkmark.GetComponent<Image>();

            var text = MakeText("Label", obj.transform, label, 13);
            Stretch(text.gameObject, 32, 6, 0, 0);
            text.alignment = TextAnchor.MiddleLeft;
            text.color = Color.black;
            return toggle;
        }

        private static GameObject CreateDropdown(string name, Transform parent, string[] options)
        {
            var obj = NewUI(name, parent);
            obj.AddComponent<Image>().color = new Color(0.90f, 0.92f, 0.96f);
            var dropdown = obj.AddComponent<Dropdown>();

            var label = MakeText("Label", obj.transform, options.Length > 0 ? options[0] : "", 14);
            Stretch(label.gameObject, 10, 32, 0, 0);
            label.alignment = TextAnchor.MiddleLeft;
            dropdown.captionText = label;

            var arrow = MakeText("Arrow", obj.transform, "v", 14);
            AnchorRight(arrow.gameObject, 28);
            dropdown.options.Clear();
            foreach (string option in options)
                dropdown.options.Add(new Dropdown.OptionData(option));

            var template = NewUI("Template", obj.transform);
            template.SetActive(false);
            AnchorBelow(template, 150);
            template.AddComponent<Image>().color = Color.white;
            var scroll = template.AddComponent<ScrollRect>();

            var viewport = NewUI("Viewport", template.transform);
            FillParent(viewport);
            viewport.AddComponent<Image>().color = Color.white;
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            scroll.viewport = RT(viewport);

            var content = NewUI("Content", viewport.transform);
            AnchorTopStretch(content);
            content.AddComponent<VerticalLayoutGroup>().childControlHeight = true;
            content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = RT(content);

            var item = CreateToggle("Item", content.transform, "Option");
            AddLE(item.gameObject, 28, 0, -1, 28);
            dropdown.template = RT(template);
            dropdown.itemText = item.GetComponentInChildren<Text>();
            dropdown.itemImage = item.GetComponent<Image>();
            return obj;
        }

        private static GameObject CreateSlider(string name, Transform parent)
        {
            var obj = NewUI(name, parent);
            var slider = obj.AddComponent<Slider>();
            slider.minValue = 7;
            slider.maxValue = 14;
            slider.wholeNumbers = true;
            slider.value = 9;

            var background = NewUI("Background", obj.transform);
            Stretch(background, 8, 8, 12, 12);
            background.AddComponent<Image>().color = new Color(0.72f, 0.72f, 0.72f);

            var fillArea = NewUI("Fill Area", obj.transform);
            Stretch(fillArea, 8, 8, 12, 12);
            var fill = NewUI("Fill", fillArea.transform);
            FillParent(fill);
            fill.AddComponent<Image>().color = new Color(0.25f, 0.50f, 0.85f);
            slider.fillRect = RT(fill);

            var handleArea = NewUI("Handle Slide Area", obj.transform);
            Stretch(handleArea, 8, 8, 5, 5);
            var handle = NewUI("Handle", handleArea.transform);
            CenterFixed(handle, 20, 24);
            handle.AddComponent<Image>().color = Color.white;
            slider.handleRect = RT(handle);
            slider.targetGraphic = handle.GetComponent<Image>();
            return obj;
        }

        private static void EnsureListPrefabs()
        {
            Directory.CreateDirectory(PrefabDir);
            EnsureButtonPrefab("MainButton", new Color(0.86f, 0.88f, 0.97f), 15);
            EnsureButtonPrefab("ResultItem", new Color(0.94f, 0.94f, 0.94f), 13);
            EnsureTogglePrefab("MainToggle");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureButtonPrefab(string name, Color color, int fontSize)
        {
            string path = PrefabDir + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;

            var button = CreateButton(name, null, name, fontSize, color);
            AddLE(button.gameObject, 42, 0, -1, 42);
            button.gameObject.AddComponent<MainButtonScript>();
            PrefabUtility.SaveAsPrefabAsset(button.gameObject, path);
            Object.DestroyImmediate(button.gameObject);
        }

        private static void EnsureTogglePrefab(string name)
        {
            string path = PrefabDir + name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
                return;

            var toggle = CreateToggle(name, null, name);
            AddLE(toggle.gameObject, 38, 0, -1, 38);
            toggle.gameObject.AddComponent<MainToggleScript>();
            PrefabUtility.SaveAsPrefabAsset(toggle.gameObject, path);
            Object.DestroyImmediate(toggle.gameObject);
        }

        private static void ConfigureMainPanelVertical(Transform mainPanelT, int spacing)
        {
            var layout = mainPanelT.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        private static GameObject NewUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null)
                go.transform.SetParent(parent, false);
            return go;
        }

        private static Text MakeText(string name, Transform parent, string content, int fontSize)
        {
            var go = NewUI(name, parent);
            FillParent(go);
            var text = go.AddComponent<Text>();
            text.text = content;
            text.font = BuiltinFont();
            text.fontSize = fontSize;
            text.color = Color.black;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static Font BuiltinFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static RectTransform RT(GameObject go)
        {
            return go.GetComponent<RectTransform>();
        }

        private static void AddLE(GameObject go, int minH = 30, float flexH = 0, int preferredW = -1, int preferredH = -1, float flexW = 0)
        {
            var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
            le.minHeight = minH;
            le.flexibleHeight = flexH;
            le.flexibleWidth = flexW;
            if (preferredW > 0)
                le.preferredWidth = preferredW;
            if (preferredH > 0)
                le.preferredHeight = preferredH;
        }

        private static void FillParent(GameObject go)
        {
            Stretch(go, 0, 0, 0, 0);
        }

        private static void Stretch(GameObject go, float left, float right, float top, float bottom)
        {
            var rt = RT(go);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            rt.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void AnchorTop(GameObject go, float height)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, height);
        }

        private static void AnchorBelowHeader(GameObject go, float headerHeight)
        {
            var rt = RT(go);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = new Vector2(0, -headerHeight);
            rt.pivot = new Vector2(0.5f, 0.5f);
        }

        private static void AnchorTopStretch(GameObject go)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }

        private static void AnchorRight(GameObject go, float width)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(1, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, 0);
        }

        private static void AnchorLeft(GameObject go, float width, float height, float left)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(0, 0.5f);
            rt.anchorMax = new Vector2(0, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = new Vector2(left, 0);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void AnchorBelow(GameObject go, float height)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, 0);
            rt.sizeDelta = new Vector2(0, height);
        }

        private static void CenterFixed(GameObject go, float width, float height)
        {
            var rt = RT(go);
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void WireObjectReference(SerializedObject so, string fieldName, Object value)
        {
            var prop = so.FindProperty(fieldName);
            if (prop != null && prop.propertyType == SerializedPropertyType.ObjectReference)
                prop.objectReferenceValue = value;
        }

        private static void WirePrefabField(SerializedObject so, MonoBehaviour mb, string fieldName, string prefabName)
        {
            var prop = so.FindProperty(fieldName);
            if (prop == null || prop.propertyType != SerializedPropertyType.ObjectReference || prop.objectReferenceValue != null)
                return;

            string[] guids = AssetDatabase.FindAssets(prefabName + " t:GameObject");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (prefab == null)
                    continue;

                var targetType = GetFieldType(mb, fieldName);
                if (targetType == null)
                    continue;

                var comp = prefab.GetComponent(targetType);
                if (comp != null)
                {
                    prop.objectReferenceValue = comp;
                    return;
                }
            }
        }

        private static System.Type GetFieldType(MonoBehaviour mb, string fieldName)
        {
            var field = mb.GetType().GetField(
                fieldName,
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            return field?.FieldType;
        }

        private static string GetTitleForScene(string sceneName)
        {
            if (sceneName == "S0Main") return "English Words";
            if (sceneName == "S1Learn") return "Learn - Topics";
            if (sceneName == "S2Control") return "Control - Setup";
            if (sceneName == "S7Control2") return "Test";
            if (sceneName == "S4Settings") return "Settings";
            if (sceneName == "S5Results") return "Results";
            if (sceneName == "S6Learn2") return "Words";
            if (sceneName == "SHelp") return "Help";
            return sceneName;
        }

        private static int CopyDir(string src, string dst)
        {
            if (!Directory.Exists(src))
                return 0;

            Directory.CreateDirectory(dst);
            int count = 0;

            foreach (string file in Directory.GetFiles(src))
            {
                string name = Path.GetFileName(file);
                if (name.EndsWith(".meta"))
                    continue;

                File.Copy(file, Path.Combine(dst, name), true);
                count++;
            }

            foreach (string dir in Directory.GetDirectories(src))
                count += CopyDir(dir, Path.Combine(dst, Path.GetFileName(dir)));

            return count;
        }
    }
}
