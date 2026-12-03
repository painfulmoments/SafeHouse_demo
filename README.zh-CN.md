# 安全屋 · Safe House Demo

安全屋仍在优化中，现提供 Unity 源码。

**在 VR 房间中自由走动，指向椅子、沙发等可交互物件，就地试换家具款式。**

Unity · Windows x64 PC VR · Meta Quest Link／OpenXR

[English](README.md)

![安全屋客厅里的沙发、壁炉和茶几](docs/images/safe-house-preview.jpg)

*画面截自之前录制的安全屋演示。*

## 源码与验证

本仓库包含原 HUB_SH 工程快照与工程文档。源工程记录的版本是 **Unity 2022.3.38f1**（`c5d5a7410213`）。试玩包使用独立副本，通过 **Unity 2022.3.62f2** 构建。 [上游工程快照](https://github.com/maimaimai084/HUB_SH/tree/8e1821bae6c21f352d270e561fe0a25554257ea5) · [构建与依赖版本](docs/BUILD_AND_VALIDATION.md)

想查看源场景时，可克隆仓库，在 Unity Hub 中添加工程根目录，等资源导入后打开 `Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/` 下的 P3D 场景。

Windows 程序已成功构建，桌面启动检查确认进入了 Safe House。头显全流程仍待实测。第三方资源沿用各自的原授权与声明。 [构建与验证记录](docs/BUILD_AND_VALIDATION.md)
