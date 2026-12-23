using System;
using System.Reflection;
using UnityEngine;

namespace BidinfluenceSDK.Mediation
{
    /// <summary>
    /// Android TV / Fire TV and Apple TV detection. Feature flags match
    /// <c>TelevisionDetector</c> in the bundled Android Bidinfluence SDK.
    /// </summary>
    public static class BidinfluenceTvPlatform
    {
        public static bool IsAppleTv
        {
            get
            {
#if UNITY_TVOS
                return true;
#else
                return false;
#endif
            }
        }

        public static bool IsAndroidTv
        {
            get
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                if (!_androidChecked)
                {
                    _androidChecked = true;
                    _androidTv = QueryAndroidTelevision();
                }
                return _androidTv;
#else
                return false;
#endif
            }
        }

        public static bool IsTelevision => IsAppleTv || IsAndroidTv;

        /// <summary>Siri Remote Menu and Android Back. Select is not Back.</summary>
        public static bool WasMenuPressed()
        {
            var escape = false;
            var cancel = false;
#if !ENABLE_INPUT_SYSTEM || ENABLE_LEGACY_INPUT_MANAGER
            escape = Input.GetKeyDown(KeyCode.Escape);
#if UNITY_TVOS
            // Siri Remote Menu maps to joystick button 0 when allowExitToHome is false.
            escape = escape || Input.GetKeyDown(KeyCode.JoystickButton0);
#endif
            try
            {
                cancel = Input.GetButtonDown("Cancel");
            }
            catch (Exception)
            {
                cancel = false;
            }
#endif
#if ENABLE_INPUT_SYSTEM
            if (ReadInputSystemEscape())
                escape = true;
            if (ReadInputSystemCancel())
                cancel = true;
#endif
            return BidinfluenceMenuInput.IsBack(new BidinfluenceMenuInput.Sample(escape, cancel, select: false));
        }

#if ENABLE_INPUT_SYSTEM
        private static bool ReadInputSystemEscape()
        {
            try
            {
                var keyboardType = Type.GetType("UnityEngine.InputSystem.Keyboard, Unity.InputSystem");
                if (keyboardType == null)
                    return false;
                var current = keyboardType.GetProperty("current", BindingFlags.Public | BindingFlags.Static)
                    ?.GetValue(null, null);
                if (current == null)
                    return false;
                var escapeKey = current.GetType().GetProperty("escapeKey")?.GetValue(current, null);
                if (escapeKey == null)
                    return false;
                var pressed = escapeKey.GetType().GetProperty("wasPressedThisFrame")?.GetValue(escapeKey, null);
                return pressed is bool value && value;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool ReadInputSystemCancel()
        {
            try
            {
                var gamepadType = Type.GetType("UnityEngine.InputSystem.Gamepad, Unity.InputSystem");
                if (gamepadType == null)
                    return false;
                var current = gamepadType.GetProperty("current", BindingFlags.Public | BindingFlags.Static)
                    ?.GetValue(null, null);
                if (current == null)
                    return false;
                var buttonEast = current.GetType().GetProperty("buttonEast")?.GetValue(current, null);
                if (buttonEast == null)
                    return false;
                var pressed = buttonEast.GetType().GetProperty("wasPressedThisFrame")?.GetValue(buttonEast, null);
                return pressed is bool value && value;
            }
            catch (Exception)
            {
                return false;
            }
        }
#endif

        /// <summary>Same decision as native <c>TelevisionDetector.detect</c>.</summary>
        public static bool Detect(
            bool hasLeanback,
            bool hasTelevisionFeature,
            bool hasFireTvFeature,
            bool uiModeTelevision,
            string manufacturer,
            string model)
        {
            if (hasLeanback || hasTelevisionFeature || hasFireTvFeature || uiModeTelevision)
                return true;
            if (string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(model))
                return false;
            return manufacturer.Trim().Equals("amazon", StringComparison.OrdinalIgnoreCase)
                && model.Trim().StartsWith("AFT", StringComparison.OrdinalIgnoreCase);
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private static bool _androidChecked;
        private static bool _androidTv;

        private static bool QueryAndroidTelevision()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null)
                        return false;

                    bool leanback = false;
                    bool television = false;
                    bool fireTv = false;
                    bool uiTelevision = false;
                    using (var pm = activity.Call<AndroidJavaObject>("getPackageManager"))
                    {
                        if (pm != null)
                        {
                            leanback = pm.Call<bool>("hasSystemFeature", "android.software.leanback");
                            television = pm.Call<bool>("hasSystemFeature", "android.hardware.type.television");
                            fireTv = pm.Call<bool>("hasSystemFeature", "amazon.hardware.fire_tv");
                        }
                    }

                    using (var ui = activity.Call<AndroidJavaObject>("getSystemService", "uimode"))
                    {
                        uiTelevision = ui != null && ui.Call<int>("getCurrentModeType") == 4;
                    }

                    string manufacturer = null;
                    string model = null;
                    using (var build = new AndroidJavaClass("android.os.Build"))
                    {
                        manufacturer = build.GetStatic<string>("MANUFACTURER");
                        model = build.GetStatic<string>("MODEL");
                    }

                    return Detect(leanback, television, fireTv, uiTelevision, manufacturer, model);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Bidinfluence LevelPlay] TV detect failed: " + e.Message);
                return false;
            }
        }
#endif
    }
}
