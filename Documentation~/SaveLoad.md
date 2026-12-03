# Save and Load

Save slots are JSON files stored in `Application.persistentDataPath`. This location persists across application restarts on supported platforms, including Android.

## Setup

1. Add `SaveSystem` to one active GameObject in the scene.
2. Add `HorrorSaveable` to each scene object whose toolkit state should persist.
3. Give every HorrorSaveable a unique, permanent Save ID. IDs are case-sensitive and must remain unchanged between sessions. Include inactive objects when checking for duplicates.
4. Assign the optional `KeyInventory`, `DoorController`, and/or `FlashlightController` references.
5. Call `SaveSystem.Save()` and `SaveSystem.Load()` from UI buttons, checkpoints, or game flow.

## Example

```csharp
using UnityEngine;
using HorrorToolkit;

public sealed class SaveMenu : MonoBehaviour
{
    [SerializeField] private SaveSystem saveSystem;

    public void SaveGame()
    {
        if (!saveSystem.Save("checkpoint_01"))
            Debug.LogError("Could not save the game.");
    }

    public void LoadGame()
    {
        if (!saveSystem.Load("checkpoint_01"))
            Debug.LogWarning("No valid save was loaded.");
    }
}
```

Slot names may contain letters, numbers, hyphens and underscores. The default slot is `autosave`. Use `DeleteSlot("checkpoint_01")` to remove a slot.

## Persisted state and limitations

- Key inventory: unique key IDs.
- Doors: open/closed and locked/unlocked state.
- Flashlight: normalized battery level and on/off state.
- Objects without a matching ID in the save file are left unchanged.
- This module does not save player position, scene transitions, arbitrary custom scripts, enemy state, collected pickup activation, or network state. It does not load scenes or instantiate missing objects.
- Save and load are synchronous file operations. Call them at deliberate save points, not every frame.
