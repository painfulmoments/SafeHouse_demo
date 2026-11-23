# Safe House Demo

**Walk through a VR home and make it your own. Point at a chair, sofa, or other supported object to try a different model in place.**

Unity · Windows x64 PC VR · Meta Quest Link / OpenXR

[Download the Windows demo](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0) · [Play guide](docs/PLAY_EN.md) · [中文主页](README.zh-CN.md) · [中文试玩指南](docs/PLAY_ZH.md)

![The Safe House living room, with a sofa, fireplace, and coffee table](docs/images/safe-house-preview.jpg)

*Frame from a previously recorded Safe House demonstration.*

## Play

The demo opens directly in the **Safe House** scene. It targets a Windows PC with Meta Horizon Link and a connected Quest 3 with two Touch controllers. Allow **2 GB** for the ZIP and extraction. Access to this private repository is required to download it.

| Release attachment | Purpose |
| --- | --- |
| [SafeHouse-Windows-x64-v0.1.0.zip](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SafeHouse-Windows-x64-v0.1.0.zip) | Required. Contains the executable and its runtime files. |
| [SHA256SUMS.txt](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SHA256SUMS.txt) | Optional. Use it to verify the downloaded ZIP. |

1. Download the named Windows ZIP from the **Assets** section of the release. GitHub's **Source code** archives contain the Unity project.
2. Extract the complete ZIP. Keep `SafeHouse.exe`, `SafeHouse_Data`, and the accompanying libraries together.
3. Open **Meta Horizon Link** on the PC and set it as the active OpenXR runtime. Enter **Quest Link** in the headset and wake both controllers.
4. On the PC, double-click **`SafeHouse.exe`** in the extracted folder. Move toward the furniture and try the controls below.

See the [full play guide](docs/PLAY_EN.md) for device setup and troubleshooting.

| Input | Action |
| --- | --- |
| Left thumbstick | Move |
| Right thumbstick | Turn |
| Right controller ray | Point at a supported object to highlight it |
| Right grip | Raise or lower the highlighted object |
| Right trigger | Cycle models while the object is raised |

## Source and validation

This repo contains the [original HUB_SH project snapshot](https://github.com/maimaimai084/HUB_SH/tree/8e1821bae6c21f352d270e561fe0a25554257ea5) and the demo documentation. The source project records **Unity 2022.3.38f1** (`c5d5a7410213`). The release was produced in a separate build copy with **Unity 2022.3.62f2**. [Build versions and checks](docs/BUILD_AND_VALIDATION.md).

To inspect the source scene, clone the repository, add its root in Unity Hub, allow the package import to finish, and open the P3D scene under `Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/`. Download the release ZIP to try the packaged player on a PC without Unity Editor.

The Windows player built successfully and entered Safe House during a desktop startup check. A complete headset playthrough remains pending. Third-party assets retain their original terms and notices. [Build and validation](docs/BUILD_AND_VALIDATION.md).
