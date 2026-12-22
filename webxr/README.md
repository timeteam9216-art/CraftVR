# CraftVR WebXR test world

This is the first browser-based 3D world prototype for testing on Meta Quest Browser. It is not Minecraft, does not load Java/Bedrock, and is not a standalone APK.

## Publish with GitHub Pages
1. Open the repository on GitHub.
2. Open **Settings → Pages**.
3. Under **Build and deployment**, choose **Deploy from a branch**.
4. Choose branch **main** and folder **/webxr**, then Save.
5. Wait for GitHub Pages to publish. The page address will be:
   https://timeteam9216-art.github.io/CraftVR/

## Test
1. Open that HTTPS page in Meta Quest Browser.
2. Allow any VR permission prompt.
3. Tap **ENTER VR**.
4. Point either controller at the ground or a block and press trigger to place a block. Squeeze to remove a block.
5. Choose a block color before entering VR.

Desktop testing: WASD/arrow keys move, click places, right-click removes. This prototype has no world saving yet; reloading resets the scene.

## Notes
- Uses Three.js from jsDelivr, so the Quest Browser needs an internet connection.
- WebXR requires a secure HTTPS origin and a compatible browser/device.
- This is a prototype; controller behavior and performance still need testing on the actual headset.
