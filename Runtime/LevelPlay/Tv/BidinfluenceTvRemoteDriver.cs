using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

namespace BidinfluenceSDK.Mediation
{
    /// <summary>
    /// Direct Unity <see cref="VideoAdView"/> TV remote chrome (Apple TV / when C# shows video).
    /// On Android LevelPlay, rewarded/interstitial video usually plays in the native Java activity
    /// from the bundled Bidinfluence AAR (Leanback / D-pad handled natively). This driver still covers
    /// tvOS and any path that uses Unity <see cref="VideoAdView"/>.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class BidinfluenceTvRemoteDriver : MonoBehaviour
    {
        private const float TvSkipWidth = 240f;
        private const float TvSkipHeight = 80f;
        private const float TvCloseSize = 96f;

        private bool _confirmOpen;
        private GameObject _confirmRoot;
        private VideoPlayer _pausedPlayer;
        private bool _resumeAfterConfirm;
        private VideoPlayer _backgroundPausedPlayer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (UnityEngine.Object.FindObjectOfType<BidinfluenceTvRemoteDriver>() != null)
                return;
            var go = new GameObject("BidinfluenceTvRemoteDriver");
            DontDestroyOnLoad(go);
            go.AddComponent<BidinfluenceTvRemoteDriver>();
        }

        private void OnApplicationPause(bool paused)
        {
            HandleBackground(paused);
        }

        private void HandleBackground(bool paused)
        {
            var views = UnityEngine.Object.FindObjectsOfType<VideoAdView>();
            if (views == null)
                return;

            for (var i = 0; i < views.Length; i++)
            {
                var view = views[i];
                if (view == null || StateOf(view).Closed || !StateOf(view).Rewarded)
                    continue;

                var state = StateOf(view);
                var action = BidinfluenceTvVideoBackPolicy.OnBackground(state.Presented, state.Completed);
                if (!paused)
                {
                    if (_confirmOpen)
                        return;
                    ResumeBackgroundPausedPlayer();
                    continue;
                }

                if (action == BidinfluenceTvVideoBackPolicy.BackgroundAction.AbortBeforePresentation)
                {
                    DismissConfirm(resume: false);
                    var close = FindChildButton(view, "CloseButton");
                    if (close != null)
                        close.onClick.Invoke();
                }
                else if (action == BidinfluenceTvVideoBackPolicy.BackgroundAction.PauseWithoutRevokingImpression)
                {
                    var player = view.GetComponent<VideoPlayer>();
                    if (player != null && player.isPlaying)
                    {
                        player.Pause();
                        _backgroundPausedPlayer = player;
                    }
                }
            }
        }

        private void Update()
        {
            var views = UnityEngine.Object.FindObjectsOfType<VideoAdView>();
            if (views == null || views.Length == 0)
                return;

            if (BidinfluenceTvPlatform.IsTelevision)
                EnsureEventSystem();

            for (var i = 0; i < views.Length; i++)
                ApplyChrome(views[i]);

            if (_confirmOpen || !BidinfluenceTvPlatform.WasMenuPressed())
                return;

            var view = views[0];
            if (StateOf(view).Closed)
                return;

            var skip = FindChildButton(view, "SkipButton");
            var close = FindChildButton(view, "CloseButton");
            var menuState = StateOf(view);
            bool rewarded = menuState.Rewarded;
            bool canClose = menuState.Completed || menuState.EndCardShown || menuState.AwaitingManualClose;
            bool canSkip = !rewarded && skip != null && skip.gameObject.activeInHierarchy && skip.interactable
                && ButtonLabel(skip) == "Skip";

            switch (BidinfluenceTvVideoBackPolicy.OnMenu(rewarded, canClose, canSkip))
            {
                case BidinfluenceTvVideoBackPolicy.Action.Skip:
                    skip.onClick.Invoke();
                    break;
                case BidinfluenceTvVideoBackPolicy.Action.Close:
                    if (close != null)
                        close.onClick.Invoke();
                    break;
                case BidinfluenceTvVideoBackPolicy.Action.ConfirmRewardForfeit:
                    ShowConfirm(view, close);
                    break;
            }
        }

        private static VideoAdView.VideoAdSessionState StateOf(VideoAdView view) => view.SessionState;

        private void ResumeBackgroundPausedPlayer()
        {
            var player = _backgroundPausedPlayer;
            _backgroundPausedPlayer = null;
            if (player == null)
                return;
            if (!player.isActiveAndEnabled || player.isPlaying)
                return;
            if (player.time <= 0d && !player.isPaused)
                return;
            player.Play();
        }

        private void ApplyChrome(VideoAdView view)
        {
            if (view == null || StateOf(view).Closed)
                return;

            var skip = FindChildButton(view, "SkipButton");
            var close = FindChildButton(view, "CloseButton");
            var chromeState = StateOf(view);
            bool rewarded = chromeState.Rewarded;
            bool canClose = chromeState.Completed || chromeState.EndCardShown || chromeState.AwaitingManualClose;

            if (rewarded && skip != null && !canClose)
            {
                skip.interactable = false;
                skip.gameObject.SetActive(false);
            }

            if (!BidinfluenceTvPlatform.IsTelevision)
                return;

            if (close != null)
            {
                close.interactable = canClose;
                Grow(close, TvCloseSize, TvCloseSize);
            }

            if (skip != null)
                Grow(skip, TvSkipWidth, TvSkipHeight);

            WireNavigation(skip, close);

            if (_confirmOpen)
                return;

            var selected = canClose ? close : (skip != null && skip.interactable && skip.gameObject.activeInHierarchy ? skip : null);
            if (selected == null)
                return;

            var eventSystem = EventSystem.current;
            if (eventSystem != null && eventSystem.currentSelectedGameObject != selected.gameObject)
                eventSystem.SetSelectedGameObject(selected.gameObject);
        }

        private void ShowConfirm(VideoAdView view, Button close)
        {
            _confirmOpen = true;
            var player = view.GetComponent<VideoPlayer>();
            _pausedPlayer = player;
            _resumeAfterConfirm = player != null && player.isPlaying;
            if (_resumeAfterConfirm)
                player.Pause();

            _confirmRoot = new GameObject(
                "BidinfluenceTvRewardConfirm",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            var canvas = _confirmRoot.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;

            var panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(_confirmRoot.transform, false);
            var panelRt = panel.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0.2f, 0.32f);
            panelRt.anchorMax = new Vector2(0.8f, 0.68f);
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.92f);

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            labelGo.transform.SetParent(panel.transform, false);
            var labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = new Vector2(0.06f, 0.42f);
            labelRt.anchorMax = new Vector2(0.94f, 0.94f);
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;
            var label = labelGo.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 32;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = "Leave video?\nIf you leave now, you will not receive a reward.";

            var stay = CreateChoice(panel.transform, "Keep watching", new Vector2(0.06f, 0.08f), new Vector2(0.48f, 0.36f), () =>
            {
                DismissConfirm(resume: true);
            });
            var leave = CreateChoice(panel.transform, "Leave", new Vector2(0.52f, 0.08f), new Vector2(0.94f, 0.36f), () =>
            {
                DismissConfirm(resume: false);
                if (close != null)
                    close.onClick.Invoke();
            });

            var stayNav = stay.navigation;
            stayNav.mode = Navigation.Mode.Explicit;
            stayNav.selectOnRight = leave;
            stay.navigation = stayNav;
            var leaveNav = leave.navigation;
            leaveNav.mode = Navigation.Mode.Explicit;
            leaveNav.selectOnLeft = stay;
            leave.navigation = leaveNav;

            var eventSystem = EventSystem.current;
            if (eventSystem != null)
                eventSystem.SetSelectedGameObject(stay.gameObject);
        }

        private void DismissConfirm(bool resume)
        {
            if (_confirmRoot != null)
                Destroy(_confirmRoot);
            _confirmRoot = null;
            _confirmOpen = false;
            if (resume && _resumeAfterConfirm && _pausedPlayer != null)
                _pausedPlayer.Play();
            _pausedPlayer = null;
            _resumeAfterConfirm = false;
        }

        private static Button CreateChoice(
            Transform parent,
            string caption,
            Vector2 anchorMin,
            Vector2 anchorMax,
            UnityEngine.Events.UnityAction onClick)
        {
            var go = new GameObject(caption, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.16f, 0.16f, 0.16f, 1f);
            var button = go.GetComponent<Button>();
            button.onClick.AddListener(onClick);
            var textGo = new GameObject("Text", typeof(RectTransform), typeof(Text));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            var text = textGo.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 28;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = caption;
            text.raycastTarget = false;
            return button;
        }

        private static void Grow(Button button, float width, float height)
        {
            var rt = button.transform as RectTransform;
            if (rt == null || rt.sizeDelta.x >= width)
                return;
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void WireNavigation(Button skip, Button close)
        {
            if (skip != null && close != null)
            {
                var skipNav = skip.navigation;
                skipNav.mode = Navigation.Mode.Explicit;
                skipNav.selectOnRight = close;
                skip.navigation = skipNav;
                var closeNav = close.navigation;
                closeNav.mode = Navigation.Mode.Explicit;
                closeNav.selectOnLeft = skip;
                close.navigation = closeNav;
            }
        }

        private static void EnsureEventSystem()
        {
            var current = EventSystem.current;
            if (current != null)
            {
                EnsureInputModule(current.gameObject);
                return;
            }

            var existing = UnityEngine.Object.FindObjectOfType<EventSystem>();
            if (existing != null)
            {
                EnsureInputModule(existing.gameObject);
                return;
            }

            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            EnsureInputModule(go);
            DontDestroyOnLoad(go);
        }

        private static void EnsureInputModule(GameObject go)
        {
            if (go == null)
                return;

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var standalone = go.GetComponent<StandaloneInputModule>();
            if (standalone != null)
                standalone.enabled = false;
            AddInputSystemModule(go);
#else
            if (go.GetComponent<BaseInputModule>() == null)
                go.AddComponent<StandaloneInputModule>();
#endif
        }

#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        private static void AddInputSystemModule(GameObject go)
        {
            var moduleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (moduleType == null)
            {
                Debug.LogWarning("[Bidinfluence LevelPlay] Input System UI module is unavailable. Back still uses the gamepad/keyboard poll.");
                return;
            }

            var existing = go.GetComponent(moduleType);
            var module = existing != null ? existing : go.AddComponent(moduleType);
            if (existing != null)
                return;
            moduleType.GetMethod("AssignDefaultActions", Type.EmptyTypes)?.Invoke(module, null);
        }
#endif

        private static Button FindChildButton(VideoAdView view, string name)
        {
            var buttons = view.GetComponentsInChildren<Button>(true);
            for (var i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] != null && buttons[i].name == name)
                    return buttons[i];
            }

            return null;
        }

        private static string ButtonLabel(Button button)
        {
            var text = button.GetComponentInChildren<Text>();
            return text != null ? text.text : null;
        }
    }
}
