# CraftVR

CraftVR is an early Android launcher-interface prototype intended for exploration on a Meta Quest 3S.

## Current status

This repository contains a basic Android WebView shell and a launcher interface preview. It is **not yet a working Minecraft launcher** and does not currently include a Minecraft Java runtime, Bedrock integration, mod downloads, account login, or immersive VR rendering.

## Project structure

- `app/src/main/AndroidManifest.xml` — Android app manifest
- `app/src/main/java/com/craftvr/launcher/MainActivity.java` — WebView activity
- `app/src/main/assets/index.html` — launcher interface

## Build

Open this project in an Android Gradle environment with Android SDK Platform 35 and Android Gradle Plugin 8.7.3. Build the debug APK with:

```bash
./gradlew :app:assembleDebug
```

The APK is normally written to `app/build/outputs/apk/debug/app-debug.apk`.

## Important

A successful build only packages the interface preview. It does not make Minecraft playable.
