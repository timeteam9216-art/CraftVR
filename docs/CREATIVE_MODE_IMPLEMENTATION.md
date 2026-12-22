# CraftVR Creative Mode: First Walkable World

## Goal

Create a native, immersive Quest 3S creative space where a player can walk around, look in every direction, and interact with objects using VR controllers. This is a build specification, not a claim that the world is already implemented.

## First scene: The Creative Workshop

The first scene should be a small outdoor voxel workshop with:

- A flat grassy build area with a visible grid.
- A simple spawn platform and a clear view of the build area.
- A small table with sample blocks and props.
- A block palette/inventory panel.
- A save-world station and a return-to-home button.
- Soft lighting, a sky, and a few trees or decorative objects.

Keep the first scene small so it runs comfortably on Quest 3S.

## Player movement

- Left controller: teleport movement by default.
- Optional smooth movement setting.
- Right controller: snap turning by default, with optional smooth turning.
- Head tracking controls looking around.
- Provide a simple recenter/return-to-spawn action.
- Do not require room-scale walking.

## Controller interactions

The first interaction prototype should support:

1. Point at a block or prop to highlight it.
2. Press and hold the grab control to pick it up.
3. Move and rotate the held object.
4. Release to drop it.
5. Select a block from the palette and place it on the grid.
6. Remove a placed block with a separate remove action.

Use clear controller hints in the scene. Add a comfortable reach distance and prevent objects from being placed inside the player's head or body.

## Creative building

- Begin with a small set of original placeholder blocks: grass, dirt, stone, wood, and glass.
- Snap placed blocks to a grid so structures line up.
- Allow placement, removal, and undo.
- Show a preview/ghost block before placement.
- Add a reset-world confirmation so accidental resets do not erase a build.

These are CraftVR prototype assets, not Minecraft assets. Do not redistribute Minecraft textures, models, sounds, or game files.

## Saving

Save a CraftVR world locally as structured data containing:

- World name.
- Block type and grid position for each placed block.
- Rotation and position for supported free-placement props.
- Selected environment settings.

Load the saved data to rebuild the scene. Handle corrupted or incompatible saves without crashing.

## Comfort and performance

- Target stable performance on Quest 3S.
- Prefer simple low-poly geometry and shared materials.
- Use object pooling or combined meshes when the build grows.
- Provide teleport and snap-turn defaults, with optional smooth movement and turning.
- Keep menus legible and within comfortable reach.

## Build order

1. Create a native Quest app using Unity with OpenXR and Meta Quest support.
2. Add a 3D scene and verify that it launches in the headset as immersive VR.
3. Add head tracking, controller tracking, teleport, and snap turning.
4. Add grab/release for one test cube.
5. Add grid-based block placement and removal.
6. Add inventory palette, undo, and reset.
7. Add local save/load.
8. Test performance and comfort on the actual Quest 3S.

## Definition of done

The first Creative Mode prototype is done when a player can launch CraftVR on Quest 3S, enter the workshop in immersive VR, move around with the controllers, grab and release a cube, place and remove blocks on the grid, and save/reopen a small build.

## Current status

The existing CraftVR APK is a 2D Android WebView launcher. This document defines the next native VR build; it does not turn the existing APK into a 3D world. A native Unity/OpenXR project and Quest 3S testing are still required.
