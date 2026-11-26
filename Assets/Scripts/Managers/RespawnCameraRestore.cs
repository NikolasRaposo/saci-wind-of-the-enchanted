using System.Collections.Generic;
using System.Reflection;
using Cinemachine;
using Managers;
using UnityEngine;

/// <summary>
/// Fixes the camera after a respawn: when a checkpoint is registered it snapshots every Cinemachine
/// virtual camera priority, and on <see cref="GameManager.OnPlayerRespawn"/> it restores that snapshot.
/// Without it the player respawns at the checkpoint still seen through the camera of the zone where they died.
/// Installs itself at runtime.
/// </summary>
public class RespawnCameraRestore : MonoBehaviour {
    readonly Dictionary<CinemachineVirtualCameraBase, int> _snapshot = new();
    FieldInfo _checkpointField; Vector3 _lastCheckpoint; bool _hooked; GameManager _gm;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install() {
        var go = new GameObject(nameof(RespawnCameraRestore)); DontDestroyOnLoad(go); go.AddComponent<RespawnCameraRestore>();
    }

    void Snapshot() {
        _snapshot.Clear();
        foreach (var c in FindObjectsByType<CinemachineVirtualCameraBase>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            _snapshot[c] = c.Priority;
    }

    void Restore() {
        foreach (var kv in _snapshot) if (kv.Key) kv.Key.Priority = kv.Value;
    }

    void Update() {
        if (_gm == null) { _gm = GameManager.Instance; if (_gm == null) return; }
        if (!_hooked) {
            _gm.OnPlayerRespawn += Restore; _hooked = true;
            _checkpointField = typeof(GameManager).GetField("_lastCheckpointPosition", BindingFlags.NonPublic | BindingFlags.Instance);
            if (_checkpointField == null) { enabled = false; return; }
            _lastCheckpoint = (Vector3)_checkpointField.GetValue(_gm); Snapshot();
        }
        var cp = (Vector3)_checkpointField.GetValue(_gm);
        if (cp != _lastCheckpoint) { _lastCheckpoint = cp; Snapshot(); }
    }
}
