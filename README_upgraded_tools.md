# Upgraded Project Tools for MaxPayne2 - iOS
This archive contains Editor tools and gameplay scripts to help upgrade your existing Unity project to URP and prepare an iOS build.

**Important:** I cannot run Unity in this environment. These tools must be placed into your Unity project's `Assets/` folder and executed inside the Unity Editor on your machine (preferably macOS with Unity installed if you want to build for iOS).

## What is included
- `Assets/Editor/UpgradeTools/URPSetup.cs` -> creates a URP asset and applies it (then you must upgrade materials using Unity menu)
- `Assets/Editor/UpgradeTools/TexturePostprocessor.cs` -> asset postprocessor to set iOS texture import settings (ASTC 6x6)
- `Assets/Editor/UpgradeTools/BuildAndExport.cs` -> menu commands to build iOS and export an upgraded unitypackage
- `Assets/Scripts/` -> PlayerController, SimpleEnemyAI, BulletTimeManager sample scripts
- `README.md` (this file)

## How to use
1. Unzip this archive into the root of your Unity project so paths like `Assets/Editor/UpgradeTools/...` exist.
2. Open the project in Unity (recommended: Unity 2022.3 LTS)
3. Let Unity compile scripts. From menu: `UpgradeTools -> 1 - Create & Apply URP Asset`.
4. After creating URP asset, run Unity's material upgrade: `Edit -> Render Pipeline -> Universal Render Pipeline -> Upgrade Project Materials to URP Materials`.
5. Reimport textures in `Assets/Textures/` or move textures there to apply ASTC settings, or edit `TexturePostprocessor.cs` to match your texture folder structure.
6. Add your scenes to Build Settings (File -> Build Settings).
7. From menu: `UpgradeTools -> 4 - Build iOS (IL2CPP ARM64)` to generate an Xcode project at `Builds/iOS`.
8. Optionally: `UpgradeTools -> 5 - Export Upgraded UnityPackage` to create `Builds/UpgradedPackage.unitypackage`.

## Notes & Limitations
- These tools **do not** convert every material perfectly. Manual tweaks may be needed for some shaders or custom materials.
- You must test on actual iOS devices and profile with Xcode Instruments.
- If you want, I can provide additional scripts (CoverSystem, Behaviour Tree examples, Addressables automation) — tell me which one you want next.
