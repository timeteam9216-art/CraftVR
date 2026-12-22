# CraftVR Unity / Quest prototype

This folder contains the first Unity-side interaction scripts for CraftVR Creative Mode.

**Important:** These files are source code, not an installable APK or a complete Unity project. The current Android CraftVR app remains the separate 2D launcher. A Unity project still needs to be created, configured for Android/Meta Quest, and tested on a Quest 3S.

## First prototype target

A small 3D workshop in which the player can aim a controller ray at a surface, place a block on a grid, and remove a block they placed. `CraftVRWorkshopBuilder` creates a placeholder floor, spawn platform, marked build area, five sample block stands, and a directional light when its GameObject starts.

## Required Unity setup

1. Create a 3D Unity project.
2. Install the Input System package.
3. Install XR Plug-in Management and configure OpenXR for Android/Meta Quest.
4. Add XR Interaction Toolkit and its Starter Assets, then set up an XR Origin with controller transforms.
5. Add an empty GameObject named `Workshop Builder` and attach `CraftVRWorkshopBuilder` to generate the placeholder workshop when Play starts. The generated floor has a collider. You can also create your own floor or wall with a collider.
6. Create a cube prefab with a Box Collider and the `CraftVRPlacedBlock` component.
7. Add `CraftVRBlockBuilder` to a scene object. Assign the right controller transform, cube prefab, and two Input Action References in the Inspector.
8. Bind the place action to the controller trigger and the remove action to a suitable controller button. Enable the actions.
9. Build and test on the Quest 3S.

## World entry, palette, and saving

The next starter scripts are now included:

- `CraftVRWorldEntry`: loads a scene named `CraftVRWorld` when its `EnterWorld()` method is called.
- `CraftVRWorldExit`: returns to a scene named `CraftVRHome` when `ReturnHome()` is called.
- `CraftVRBlockPalette`: connects five UI selections to the block builder. Assign the five prefabs and the block builder in the Inspector.
- `CraftVRWorldSaveData`: data classes for saved block records.
- `CraftVRWorldSaveSystem`: saves and reloads CraftVR-placed blocks locally. Register each block prefab with a unique key in its Prefab Entry list, then connect SaveWorld and LoadWorld to UI buttons.

### Scene wiring still required

1. Create scenes named exactly `CraftVRHome` and `CraftVRWorld`, and add both to Build Settings / Build Profiles.
2. In the home scene, add `CraftVRWorldEntry` to a GameObject and connect the Play button's OnClick event to `EnterWorld()`.
3. In the world scene, add the workshop builder and a configured XR Origin. Add a CharacterController and `CraftVRPlayerMovement` to the XR Origin, and assign the headset camera and movement/turn Input Actions.
4. Add `CraftVRBlockBuilder` to a scene object, assign the controller ray, place/remove Input Actions and a block prefab. Connect the palette buttons to the five Select methods.
5. Add `CraftVRWorldSaveSystem`, register the prefabs with unique keys, and connect Save and Load buttons.

These scripts are source-code building blocks only. The Unity scenes, XR packages, input bindings, prefab assignments, Android/Quest settings, and a tested Quest APK have not been created by these GitHub commits. The current installed CraftVR APK will not change until a new Android/Unity build is produced and installed.

## Player movement prototype

`CraftVRPlayerMovement` adds basic headset-facing joystick movement, gravity, and snap turning (45 degrees by default) or optional smooth turning. Add a `CharacterController` to the XR Origin, attach this script to the same XR Origin, assign the headset camera, and assign Input System actions: a `Vector2` move action and a `float` turn action. Bind these to the Quest controller thumbstick using the Input System / XR Interaction Toolkit Starter Assets. Tune the CharacterController height, radius, and center to fit the player. This is starter code and has not yet been tested in a configured Unity Quest project.

## Block builder settings

- `controllerRayOrigin`: the controller transform whose forward direction is used for aiming.
- `blockPrefab`: the cube prefab to place.
- `placeAction`: Input System action for placing a block.
- `removeAction`: Input System action for removing a placed block.
- `buildableLayers`: layers that can receive block placement.
- `rayDistance`: maximum reach.
- `gridSize`: block grid spacing.

The script uses Unity's Input System. It does not provide locomotion, a complete VR scene, world saving, multiplayer, or Minecraft runtime integration yet.
