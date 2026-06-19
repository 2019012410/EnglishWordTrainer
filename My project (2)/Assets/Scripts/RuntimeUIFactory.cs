using UnityEngine;
using UnityEngine.UI;

namespace EnglishWords
{
    public static class RuntimeUIFactory
    {
        public static DialogWindowScript CreateDialogWindow()
        {
            var canvasObj = new GameObject("RuntimeDialogCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;

            var scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(360, 640);
            scaler.matchWidthOrHeight = 0.5f;

            var panel = NewUI("DialogPanel", canvasObj.transform);
            Stretch(panel.GetComponent<RectTransform>(), 0, 0, 0, 0);
            panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

            var window = NewUI("DialogWindow", panel.transform);
            Center(window.GetComponent<RectTransform>(), 320, 380);
            window.AddComponent<Image>().color = new Color(0.96f, 0.96f, 0.98f);
            var layout = window.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            Text title = AddText(window.transform, "Title", "", 18, TextAnchor.MiddleCenter);
            title.fontStyle = FontStyle.Bold;
            AddLayout(title.gameObject, 36);

            Text body = AddText(window.transform, "Body", "", 14, TextAnchor.UpperLeft);
            body.verticalOverflow = VerticalWrapMode.Overflow;
            AddLayout(body.gameObject, 250, 1);

            var buttonRow = NewUI("ButtonRow", window.transform);
            AddLayout(buttonRow, 42);
            var rowLayout = buttonRow.AddComponent<HorizontalLayoutGroup>();
            rowLayout.spacing = 8;
            rowLayout.childAlignment = TextAnchor.MiddleCenter;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = true;
            rowLayout.childForceExpandHeight = false;

            Button okButton = CreateDialogButton(buttonRow.transform, "OK");
            Button cancelButton = CreateDialogButton(buttonRow.transform, "Cancel");
            cancelButton.gameObject.SetActive(false);

            var dialog = canvasObj.AddComponent<DialogWindowScript>();
            dialog.dialogPanel = panel;
            dialog.titleText = title;
            dialog.bodyText = body;
            dialog.okButton = okButton;
            dialog.cancelButton = cancelButton;
            panel.SetActive(false);
            return dialog;
        }

        public static Button CreateListButton(Transform parent, string text)
        {
            var obj = NewUI("RuntimeListButton", parent);
            obj.AddComponent<Image>().color = new Color(0.86f, 0.88f, 0.97f);
            var button = obj.AddComponent<Button>();
            AddLayout(obj, 42);
            AddText(obj.transform, "Text", text, 14, TextAnchor.MiddleCenter);
            return button;
        }

        public static Toggle CreateListToggle(Transform parent, string text)
        {
            var obj = NewUI("RuntimeListToggle", parent);
            obj.AddComponent<Image>().color = new Color(0.90f, 0.90f, 0.94f);
            var toggle = obj.AddComponent<Toggle>();
            AddLayout(obj, 38);

            var checkmark = NewUI("Checkmark", obj.transform);
            var checkRt = checkmark.GetComponent<RectTransform>();
            checkRt.anchorMin = new Vector2(0, 0.5f);
            checkRt.anchorMax = new Vector2(0, 0.5f);
            checkRt.pivot = new Vector2(0, 0.5f);
            checkRt.anchoredPosition = new Vector2(8, 0);
            checkRt.sizeDelta = new Vector2(22, 22);
            toggle.graphic = checkmark.AddComponent<Image>();
            toggle.graphic.color = new Color(0.12f, 0.45f, 0.80f);

            Text label = AddText(obj.transform, "Label", text, 13, TextAnchor.MiddleLeft);
            Stretch(label.GetComponent<RectTransform>(), 36, 6, 0, 0);
            return toggle;
        }

        private static Button CreateDialogButton(Transform parent, string text)
        {
            var obj = NewUI(text + "Button", parent);
            obj.AddComponent<Image>().color = new Color(0.82f, 0.86f, 0.94f);
            var button = obj.AddComponent<Button>();
            AddLayout(obj, 38, 1);
            AddText(obj.transform, "Text", text, 14, TextAnchor.MiddleCenter);
            return button;
        }

        private static GameObject NewUI(string name, Transform parent)
        {
            var obj = new GameObject(name, typeof(RectTransform));
            obj.transform.SetParent(parent, false);
            return obj;
        }

        private static Text AddText(Transform parent, string name, string content, int fontSize, TextAnchor alignment)
        {
            var obj = NewUI(name, parent);
            Stretch(obj.GetComponent<RectTransform>(), 0, 0, 0, 0);
            var text = obj.AddComponent<Text>();
            text.text = content;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = Color.black;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static void AddLayout(GameObject obj, int height, float flexibleHeight = 0)
        {
            var layout = obj.AddComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
            layout.flexibleHeight = flexibleHeight;
            layout.flexibleWidth = 1;
        }

        private static void Stretch(RectTransform rt, float left, float right, float top, float bottom)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private static void Center(RectTransform rt, float width, float height)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, height);
        }
    }
}
