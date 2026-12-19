using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using TMPro;

namespace StudyUI
{
    // Canvas и все элементы создаются при запуске сцены.
    internal class ScreenLayout
    {
        static readonly Vector2 Mid = new Vector2(.5f, .5f);
        static readonly Color Ink = new Color32(11, 23, 32, 247);
        static readonly Color Snow = new Color32(241, 249, 251, 255);
        static readonly Color Ice = new Color32(103, 226, 231, 255);
        static readonly Color Amber = new Color32(255, 200, 107, 255);
        readonly RectTransform canvas;
        readonly Font font;
        readonly TMP_FontAsset tmpFont;

        public ScreenLayout()
        {
            var root = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = root.GetComponent<RectTransform>();
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;
            root.AddComponent<AspectFit>();
            if (EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            // Проект может ещё не содержать TMP Essentials.
            if (Resources.Load<TMP_Settings>("TMP Settings") != null &&
                TMP_Settings.defaultFontAsset != null &&
                TMP_Settings.defaultFontAsset.HasCharacter('Я') &&
                TMP_Settings.defaultFontAsset.HasCharacter('ё'))
                tmpFont = TMP_Settings.defaultFontAsset;
        }

        internal class Label
        {
            readonly TMP_Text tmp;
            readonly Text text;
            public Label(TMP_Text a, Text b) { tmp = a; text = b; }
            public void Set(string value)
            {
                if (tmp != null) tmp.text = value;
                else text.text = value;
            }
        }

        static RectTransform Rect(Transform parent, string name, float x, float y,
            float w, float h, Vector2? anchor = null)
        {
            var t = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent, false);
            t.anchorMin = t.anchorMax = t.pivot = anchor ?? Mid;
            t.sizeDelta = new Vector2(w, h);
            t.anchoredPosition = new Vector2(x, y);
            return t;
        }

        static RectTransform Panel(Transform parent, string name, float x, float y,
            float w, float h, Color color, Vector2? anchor = null)
        {
            var rect = Rect(parent, name, x, y, w, h, anchor);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        static RectTransform Cover(Transform parent, string name, float opacity)
        {
            var r = Panel(parent, name, 0, 0, 0, 0, new Color(.012f,.04f,.07f,opacity));
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        Label Caption(Transform parent, string name, string value, float y, int size,
            float width, Color color, bool bold = false)
        {
            var t = Rect(parent, name, 0, y, width, size * 1.6f);
            if (tmpFont != null)
            {
                var a = t.gameObject.AddComponent<TextMeshProUGUI>();
                a.font = tmpFont;
                a.fontSize = size;
                a.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
                a.alignment = TextAlignmentOptions.Center;
                a.color = color;
                a.raycastTarget = false;
                a.text = value;
                return new Label(a, null);
            }
            var b = t.gameObject.AddComponent<Text>();
            b.font = font;
            b.fontSize = size;
            b.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            b.alignment = TextAnchor.MiddleCenter;
            b.color = color;
            b.raycastTarget = false;
            b.text = value;
            return new Label(null, b);
        }

        void ActionButton(Transform parent, string name, string title, float y, UnityAction action, bool primary = false)
        {
            var r = Panel(parent, name, 0, y, 426, 74, Color.white);
            var image = r.GetComponent<Image>();
            image.raycastTarget = true;
            var button = r.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var c = button.colors;
            c.normalColor = primary ? Ice : new Color32(37, 58, 72, 255);
            c.highlightedColor = primary ? Snow : new Color32(56, 88, 102, 255);
            c.selectedColor = c.highlightedColor;
            c.pressedColor = primary ? Amber : new Color32(22, 44, 58, 255);
            c.fadeDuration = .08f;
            button.colors = c;
            button.onClick.AddListener(action);
            Caption(r, "Label", title, 0, 30, 410, primary ? Ink : Snow, true);
        }

        public void BuildMenu(UnityAction play, UnityAction exit)
        {
            var shade = Cover(canvas, "MainMenu", .69f);
            var logo = Rect(shade, "TitleGroup", 0, -42, 720, 240, new Vector2(.5f,1));
            Panel(logo, "Crystal", 0, 70, 34, 34, Ice).localRotation = Quaternion.Euler(0,0,45);
            Caption(logo, "Title", "Хрустальные своды", -12, 62, 760, Snow, true);
            Panel(logo, "Rule", 0, -79, 100, 3, Amber);
            ActionButton(shade, "PlayButton", "Играть", 26, play, true);
            ActionButton(shade, "ExitButton", "Выход", -66, exit);
        }

        public GameObject BuildHud(out Label counter, out Label timer)
        {
            var hud = Rect(canvas, "HUD", 0, 0, 0, 0);
            hud.anchorMin = Vector2.zero;
            hud.anchorMax = Vector2.one;
            var left = Panel(hud, "Crystals", 36, -32, 340, 76, Ink, new Vector2(0,1));
            var right = Panel(hud, "Time", -36, -32, 174, 76, Ink, Vector2.one);
            Panel(left, "Accent", -167, 0, 6, 76, Ice);
            Panel(right, "Accent", 84, 0, 6, 76, Amber);
            counter = Caption(left, "CrystalsText", "Кристаллы: 0 / 3", 0, 30, 328, Snow, true);
            timer = Caption(right, "TimerText", "00:00", 0, 34, 160, Amber, true);
            return hud.gameObject;
        }

        public GameObject BuildPause(UnityAction resume, UnityAction restart, UnityAction menu)
        {
            var shade = Cover(canvas, "PausePanel", .63f);
            var w = Panel(shade, "Window", 0, 0, 570, 486, Ink);
            Panel(w, "Accent", 0, 240, 570, 6, Ice);
            Caption(w, "Title", "Пауза", 151, 52, 520, Snow, true);
            ActionButton(w, "ResumeButton", "Продолжить", 42, resume, true);
            ActionButton(w, "RestartButton", "Заново", -50, restart);
            ActionButton(w, "MenuButton", "В меню", -142, menu);
            shade.gameObject.SetActive(false);
            return shade.gameObject;
        }

        public GameObject BuildFinish(UnityAction restart, UnityAction menu, out Label result)
        {
            var shade = Cover(canvas, "FinishPanel", .68f);
            var w = Panel(shade, "Window", 0, 0, 650, 442, Ink);
            Panel(w, "Accent", 0, 218, 650, 6, Amber);
            Caption(w, "Title", "Уровень пройден", 135, 48, 620, Snow, true);
            result = Caption(w, "Time", "", 59, 31, 625, Amber);
            ActionButton(w, "RestartButton", "Заново", -39, restart, true);
            ActionButton(w, "MenuButton", "В меню", -131, menu);
            shade.gameObject.SetActive(false);
            return shade.gameObject;
        }
    }
}
