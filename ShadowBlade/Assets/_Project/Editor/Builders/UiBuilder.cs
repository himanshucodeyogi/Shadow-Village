using Game.Audio;
using Game.Core;
using Game.Player.Skills;
using Game.Save;
using Game.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using static Game.Editor.Builders.BuildUtil;

namespace Game.Editor.Builders
{
    /// <summary>
    /// Builds all uGUI + TextMeshPro UI (PRD 6.7, 8.10): touch controls, the in-level UI, the main
    /// menu and the persistent managers prefab. Layout is in a 1920×1080 canvas matched on height.
    /// </summary>
    internal static class UiBuilder
    {
        private const string Root = "Assets/_Project";
        private static readonly Color Cream = new(0.96f, 0.92f, 0.82f);
        private static readonly Color Muted = new(0.75f, 0.72f, 0.65f);
        private static readonly Color Dim = new(0f, 0f, 0f, 0.6f);

        private static Art art;

        // ---------------------------------------------------------------- managers

        public static GameObject BuildManagers(SoundLibrary sounds)
        {
            var root = new GameObject("Managers");
            root.AddComponent<GameManager>();
            root.AddComponent<SaveManager>();
            Set(root.AddComponent<AudioManager>(), ("library", sounds));

            var faderObject = new GameObject("Fader", typeof(RectTransform));
            faderObject.transform.SetParent(root.transform, false);
            var canvas = faderObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            faderObject.AddComponent<GraphicRaycaster>();
            var group = faderObject.AddComponent<CanvasGroup>();
            Img(Stretch(Rect("Black", faderObject.transform)), null, Color.black, raycast: true);

            Set(root.AddComponent<SceneLoader>(), ("fader", group));
            return SavePrefab(root, Root + "/Resources/Managers.prefab");
        }

        // ---------------------------------------------------------------- touch controls

        public static GameObject BuildTouchControls(Art sprites)
        {
            art = sprites;
            GameObject root = CreateCanvas("TouchControls", 10);
            var visibility = root.AddComponent<TouchControlsVisibility>();
            RectTransform safe = Stretch(Rect("SafeArea", root.transform));
            safe.gameObject.AddComponent<SafeArea>();

            // Positions measured from the reference layout (PRD 6.7 table); movement is a floating
            // joystick on the left (owner request) instead of the reference's arrow buttons.
            var bottomRight = new Vector2(1f, 0f);
            Joystick(safe);

            RectTransform jump = TouchButton(safe, "Jump", art.SkillButton, bottomRight, new Vector2(-225f, 225f), 250f, 0f, "<Gamepad>/buttonSouth");
            Icon(jump, art.IconJump);
            SkillTouchButton(safe, "DashSlash", art.IconDash, new Vector2(-535f, 185f), 172f, "<Gamepad>/buttonWest", SkillId.DashSlash);
            SkillTouchButton(safe, "Disguise", art.IconDisguise, new Vector2(-438f, 432f), 172f, "<Gamepad>/buttonEast", SkillId.Disguise);
            SkillTouchButton(safe, "Shuriken", art.IconShuriken, new Vector2(-190f, 545f), 165f, "<Gamepad>/buttonNorth", SkillId.Shuriken);

            Set(visibility, ("controlsRoot", safe.gameObject));
            return SavePrefab(root, Root + "/Prefabs/UI/TouchControls.prefab");
        }

        /// <summary>
        /// Invisible touch zone over the bottom-left of the screen; the ring rests at about where the
        /// reference's arrow buttons were and jumps to the thumb on touch.
        /// </summary>
        private static void Joystick(Transform parent)
        {
            const float zoneWidth = 820f;
            const float zoneHeight = 640f;
            RectTransform zone = Rect("Joystick", parent);
            zone.anchorMin = zone.anchorMax = Vector2.zero;
            zone.pivot = new Vector2(0.5f, 0.5f);
            zone.anchoredPosition = new Vector2(zoneWidth / 2f, zoneHeight / 2f);
            zone.sizeDelta = new Vector2(zoneWidth, zoneHeight);
            Img(zone, null, new Color(1f, 1f, 1f, 0f), raycast: true);

            RectTransform visualsRoot = Stretch(Rect("Visuals", zone));
            var visuals = visualsRoot.gameObject.AddComponent<CanvasGroup>();
            visuals.blocksRaycasts = false;
            visuals.interactable = false;

            // Ring anchored at the zone centre, resting near the reference's arrow buttons.
            RectTransform ring = Place(Rect("Ring", visualsRoot), new Vector2(0.5f, 0.5f), new Vector2(-zoneWidth / 2f + 330f, -zoneHeight / 2f + 220f), new Vector2(300f, 300f));
            Img(ring, art.JoystickRing, Color.white);
            RectTransform knob = Place(Rect("Knob", ring), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 150f));
            Img(knob, art.SkillButton, Color.white);

            Set(zone.gameObject.AddComponent<FloatingJoystick>(), ("controlPath", "<Gamepad>/leftStick"), ("ring", ring), ("knob", knob),
                ("radius", 115f), ("visuals", visuals), ("restingAlpha", 0.55f));
        }

        private static void SkillTouchButton(Transform parent, string name, Sprite icon, Vector2 position, float size, string control, SkillId skill)
        {
            RectTransform button = TouchButton(parent, name, art.SkillButton, new Vector2(1f, 0f), position, size, 0f, control);
            Icon(button, icon);

            Image overlay = Img(Stretch(Rect("Cooldown", button)), art.SkillButton, new Color(0f, 0f, 0f, 0.6f));
            overlay.type = Image.Type.Filled;
            overlay.fillMethod = Image.FillMethod.Radial360;
            overlay.fillOrigin = (int)Image.Origin360.Top;
            overlay.fillClockwise = false;
            overlay.fillAmount = 0f;
            Set(button.gameObject.AddComponent<SkillCooldownDisplay>(), ("skill", skill), ("overlay", overlay));
        }

        private static RectTransform TouchButton(Transform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position, float size, float rotation, string control)
        {
            RectTransform rect = Rect(name, parent);
            Place(rect, anchor, position, new Vector2(size, size));
            rect.localRotation = Quaternion.Euler(0f, 0f, rotation);
            Image image = Img(rect, sprite, new Color(1f, 1f, 1f, 0.9f), raycast: true);
            Set(rect.gameObject.AddComponent<OnScreenButton>(), ("m_ControlPath", control));
            Set(rect.gameObject.AddComponent<TouchButtonFeedback>(), ("target", image), ("pressedColor", new Color(0.75f, 0.92f, 1f, 1f)));
            return rect;
        }

        private static void Icon(RectTransform button, Sprite icon)
        {
            RectTransform rect = Rect("Icon", button);
            rect.sizeDelta = button.sizeDelta * 0.62f;
            Img(rect, icon, new Color(1f, 1f, 1f, 0.9f));
        }

        // ---------------------------------------------------------------- in-level UI

        public static GameObject BuildLevelUi(Art sprites, Game.Input.InputReader input)
        {
            art = sprites;
            GameObject root = CreateCanvas("LevelUI", 20);
            RectTransform safe = Stretch(Rect("SafeArea", root.transform));
            safe.gameObject.AddComponent<SafeArea>();

            // HUD, top-left column like the reference: lives, coins, gems, scrolls. Five hearts; the
            // HUD shows as many as the level's starting lives.
            var hearts = new Image[5];
            for (int i = 0; i < hearts.Length; i++)
                hearts[i] = Img(Place(Rect($"Heart{i + 1}", safe), new Vector2(0f, 1f), new Vector2(70f + i * 76f, -62f), new Vector2(64f, 56f)), art.Heart, Color.white);
            TMP_Text coins = Counter(safe, "Coins", art.Coin, -140f);
            TMP_Text gems = Counter(safe, "Gems", art.Gem, -205f);
            TMP_Text scrolls = Counter(safe, "Scrolls", art.Scroll, -270f);

            Button pause = IconButton(safe, "Pause", art.Pause, new Vector2(1f, 1f), new Vector2(-90f, -90f), 110f);

            RectTransform hint = Place(Rect("Hint", safe), new Vector2(0.5f, 1f), new Vector2(0f, -90f), new Vector2(1150f, 110f));
            var hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
            hintGroup.alpha = 0f;
            hintGroup.blocksRaycasts = false;
            Img(hint, art.UiPanel, new Color(1f, 1f, 1f, 0.85f)).type = Image.Type.Sliced;
            TMP_Text hintText = Text(Stretch(Rect("Text", hint), 30f), "", 38f, Cream, TextAlignmentOptions.Center);

            // Overlays, in stacking order.
            (UiPanel pausePanel, RectTransform pauseWindow) = Overlay(root.transform, "PauseMenu", new Vector2(640f, 720f), "PAUSED");
            Button resume = MenuButton(pauseWindow, "Resume", "Resume", 0, primary: true);
            Button restart = MenuButton(pauseWindow, "Restart", "Restart", 1);
            Button pauseSettings = MenuButton(pauseWindow, "Settings", "Settings", 2);
            Button quit = MenuButton(pauseWindow, "Quit", "Level Select", 3);

            (UiPanel gameOverPanel, RectTransform gameOverWindow) = Overlay(root.transform, "GameOver", new Vector2(720f, 660f), "GAME OVER");
            TMP_Text gameOverStats = Stats(gameOverWindow, 70f, 180f);
            Button retry = MenuButton(gameOverWindow, "Retry", "Retry", 2, primary: true);
            Button gameOverSelect = MenuButton(gameOverWindow, "LevelSelect", "Level Select", 3);

            (UiPanel completePanel, RectTransform completeWindow) = Overlay(root.transform, "LevelComplete", new Vector2(760f, 880f), "STAGE CLEAR");
            Image[] stars = StarRow(completeWindow, new Vector2(0f, 200f));
            TMP_Text completeStats = Stats(completeWindow, 55f, 130f);
            Button next = MenuButton(completeWindow, "Next", "Next Stage", 2.7f, primary: true);
            Button replay = MenuButton(completeWindow, "Replay", "Replay", 3.7f);
            Button completeSelect = MenuButton(completeWindow, "LevelSelect", "Level Select", 4.7f);

            SettingsPopup settings = BuildSettingsPopup(root.transform);

            Set(root.AddComponent<PauseMenu>(), ("panel", pausePanel), ("settings", settings), ("input", input),
                ("resumeButton", resume), ("restartButton", restart), ("settingsButton", pauseSettings), ("quitButton", quit));
            var hud = root.AddComponent<HUDController>();
            var hudSettings = new SerializedObject(hud);
            SerializedProperty heartList = hudSettings.FindProperty("hearts");
            heartList.arraySize = hearts.Length;
            for (int i = 0; i < hearts.Length; i++)
                heartList.GetArrayElementAtIndex(i).objectReferenceValue = hearts[i];
            hudSettings.ApplyModifiedPropertiesWithoutUndo();
            Set(hud, ("coinsText", coins), ("gemsText", gems), ("scrollsText", scrolls), ("pauseButton", pause),
                ("pauseMenu", root.GetComponent<PauseMenu>()), ("hintGroup", hintGroup), ("hintText", hintText));
            Set(root.AddComponent<GameOverScreen>(), ("panel", gameOverPanel), ("statsText", gameOverStats),
                ("retryButton", retry), ("levelSelectButton", gameOverSelect));
            var complete = root.AddComponent<LevelCompleteScreen>();
            SetArray(complete, "stars", stars);
            Set(complete, ("panel", completePanel), ("statsText", completeStats), ("nextButton", next), ("replayButton", replay),
                ("levelSelectButton", completeSelect));

            return SavePrefab(root, Root + "/Prefabs/UI/LevelUI.prefab");
        }

        private static TMP_Text Counter(Transform parent, string name, Sprite icon, float y)
        {
            Img(Place(Rect($"{name}Icon", parent), new Vector2(0f, 1f), new Vector2(72f, y), new Vector2(52f, 52f)), icon, Color.white).preserveAspect = true;
            RectTransform label = Rect($"{name}Text", parent);
            label.anchorMin = label.anchorMax = new Vector2(0f, 1f);
            label.pivot = new Vector2(0f, 0.5f);
            label.anchoredPosition = new Vector2(112f, y);
            label.sizeDelta = new Vector2(260f, 60f);
            return Text(label, "0", 44f, Cream, TextAlignmentOptions.Left);
        }

        private static TMP_Text Stats(RectTransform window, float y, float height)
        {
            RectTransform rect = Place(Rect("Stats", window), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(520f, height));
            return Text(rect, "", 40f, Cream, TextAlignmentOptions.Center);
        }

        private static Image[] StarRow(RectTransform parent, Vector2 center)
        {
            var stars = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                RectTransform star = Place(Rect($"Star{i + 1}", parent), new Vector2(0.5f, 0.5f), center + new Vector2((i - 1) * 150f, i == 1 ? 20f : 0f), new Vector2(120f, 120f));
                stars[i] = Img(star, art.Star, Color.white);
            }
            return stars;
        }

        public static SettingsPopup BuildSettingsPopup(Transform canvas)
        {
            (UiPanel panel, RectTransform window) = Overlay(canvas, "Settings", new Vector2(620f, 800f), "SETTINGS");
            Button rate = MenuButton(window, "RateUs", "Rate us", 0);
            Button music = MenuButton(window, "Music", "Music : On", 1);
            Button sound = MenuButton(window, "Sound", "Sound : On", 2);
            Button privacy = MenuButton(window, "Privacy", "Privacy Policy", 3);
            Button back = MenuButton(window, "Back", "Back", 4, primary: true);

            var popup = panel.gameObject.AddComponent<SettingsPopup>();
            Set(popup, ("rateUsButton", rate), ("musicButton", music), ("musicLabel", music.GetComponentInChildren<TMP_Text>()),
                ("soundButton", sound), ("soundLabel", sound.GetComponentInChildren<TMP_Text>()), ("privacyButton", privacy), ("backButton", back));
            return popup;
        }

        // ---------------------------------------------------------------- main menu (built straight into the scene)

        public static void BuildMainMenu(Art sprites)
        {
            art = sprites;
            GameObject root = CreateCanvas("MenuUI", 0);
            BuildMenuBackground(root.transform);

            // Title
            UiPanel title = Panel(Stretch(Rect("Title", root.transform)), visible: true);
            RectTransform titleRoot = (RectTransform)title.transform;
            Img(Place(Rect("InkSplash", titleRoot), new Vector2(1f, 0.5f), new Vector2(-470f, 10f), new Vector2(960f, 720f)), art.InkSplash, new Color(0.72f, 0.08f, 0.07f, 0.85f));
            Img(Place(Rect("Ninja", titleRoot), new Vector2(1f, 0.5f), new Vector2(-470f, -30f), new Vector2(640f, 800f)), art.NinjaTitle, Color.white).preserveAspect = true;
            Img(Place(Rect("Brush", titleRoot), new Vector2(0f, 0.5f), new Vector2(560f, 70f), new Vector2(980f, 150f)), art.BrushStroke, new Color(0.7f, 0.08f, 0.07f, 0.95f));
            TMP_Text name = Text(Place(Rect("Name", titleRoot), new Vector2(0f, 0.5f), new Vector2(600f, 200f), new Vector2(1160f, 200f)), "SHADOW BLADE", 116f, Color.white, TextAlignmentOptions.Center);
            name.fontStyle = FontStyles.Bold;
            name.textWrappingMode = TextWrappingModes.NoWrap;
            Text(Place(Rect("Tagline", titleRoot), new Vector2(0f, 0.5f), new Vector2(560f, 72f), new Vector2(900f, 80f)), "THE PATH OF THE SILENT NINJA", 40f, Cream, TextAlignmentOptions.Center);
            Button play = TextButton(titleRoot, "Play", "PLAY", new Vector2(0f, 0.5f), new Vector2(560f, -140f), new Vector2(440f, 140f), primary: true, fontSize: 64f);
            play.gameObject.AddComponent<PulseScale>();
            Button settingsButton = TextButton(titleRoot, "Settings", "Settings", new Vector2(0f, 0.5f), new Vector2(400f, -320f), new Vector2(300f, 96f));
            Button credits = TextButton(titleRoot, "Credits", "Credits", new Vector2(0f, 0.5f), new Vector2(720f, -320f), new Vector2(300f, 96f));
            Button training = TextButton(titleRoot, "Training", "Training", new Vector2(0f, 0.5f), new Vector2(560f, -440f), new Vector2(300f, 96f));
            Button testRoom = TextButton(titleRoot, "TestRoom", "Test Room", new Vector2(0f, 0f), new Vector2(200f, 70f), new Vector2(320f, 90f));
            TMP_Text version = Text(Place(Rect("Version", titleRoot), new Vector2(1f, 0f), new Vector2(-150f, 40f), new Vector2(260f, 50f)), "v0.1.0", 30f, Muted, TextAlignmentOptions.Right);

            // Level select
            UiPanel levelSelectPanel = Panel(Stretch(Rect("LevelSelect", root.transform)), visible: false);
            LevelSelectScreen levelSelect = BuildLevelSelect((RectTransform)levelSelectPanel.transform);

            // Credits
            (UiPanel creditsPanel, RectTransform creditsWindow) = Overlay(root.transform, "Credits", new Vector2(980f, 700f), "CREDITS");
            Text(Place(Rect("Body", creditsWindow), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(860f, 380f)),
                "Shadow Blade (working title)\n\nGame Development Team\n\nPlaceholder art and audio generated procedurally\nMade with Unity", 36f, Cream, TextAlignmentOptions.Center);
            Button creditsBack = MenuButton(creditsWindow, "Back", "Back", 3.9f, primary: true);

            SettingsPopup settings = BuildSettingsPopup(root.transform);

            Set(root.AddComponent<MainMenuController>(), ("titlePanel", title), ("levelSelectPanel", levelSelectPanel), ("creditsPanel", creditsPanel),
                ("levelSelect", levelSelect), ("settings", settings), ("playButton", play), ("trainingButton", training), ("settingsButton", settingsButton),
                ("creditsButton", credits), ("creditsBackButton", creditsBack), ("testRoomButton", testRoom), ("versionText", version));
        }

        private static void BuildMenuBackground(Transform canvas)
        {
            RectTransform background = Stretch(Rect("Background", canvas));
            Img(Stretch(Rect("Sky", background)), null, new Color(0.36f, 0.47f, 0.42f));
            RectTransform mountains = Rect("Mountains", background);
            mountains.anchorMin = new Vector2(0f, 0f);
            mountains.anchorMax = new Vector2(1f, 0f);
            mountains.pivot = new Vector2(0.5f, 0f);
            mountains.sizeDelta = new Vector2(0f, 620f);
            mountains.anchoredPosition = new Vector2(0f, 120f);
            Img(mountains, art.Mountains, Color.white);
            Img(Stretch(Rect("Bamboo", background)), art.Bamboo, new Color(1f, 1f, 1f, 0.9f));
            RectTransform fog = Rect("Fog", background);
            fog.anchorMin = Vector2.zero;
            fog.anchorMax = new Vector2(1f, 0f);
            fog.pivot = new Vector2(0.5f, 0f);
            fog.sizeDelta = new Vector2(0f, 420f);
            Img(fog, art.Fog, new Color(1f, 1f, 1f, 0.7f));
            RectTransform ground = Rect("Ground", background);
            ground.anchorMin = Vector2.zero;
            ground.anchorMax = new Vector2(1f, 0f);
            ground.pivot = new Vector2(0.5f, 0f);
            ground.sizeDelta = new Vector2(0f, 120f);
            Img(ground, null, new Color(0.06f, 0.07f, 0.07f));
        }

        private static LevelSelectScreen BuildLevelSelect(RectTransform panel)
        {
            TMP_Text coins = Counter(panel, "Coins", art.Coin, -70f);
            TMP_Text gems = Counter(panel, "Gems", art.Gem, -140f);
            TMP_Text scrolls = Counter(panel, "Scrolls", art.Scroll, -210f);
            Button back = TextButton(panel, "Back", "Back", new Vector2(0f, 0f), new Vector2(150f, 80f), new Vector2(220f, 96f));
            Button settings = TextButton(panel, "Settings", "Settings", new Vector2(1f, 1f), new Vector2(-170f, -80f), new Vector2(260f, 96f));

            RectTransform card = Place(Rect("StageCard", panel), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(940f, 560f));
            Img(card, art.UiPanel, Color.white).type = Image.Type.Sliced;
            RectTransform preview = Place(Rect("Preview", card), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(860f, 400f));
            Img(preview, null, new Color(0.36f, 0.47f, 0.42f));
            Img(Stretch(Rect("Mountains", preview)), art.Mountains, Color.white);
            Img(Stretch(Rect("Bamboo", preview)), art.Bamboo, Color.white);
            TMP_Text stageTitle = Text(Place(Rect("StageTitle", card), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(600f, 80f)), "Stage 1", 54f, Color.white, TextAlignmentOptions.Center);
            TMP_Text comingSoon = Text(Place(Rect("ComingSoon", card), new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(700f, 120f)), "Coming Soon", 72f, Cream, TextAlignmentOptions.Center);
            Image[] stars = new Image[3];
            for (int i = 0; i < 3; i++)
                stars[i] = Img(Place(Rect($"Star{i + 1}", card), new Vector2(0f, 0f), new Vector2(90f + i * 80f, 70f), new Vector2(72f, 72f)), art.Star, Color.white);
            Button play = TextButton(card, "Play", "Play", new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(320f, 110f), primary: true, fontSize: 52f);

            var screen = panel.gameObject.AddComponent<LevelSelectScreen>();
            var serialized = new SerializedObject(screen);
            SerializedProperty slots = serialized.FindProperty("slots");
            slots.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                RectTransform slot = Place(Rect($"Level{i + 1}", panel), new Vector2(0.5f, 0f), new Vector2((i - 2) * 175f, 130f), new Vector2(150f, 150f));
                Image image = Img(slot, art.UiButtonDark, Color.white, raycast: true);
                image.type = Image.Type.Sliced;
                var button = slot.gameObject.AddComponent<Button>();
                slot.gameObject.AddComponent<ClickSound>();
                Text(Stretch(Rect("Number", slot)), (i + 1).ToString(), 64f, Cream, TextAlignmentOptions.Center);
                RectTransform lockIcon = Place(Rect("Lock", slot), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70f, 82f));
                Img(lockIcon, art.Lock, Color.white);

                SerializedProperty element = slots.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("levelId").stringValue = $"level_{i + 1:00}";
                element.FindPropertyRelative("sceneName").stringValue = SceneNames.Levels[i];
                element.FindPropertyRelative("button").objectReferenceValue = button;
                element.FindPropertyRelative("lockIcon").objectReferenceValue = lockIcon.gameObject;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();

            SetArray(screen, "stars", stars);
            Set(screen, ("coinsText", coins), ("gemsText", gems), ("scrollsText", scrolls), ("stageTitle", stageTitle),
                ("comingSoonText", comingSoon), ("playButton", play), ("backButton", back), ("settingsButton", settings));
            return screen;
        }

        // ---------------------------------------------------------------- building blocks

        private static GameObject CreateCanvas(string name, int sortingOrder)
        {
            var root = new GameObject(name, typeof(RectTransform)) { layer = Layer("UI") };
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;
            root.AddComponent<GraphicRaycaster>();
            return root;
        }

        private static (UiPanel panel, RectTransform window) Overlay(Transform canvas, string name, Vector2 size, string title)
        {
            UiPanel panel = Panel(Stretch(Rect(name, canvas)), visible: false);
            Img(Stretch(Rect("Dim", panel.transform)), null, Dim, raycast: true);
            RectTransform window = Place(Rect("Window", panel.transform), new Vector2(0.5f, 0.5f), Vector2.zero, size);
            Img(window, art.UiPanel, Color.white, raycast: true).type = Image.Type.Sliced;
            Text(Place(Rect("Title", window), new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(size.x - 80f, 90f)), title, 60f, Cream, TextAlignmentOptions.Center).fontStyle = FontStyles.Bold;
            return (panel, window);
        }

        private static UiPanel Panel(RectTransform rect, bool visible)
        {
            // Saved in its start state so hidden panels don't cover the scene in the Editor either.
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            var panel = rect.gameObject.AddComponent<UiPanel>();
            Set(panel, ("visibleOnStart", visible));
            return panel;
        }

        /// <summary>A button in a window's vertical button stack (row 0 is just under the title).</summary>
        private static Button MenuButton(RectTransform window, string name, string label, float row, bool primary = false)
        {
            float top = window.sizeDelta.y / 2f - 200f;
            return TextButton(window, name, label, new Vector2(0.5f, 0.5f), new Vector2(0f, top - row * 115f), new Vector2(460f, 96f), primary);
        }

        private static Button TextButton(Transform parent, string name, string label, Vector2 anchor, Vector2 position, Vector2 size, bool primary = false, float fontSize = 40f)
        {
            RectTransform rect = Place(Rect(name, parent), anchor, position, size);
            Image image = Img(rect, primary ? art.UiButtonRed : art.UiButtonDark, Color.white, raycast: true);
            image.type = Image.Type.Sliced;
            var button = rect.gameObject.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
            button.colors = colors;
            rect.gameObject.AddComponent<ClickSound>();
            Text(Stretch(Rect("Label", rect), 12f), label, fontSize, Cream, TextAlignmentOptions.Center);
            return button;
        }

        private static Button IconButton(Transform parent, string name, Sprite icon, Vector2 anchor, Vector2 position, float size)
        {
            RectTransform rect = Place(Rect(name, parent), anchor, position, new Vector2(size, size));
            Img(rect, icon, Color.white, raycast: true);
            var button = rect.gameObject.AddComponent<Button>();
            rect.gameObject.AddComponent<ClickSound>();
            return button;
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = Layer("UI") };
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        private static RectTransform Stretch(RectTransform rect, float inset = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
            return rect;
        }

        private static Image Img(RectTransform rect, Sprite sprite, Color color, bool raycast = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        private static TMP_Text Text(RectTransform rect, string text, float size, Color color, TextAlignmentOptions alignment)
        {
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }
    }
}
