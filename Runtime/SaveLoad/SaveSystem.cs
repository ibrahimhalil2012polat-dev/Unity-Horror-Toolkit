using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HorrorToolkit
{
    /// <summary>Stores named JSON save slots under Application.persistentDataPath.</summary>
    [DisallowMultipleComponent]
    public sealed class SaveSystem : MonoBehaviour
    {
        [Serializable]
        private sealed class SaveFile
        {
            public int formatVersion = 1;
            public HorrorSaveable.State[] objects;
        }

        public bool Save(string slotName = "autosave")
        {
            if (!TryGetPath(slotName, out string path)) return false;
            try
            {
                HorrorSaveable[] saveables = FindObjectsOfType<HorrorSaveable>(true);
                var states = new List<HorrorSaveable.State>(saveables.Length);
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (HorrorSaveable saveable in saveables)
                {
                    if (saveable == null) continue;
                    string id = saveable.SaveId == null ? string.Empty : saveable.SaveId.Trim();
                    if (id.Length == 0 || !ids.Add(id))
                    {
                        Debug.LogError("Horror Toolkit Save: every active or inactive HorrorSaveable needs a unique, non-empty Save ID.", saveable);
                        return false;
                    }
                    states.Add(saveable.Capture());
                }

                string json = JsonUtility.ToJson(new SaveFile { objects = states.ToArray() }, true);
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temporaryPath = path + ".tmp";
                File.WriteAllText(temporaryPath, json);
                if (File.Exists(path)) File.Delete(path);
                File.Move(temporaryPath, path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Horror Toolkit Save failed: " + exception.Message, this);
                return false;
            }
        }

        public bool Load(string slotName = "autosave")
        {
            if (!TryGetPath(slotName, out string path) || !File.Exists(path)) return false;
            try
            {
                SaveFile data = JsonUtility.FromJson<SaveFile>(File.ReadAllText(path));
                if (data == null || data.formatVersion != 1 || data.objects == null) return false;

                var savedById = new Dictionary<string, HorrorSaveable.State>(StringComparer.Ordinal);
                foreach (HorrorSaveable.State state in data.objects)
                {
                    if (state == null || string.IsNullOrWhiteSpace(state.id) || savedById.ContainsKey(state.id))
                        return false;
                    savedById.Add(state.id, state);
                }

                HorrorSaveable[] saveables = FindObjectsOfType<HorrorSaveable>(true);
                var sceneIds = new HashSet<string>(StringComparer.Ordinal);
                foreach (HorrorSaveable saveable in saveables)
                {
                    if (saveable == null) continue;
                    string id = saveable.SaveId == null ? string.Empty : saveable.SaveId.Trim();
                    if (id.Length == 0 || !sceneIds.Add(id))
                    {
                        Debug.LogError("Horror Toolkit Load: every active or inactive HorrorSaveable needs a unique, non-empty Save ID.", saveable);
                        return false;
                    }
                }

                foreach (HorrorSaveable saveable in saveables)
                {
                    if (saveable != null && savedById.TryGetValue(saveable.SaveId.Trim(), out HorrorSaveable.State state))
                        saveable.Restore(state);
                }
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Horror Toolkit Load failed: " + exception.Message, this);
                return false;
            }
        }

        public bool DeleteSlot(string slotName = "autosave")
        {
            if (!TryGetPath(slotName, out string path)) return false;
            try
            {
                if (File.Exists(path)) File.Delete(path);
                if (File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Horror Toolkit could not delete save slot: " + exception.Message, this);
                return false;
            }
        }

        private static bool TryGetPath(string slotName, out string path)
        {
            path = null;
            if (string.IsNullOrWhiteSpace(slotName)) return false;
            string slot = slotName.Trim();
            foreach (char character in slot)
                if (!char.IsLetterOrDigit(character) && character != '-' && character != '_')
                    return false;
            path = Path.Combine(Application.persistentDataPath, slot + ".json");
            return true;
        }
    }
}