using System;
using System.Collections.Generic;
using UnityEngine;

namespace HorrorToolkit
{
    [DisallowMultipleComponent]
    public sealed class KeyInventory : MonoBehaviour
    {
        private readonly HashSet<string> keys = new HashSet<string>(StringComparer.Ordinal);
        public bool AddKey(string keyId) => !string.IsNullOrWhiteSpace(keyId) && keys.Add(keyId.Trim());
        public bool HasKey(string keyId) => !string.IsNullOrWhiteSpace(keyId) && keys.Contains(keyId.Trim());
        public bool RemoveKey(string keyId) => !string.IsNullOrWhiteSpace(keyId) && keys.Remove(keyId.Trim());

        /// <summary>Returns a stable snapshot of the unique key IDs.</summary>
        public string[] GetKeys()
        {
            var result = new string[keys.Count];
            keys.CopyTo(result);
            Array.Sort(result, StringComparer.Ordinal);
            return result;
        }

        /// <summary>Replaces the inventory with the supplied key IDs.</summary>
        public void SetKeys(IEnumerable<string> keyIds)
        {
            keys.Clear();
            if (keyIds == null) return;
            foreach (string keyId in keyIds) AddKey(keyId);
        }
    }
}