# CraftVR Native VR Roadmap

## Product goal

CraftVR is intended to become a Quest 3S app with its own immersive home space and separate entry points for Minecraft Java and Bedrock. It should eventually manage compatible mods, modpacks, resource packs, shaders, and saved profiles.

## Current repository status

The existing Android app is a 2D WebView launcher prototype. It is not an immersive VR app and does not contain either Minecraft game runtime. Keep this working prototype intact while the native VR app is developed separately.

## Architecture direction

Build the immersive Quest experience as a native Android/OpenXR application. Unity with OpenXR and Meta Quest support is the proposed starting stack because it provides a practical route to Quest controller input, 3D scenes, Android packaging, and headset deployment.

Keep game integrations behind separate adapters:
- Java adapter: a compatible Java runtime, Minecraft version assets, authentication, renderer/VR input, and supported mod-loader integration.
- Bedrock adapter: a legitimate supported Bedrock installation/runtime integration; do not bundle or redistribute proprietary game files.
- Content manager: metadata, compatibility checks, user-selected downloads, and per-version/per-loader profiles.

The lobby and launcher must remain usable even when a game runtime is unavailable.

## Milestones

### 1. Native CraftVR lobby
- Launch directly into a CraftVR-branded 3D environment.
- Support Quest 3S controller-based movement, turning, and menu selection.
- Add portal-style destinations for Java, Bedrock, Mods, Modpacks, and Settings.
- Include a safe fallback menu for users who cannot use room-scale movement.

### 2. Personalization
- Select built-in lobby scenes and later import user-provided background images.
- Save preferences locally.
- Add profiles and per-game settings.

### 3. Content management
- Build a mod and modpack catalogue with source, version, loader, dependencies, and compatibility metadata.
- Support Forge, Fabric, NeoForge, and Quilt only where the selected Minecraft version and runtime can actually run them.
- Add resource-pack and shader management with device-performance warnings.
- Do not advertise an item as installable until download, validation, and installation have been implemented and tested.

### 4. Game integrations
- Integrate Java first with a clearly documented list of tested Minecraft versions and mod loaders.
- Investigate Bedrock integration separately; availability depends on supported licensed runtime access.
- Preserve local worlds and provide backups before changing game versions or mod profiles.

## Engineering rules

- Never report a game version, loader, mod, or feature as supported without a successful Quest 3S test.
- Do not redistribute Minecraft binaries, assets, or other proprietary game files.
- Keep the existing WebView prototype buildable until the native app has a verified replacement.
- Test each milestone on the actual Quest 3S, not only in an editor or emulator.
