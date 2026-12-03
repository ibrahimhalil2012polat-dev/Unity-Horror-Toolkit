# Testing Unity Horror Toolkit

## Automated Play Mode tests

1. Install the package into a clean Unity 2022.3 LTS or Unity 6 project.
2. Install Unity Test Framework (com.unity.test-framework) via Package Manager if not already present.
3. In the consuming project's Packages/manifest.json, add the toolkit to the top-level testables array (preserve existing entries):

```json
"testables": ["com.clasicstudio.horror-toolkit"]
```

4. Open Window > General > Test Runner, select PlayMode, and run the toolkit tests. Use normal game time (Time.timeScale = 1).
5. Record the Unity version, Test Framework version, OS and result.

The existing test suite covers key consumption, inventory uniqueness, explicit pickup and missing-key feedback, delayed light restoration, restoration on disable, trigger tag filtering/reset, flashlight toggle/events, battery depletion and recharge, time-based drain, pickup behavior, disabling the flashlight, clamped battery events, scare lifecycle and cleanup, one-shot player filtering, clip selection, ambience scheduler lifecycle, NPC sight range/angle, obstacle blocking, noise filtering and behaviour transitions. Interaction tests cover range, walls, self-colliders, triggers, one-shot reset, locked doors and key pickup. Save/load tests cover inventory persistence, door state persistence, unsafe slot rejection and duplicate Save ID validation. These tests are authored but have not yet been run in Unity.

## Manual checks

- Install in a clean Unity project and check the console for compilation errors.
- Door: toggle repeatedly; test negative angles and initial locked/open states; verify physical rotation and events.
- Key: set up a player inventory and trigger pickup; collect a key, unlock matching door and check duplicate behavior, explicit collection, blocked/unlock sounds and pickup audio.
- Outage: assign initially enabled and disabled lights; verify early restoration, zero duration and disable mid-outage.
- Trigger: enter with a player child collider; check one-shot mode and rearm. Use a trigger collider and Rigidbody.
- Flashlight: configure a Spot Light and input button, check battery depletion, recharge without auto-starting, disable/re-enable the controller, and verify UI events. Test battery collection via a trigger and Rigidbody with full and partial charge.
- Save/load: assign a unique permanent Save ID to every HorrorSaveable, connect the intended component references, save a named slot, change the values, and load it. Verify keys, door state, flashlight charge and on/off state. Repeat after restarting the app and on an Android device. Check duplicate IDs, missing slots and invalid slot names.
- Jumpscare: assign a visual and a dedicated audio source; verify duration, repeated activation, early stop, disable cleanup and trigger rearm. Test audio volume and pause behavior manually.
- Ambience: assign several clips (including null and duplicate entries), verify random timing, no overlap, repeat avoidance, stop/restart, and spatial sound in the editor.
- Enemy AI: bake a NavMesh, configure the agent and patrol points, assign the player and wall layers. Verify patrol, pursuit, blocked sight, last-known search, reported noise, timeout and return to patrol. Check unreachable waypoints and agent disable/re-enable. The automated NPC tests use a disabled agent and do not validate real navigation.
- Interaction: assign a camera, check prompts, E/input action/mobile button, reach, wall occlusion, locked doors, key pickup and one-shot switches.
- LAN: install dependencies, import sample, configure NetworkManager/player prefab, connect two instances, disconnect and reconnect. Test two devices on the same LAN.

No Unity Editor test or build results have been recorded yet.
