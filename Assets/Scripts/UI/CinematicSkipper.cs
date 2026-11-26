using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

/// <summary>
/// Lets the player skip the intro cutscene by holding Space (keyboard) or A/Start (gamepad).
/// Instead of jumping the timeline, it fast-forwards the game until the cutscene ends, so every
/// Timeline signal, activation track and end-of-cutscene event still fires exactly as in a normal ending.
/// Installs itself at runtime and watches any playing PlayableDirector whose name contains "cinematic".
/// </summary>
public class CinematicSkipper : MonoBehaviour {
    const float HoldSeconds = 0.6f, SkipTimeScale = 20f, SafetySeconds = 30f;
    PlayableDirector _dir; float _held, _skipStart, _savedVolume = 1f, _nextScan; bool _skipping; GUIStyle _style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install() {
        var go = new GameObject(nameof(CinematicSkipper)); DontDestroyOnLoad(go); go.AddComponent<CinematicSkipper>();
    }

    static bool Running(PlayableDirector d) =>
        d != null && d.isActiveAndEnabled && d.state == PlayState.Playing && d.time < d.duration - 0.05;

    PlayableDirector Current() {
        if (Running(_dir)) return _dir;
        if (Time.unscaledTime < _nextScan) return null;
        _nextScan = Time.unscaledTime + 0.25f; _dir = null;
        foreach (var d in FindObjectsByType<PlayableDirector>(FindObjectsSortMode.None))
            if (d.name.ToLowerInvariant().Contains("cinematic") && Running(d)) { _dir = d; break; }
        return _dir;
    }

    static bool SkipHeld() {
        var k = Keyboard.current; var g = Gamepad.current;
        return (k != null && k.spaceKey.isPressed) || (g != null && (g.buttonSouth.isPressed || g.startButton.isPressed));
    }

    void Update() {
        if (_skipping) {
            if (!Running(_dir) || Time.unscaledTime - _skipStart > SafetySeconds) {
                Time.timeScale = 1f; AudioListener.volume = _savedVolume; _skipping = false; _dir = null;
                Debug.Log("[CinematicSkipper] Cutscene skipped.");
            }
            return;
        }
        if (Current() == null) { _held = 0f; return; }
        _held = SkipHeld() ? _held + Time.unscaledDeltaTime : 0f;
        if (_held >= HoldSeconds) {
            _skipping = true; _skipStart = Time.unscaledTime;
            _savedVolume = AudioListener.volume; AudioListener.volume = 0f; Time.timeScale = SkipTimeScale;
        }
    }

    void OnGUI() {
        if (_skipping || !Running(_dir)) return;
        _style ??= new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height * 0.022f), alignment = TextAnchor.LowerRight };
        _style.normal.textColor = new Color(1f, 1f, 1f, 0.75f);
        float w = Screen.width * 0.3f, h = Screen.height * 0.05f, m = Screen.height * 0.03f;
        var r = new Rect(Screen.width - w - m, Screen.height - h - m, w, h);
        GUI.Label(r, Gamepad.current != null ? "Hold (A) to skip" : "Hold [Space] to skip", _style);
        if (_held > 0f) {
            float p = Mathf.Clamp01(_held / HoldSeconds);
            GUI.color = new Color(1f, 1f, 1f, 0.75f);
            GUI.DrawTexture(new Rect(r.xMax - w * 0.35f * p, r.yMax + 4, w * 0.35f * p, 3), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}
