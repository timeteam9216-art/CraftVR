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

## Block builder settings

- `controllerRayOrigin`: the controller transform whose forward direction is used for aiming.
- `blockPrefab`: the cube prefab to place.
- `placeAction`: Input System action for placing a block.
- `removeAction`: Input System action for removing a placed block.
- `buildableLayers`: layers that can receive block placement.
- `rayDistance`: maximum reach.
- `gridSize`: block grid spacing.

The script uses Unity's Input System. It does not provide locomotion, a complete VR scene, world saving, multiplayer, or Minecraft runtime integration yet.
