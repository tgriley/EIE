using System;
using System.IO;
using UnityEngine;

namespace FindTheExit.Game.Services
{
    [Serializable]
    public sealed class SaveData
    {
        public int BestEndlessStage;
        public bool MuteSound;
        public bool IsFullscreen;
    }

    // Settings and best stage. Every change is applied and saved at once.
    public sealed class GameState
    {
        private readonly string _path;
        private readonly SaveData _data;

        public bool MuteSound => _data.MuteSound;
        public bool IsFullscreen => _data.IsFullscreen;
        public int BestEndlessStage => _data.BestEndlessStage;

        public static string DefaultPath => Path.Combine(Application.persistentDataPath, "save.json");

        public GameState(string path)
        {
            _path = path;
            _data = Load(path);
            ApplyVolume();
        }

        public void ToggleMute()
        {
            _data.MuteSound = !_data.MuteSound;
            ApplyVolume();
            Save();
        }

        public void ToggleFullscreen()
        {
            _data.IsFullscreen = !_data.IsFullscreen;
            Save();
        }

        public void RecordStagesCompleted(int count)
        {
            if (count <= _data.BestEndlessStage) return;
            _data.BestEndlessStage = count;
            Save();
        }

        public void ResetProgress()
        {
            _data.BestEndlessStage = 0;
            Save();
        }

        private void ApplyVolume() => AudioListener.volume = _data.MuteSound ? 0f : 1f;

        private static SaveData Load(string path)
        {
            try
            {
                if (File.Exists(path)) return JsonUtility.FromJson<SaveData>(File.ReadAllText(path)) ?? new SaveData();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                Debug.LogWarning($"Could not read the save file, starting fresh: {ex.Message}");
            }
            return new SaveData();
        }

        private void Save()
        {
            try
            {
                File.WriteAllText(_path, JsonUtility.ToJson(_data, true));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not write the save file: {ex.Message}");
            }
        }
    }
}
