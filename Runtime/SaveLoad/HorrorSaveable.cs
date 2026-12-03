using System;
using UnityEngine;

namespace HorrorToolkit
{
    /// <summary>Marks a scene object and selected toolkit components for persistence.</summary>
    [DisallowMultipleComponent]
    public sealed class HorrorSaveable : MonoBehaviour
    {
        [SerializeField, Tooltip("Unique, permanent ID. Keep it unchanged between sessions.")]
        private string saveId;
        [SerializeField] private KeyInventory keyInventory;
        [SerializeField] private DoorController door;
        [SerializeField] private FlashlightController flashlight;

        public string SaveId => saveId;
        [Serializable]
        public sealed class State
        {
            public string id;
            public string[] keys;
            public bool hasDoor;
            public bool doorOpen;
            public bool doorLocked;
            public bool hasFlashlight;
            public float flashlightBattery;
            public bool flashlightOn;
        }

        public State Capture()
        {
            return new State
            {
                id = saveId == null ? string.Empty : saveId.Trim(),
                keys = keyInventory != null ? keyInventory.GetKeys() : Array.Empty<string>(),
                hasDoor = door != null,
                doorOpen = door != null && door.IsOpen,
                doorLocked = door != null && door.IsLocked,
                hasFlashlight = flashlight != null,
                flashlightBattery = flashlight != null ? flashlight.BatteryLevel : 0f,
                flashlightOn = flashlight != null && flashlight.IsOn
            };
        }

        public void Restore(State state)
        {
            if (state == null) return;
            if (keyInventory != null) keyInventory.SetKeys(state.keys);
            if (door != null && state.hasDoor) door.RestoreState(state.doorOpen, state.doorLocked);
            if (flashlight != null && state.hasFlashlight)
                flashlight.RestoreState(state.flashlightBattery, state.flashlightOn);
        }
    }
}