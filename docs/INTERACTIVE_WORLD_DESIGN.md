# CraftVR Interactive World Design

## Purpose

CraftVR should be more than a launcher screen. The Quest 3S home space should be a 3D world that players can enter, explore, customize, and interact with using their VR controllers.

This document describes the first interactive-world milestone. It does not claim that these features are already implemented.

## First playable lobby

The first native VR build should include:

- A 3D spawn area with a clear view of the world and simple navigation.
- Controller-based movement, turning, and jumping.
- Comfortable movement options: teleport movement and smooth movement, plus snap turning and smooth turning.
- A wrist or floating menu that can be opened and used in VR.
- Interactive portal-style stations for Java Edition, Bedrock Edition, the Mod Marketplace, and saved worlds. Until a game integration is ready, a portal should clearly show that it is a planned or unavailable destination rather than pretending to launch a game.

## Interacting and building

Players should be able to:

- Point at and select objects with a controller.
- Grab, move, rotate, and release supported objects.
- Pick up and place blocks on a simple grid.
- Choose block and decoration types from an in-world inventory.
- Undo or reset a placement during the early building prototype.

Start with a small set of original placeholder blocks and props. Do not bundle Minecraft assets or imply that placeholder content is official Minecraft content.

## Personal worlds and saving

After the basic lobby works, add a Creative World mode where players can:

- Place and remove blocks and decorations.
- Change a small set of environment settings such as lighting and sky.
- Save a named world locally and reopen it later.
- Reset a world with a confirmation step.

The first save format should store CraftVR-created objects and settings only. Importing Minecraft worlds can be considered separately after format and licensing requirements are understood.

## Accessibility and comfort

- Provide both teleport and smooth locomotion where practical.
- Provide snap and smooth turning options.
- Keep menus readable and reachable.
- Avoid requiring room-scale movement.
- Include a way to return to the lobby if the player gets stuck.

## Development milestones

1. **Native VR shell:** launch on Quest 3S, enter a 3D lobby, and interact with a basic menu.
2. **Movement and interaction:** controller locomotion, object selection, grabbing, and releasing.
3. **Block building:** grid placement, removal, inventory, and reset.
4. **Creative worlds:** environment customization and local save/load.
5. **Game integrations:** investigate and implement Java and Bedrock entry points separately, with supported versions and clear compatibility information.
6. **Multiplayer:** only after local interaction and saving are stable; then add shared spaces, invitations, and synchronized building.

## Minecraft and mod compatibility

Java and Bedrock are separate integrations and must not be treated as interchangeable. Java support requires a compatible runtime, renderer/VR input path, account and asset handling, and version-specific testing. Mod-loader support such as Forge, Fabric, NeoForge, or Quilt must be verified per Minecraft version and runtime. Bedrock support must use a legitimate supported installation/runtime and must not redistribute proprietary game files.

The Mod Marketplace should display compatibility information and distinguish verified downloads from community-submitted or untested content. Never promise that every mod or version works on Quest.

## Definition of done for the first milestone

The first native VR milestone is complete only when a Quest 3S user can install and launch the native app, enter a real 3D lobby, move around with controllers, open a VR menu, and interact with at least one object. A 2D WebView page or a screenshot is not sufficient.

## Current status

The existing CraftVR Android APK is a 2D WebView launcher prototype. This design is a development plan; the native OpenXR/VR lobby and Minecraft integrations still need to be built and tested.
