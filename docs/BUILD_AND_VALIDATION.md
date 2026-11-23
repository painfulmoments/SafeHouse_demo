# Safe House build and validation

The Windows x64 demo loads the Safe House room at startup. The original Unity project retains its two configured scenes and the separate Drift Bottle integration notes. [Upstream source snapshot](https://github.com/maimaimai084/HUB_SH/tree/8e1821bae6c21f352d270e561fe0a25554257ea5).

| Setting | Original source | Windows demo build |
| --- | --- | --- |
| Unity | 2022.3.38f1 | 2022.3.62f2 |
| Universal Render Pipeline | 14.0.11 | 14.0.12 |
| XR Interaction Toolkit | 2.6.3 | 2.6.4 |
| OpenXR Plugin | 1.13.1 | 1.14.3 |

Unity updated these package versions while importing the isolated build copy. The Windows player includes the P3D scene at `Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack.unity`. The dedicated build copy gates the original return-to-Hub button on whether Hub is included, so this single-scene preview skips that action.

- **Source integrity** — 5,672 files matched the Git blobs from upstream `8e1821b`.
- **Build** — Windows x64 player built with 0 errors and 5 build warnings. The Safe House scene opened with 1 camera and 0 missing script components.
- **Desktop startup** — Direct3D 11 initialized and the room's ambient probe reported the P3D scene. Unity adjusted a box collider on one scaled pouf during startup.
- **Headset** — The package includes the OpenXR loader. The smoke test ran without a connected headset and reported `XR_ERROR_FORM_FACTOR_UNAVAILABLE`. Tracking and the complete furniture workflow in Quest Link remain pending.

For controls and setup, use the [English play guide](PLAY_EN.md) or the [中文试玩指南](PLAY_ZH.md).
