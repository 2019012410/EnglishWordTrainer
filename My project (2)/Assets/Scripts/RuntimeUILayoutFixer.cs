using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EnglishWords
{
    /// <summary>
    /// Repairs scenes that were generated before RectTransform layout was fixed.
    /// This keeps Play mode usable even if the .unity files have not yet been
    /// regenerated through Tools > EnglishWords > Full Setup.
    /// </summary>
    public static class RuntimeUILayoutFixer
    {
        private const float HeaderHeight = 60f;
        private const float Gap = 10f;
        private const float ScrollbarWidth = 18f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Apply();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Apply();
        }

        public static void Apply()
        {
            EnsureMainCamera();
            EnsureEventSystem();

            foreach (Canvas canvas in Object.FindObjectsOfType<Canvas>())
            {
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    continue;

                var scaler = canvas.GetComponent<CanvasScaler>();
                if (scaler != null)
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(360, 640);
                    scaler.matchWidthOrHeight = 0.5f;
                }

                Transform root = canvas.transform;
                FixHeader(root.Find("Header"));
                FixKnownRootLayout(root);
                FixScrollViews(root);
                FixTextRects(root);
            }
        }

        private static void EnsureMainCamera()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                var cameraObj = new GameObject("Main Camera");
                cameraObj.tag = "MainCamera";
                camera = cameraObj.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = Color.black;
                camera.orthographic = true;
                camera.orthographicSize = 5f;
            }

            if (camera.GetComponent<AudioSource>() == null)
                camera.gameObject.AddComponent<AudioSource>();

            if (Object.FindObjectOfType<AudioListener>() == null && camera.GetComponent<AudioListener>() == null)
                camera.gameObject.AddComponent<AudioListener>();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
                return;

            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static void FixKnownRootLayout(Transform root)
        {
            Transform buttonPanel = root.Find("ButtonPanel");
            Transform mainDropdown = root.Find("MainDropdown");
            Transform togglePanel = root.Find("TogglePanel");
            Transform startButton = root.Find("StartButton");
            Transform progressBar = root.Find("ProgressBar");
            Transform mainPanel = root.Find("MainPanel");
            Transform settingsPanel = root.Find("SettingsPanel");

            if (buttonPanel != null)
            {
                CenterFixed(buttonPanel as RectTransform, 190, 320, -20);
                ConfigureVerticalPanel(buttonPanel, 12, TextAnchor.MiddleCenter);
                foreach (Transform child in buttonPanel)
                    FixButtonLike(child, 180, 50);
            }

            if (settingsPanel != null)
            {
                FillBelowHeader(settingsPanel as RectTransform);
                ConfigureVerticalPanel(settingsPanel, 12, TextAnchor.UpperCenter);
            }

            if (mainDropdown != null)
            {
                AnchorTopStretch(mainDropdown as RectTransform, HeaderHeight + Gap, 40);
                FixDropdown(mainDropdown);
                if (mainPanel != null)
                    Stretch(mainPanel as RectTransform, 10, 10, HeaderHeight + 60, 10);
            }
            else if (togglePanel != null)
            {
                AnchorTopStretch(togglePanel as RectTransform, HeaderHeight + Gap, 44);
                ConfigureHorizontalPanel(togglePanel);
                if (startButton != null)
                {
                    AnchorBottomStretch(startButton as RectTransform, 10, 50);
                    FixButtonLike(startButton, -1, 50);
                }
                if (mainPanel != null)
                    Stretch(mainPanel as RectTransform, 10, 10, HeaderHeight + 64, 70);
            }
            else if (progressBar != null)
            {
                AnchorTopStretch(progressBar as RectTransform, HeaderHeight + Gap, 12);
                if (mainPanel != null)
                {
                    Stretch(mainPanel as RectTransform, 10, 10, HeaderHeight + 30, 10);
                    ConfigureVerticalPanel(mainPanel, 6, TextAnchor.UpperCenter);
                    foreach (Transform child in mainPanel)
                        FixButtonLike(child, -1, child.GetSiblingIndex() == 0 ? 58 : 46);
                }
            }
            else if (mainPanel != null)
            {
                FillBelowHeader(mainPanel as RectTransform);
            }
        }

        private static void FixHeader(Transform header)
        {
            if (header == null)
                return;

            AnchorTop(header as RectTransform, HeaderHeight);

            var image = header.GetComponent<Image>() ?? header.gameObject.AddComponent<Image>();
            image.color = new Color(0.12f, 0.16f, 0.20f, 0.95f);

            var layout = header.GetComponent<HorizontalLayoutGroup>() ?? header.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8;
            layout.padding = new RectOffset(8, 8, 5, 5);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            Transform left = header.Find("HLButton");
            Transform title = header.Find("HText");
            Transform right = header.Find("HRButton");

            if (left != null)
                SetLayout(left, 50, 50, 0);
            if (title != null)
            {
                SetLayout(title, -1, 50, 1);
                var text = title.GetComponent<Text>();
                if (text != null)
                {
                    text.color = Color.white;
                    text.fontSize = Mathf.Max(text.fontSize, 18);
                    text.fontStyle = FontStyle.Bold;
                }
            }
            if (right != null)
                SetLayout(right, 50, 50, 0);

            FixButtonLike(left, 50, 50);
            FixButtonLike(right, 50, 50);
        }

        private static void FixScrollViews(Transform root)
        {
            foreach (ScrollRect scrollRect in root.GetComponentsInChildren<ScrollRect>(true))
            {
                Transform scroll = scrollRect.transform;
                if (scroll.name == "Scroll View")
                    FillParent(scroll as RectTransform);

                Transform viewport = scroll.Find("Viewport");
                if (viewport != null)
                {
                    Stretch(viewport as RectTransform, 0, ScrollbarWidth, 0, 0);
                    scrollRect.viewport = viewport as RectTransform;
                }

                Transform content = viewport != null ? viewport.Find("Content") : scroll.Find("Content");
                if (content != null)
                {
                    AnchorContent(content as RectTransform);
                    var layout = content.GetComponent<VerticalLayoutGroup>() ?? content.gameObject.AddComponent<VerticalLayoutGroup>();
                    layout.spacing = 4;
                    layout.padding = new RectOffset(6, 6, 6, 6);
                    layout.childAlignment = TextAnchor.UpperCenter;
                    layout.childControlWidth = true;
                    layout.childControlHeight = true;
                    layout.childForceExpandWidth = true;
                    layout.childForceExpandHeight = false;
                    scrollRect.content = content as RectTransform;
                }

                Transform scrollbar = scroll.Find("Scrollbar Vertical");
                if (scrollbar != null)
                    AnchorRight(scrollbar as RectTransform, ScrollbarWidth);
            }
        }

        private static void FixTextRects(Transform root)
        {
            foreach (Text text in root.GetComponentsInChildren<Text>(true))
            {
                if (text.transform.parent == null)
                    continue;

                string parentName = text.transform.parent.name;
                if (text.name == "Text" || text.name == "Label" || parentName.StartsWith("Btn") || parentName.EndsWith("Button"))
                    FillParent(text.transform as RectTransform);
            }
        }

        private static void FixButtonLike(Transform target, int preferredWidth, int preferredHeight)
        {
            if (target == null)
                return;

            if (preferredWidth > 0 || preferredHeight > 0)
                SetLayout(target, preferredWidth, preferredHeight, 0);

            Image image = target.GetComponent<Image>();
            if (image != null && image.color.a <= 0.01f)
                image.color = new Color(0.86f, 0.88f, 0.97f);

            Text text = target.GetComponentInChildren<Text>(true);
            if (text != null)
            {
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.black;
                FillParent(text.transform as RectTransform);
            }
        }

        private static void FixDropdown(Transform target)
        {
            Text label = target.Find("Label")?.GetComponent<Text>();
            if (label != null)
            {
                label.alignment = TextAnchor.MiddleLeft;
                Stretch(label.transform as RectTransform, 10, 32, 0, 0);
            }
        }

        private static void ConfigureVerticalPanel(Transform target, int spacing, TextAnchor alignment)
        {
            var layout = target.GetComponent<VerticalLayoutGroup>() ?? target.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
        }

        private static void ConfigureHorizontalPanel(Transform target)
        {
            var layout = target.GetComponent<HorizontalLayoutGroup>() ?? target.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8;
            layout.padding = new RectOffset(8, 8, 4, 4);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }

        private static void SetLayout(Transform target, int preferredWidth, int preferredHeight, float flexibleWidth)
        {
            var element = target.GetComponent<LayoutElement>() ?? target.gameObject.AddComponent<LayoutElement>();
            if (preferredWidth > 0)
                element.preferredWidth = preferredWidth;
            if (preferredHeight > 0)
            {
                element.minHeight = preferredHeight;
                element.preferredHeight = preferredHeight;
            }
            element.flexibleWidth = flexibleWidth;
        }

        private static void AnchorTop(RectTransform rt, float height)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(0, height);
        }

        private static void AnchorTopStretch(RectTransform rt, float top, float height)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -top);
            rt.sizeDelta = new Vector2(-20, height);
        }

        private static void AnchorBottomStretch(RectTransform rt, float bottom, float height)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.anchoredPosition = new Vector2(0, bottom);
            rt.sizeDelta = new Vector2(-20, height);
        }

        private static void FillBelowHeader(RectTransform rt)
        {
            Stretch(rt, 10, 10, HeaderHeight + Gap, 10);
        }

        private static void FillParent(RectTransform rt)
        {
            Stretch(rt, 0, 0, 0, 0);
        }

        private static void Stretch(RectTransform rt, float left, float right, float top, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void CenterFixed(RectTransform rt, float width, float height, float y)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, y);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void AnchorContent(RectTransform rt)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }

        private static void AnchorRight(RectTransform rt, float width)
        {
            rt.anchorMin = new Vector2(1, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(1, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, 0);
        }
    }
}
