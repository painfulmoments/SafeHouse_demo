# 安全屋 · Safe House Demo

**在 VR 房间中自由走动，指向椅子、沙发等可交互物件，就地试换家具款式。**

Unity · Windows x64 PC VR · Meta Quest Link／OpenXR

[下载 Windows 试玩版](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0) · [中文试玩指南](docs/PLAY_ZH.md) · [English](README.md)

![安全屋客厅里的沙发、壁炉和茶几](docs/images/safe-house-preview.jpg)

*画面截自之前录制的安全屋演示。*

## 试玩

试玩版启动后直接进入 **Safe House** 场景。目标设备为支持 Meta Horizon Link 的 Windows 电脑、Quest 3 和两只 Touch 手柄。为下载和解压预留 **2 GB** 空间。可从 GitHub 公开发行页下载 ZIP。

| Release 附件 | 用途 |
| --- | --- |
| [SafeHouse-Windows-x64-v0.1.0.zip](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SafeHouse-Windows-x64-v0.1.0.zip) | 必要文件，包含试玩程序和运行资源。 |
| [SHA256SUMS.txt](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SHA256SUMS.txt) | 可选，用于核对下载文件的完整性。 |

1. 在发布页的 **Assets（附件）** 中下载表中的 Windows ZIP。GitHub 自动生成的 **Source code** 压缩包用于获取 Unity 源码。
2. 将 ZIP 完整解压，保留同目录下的 `SafeHouse.exe`、`SafeHouse_Data` 文件夹和运行库。
3. 在电脑上打开 **Meta Horizon Link**，将其设为活动 OpenXR 运行时。在头显内进入 **Quest Link**，唤醒两只手柄。
4. 在解压目录双击 **`SafeHouse.exe`**，走到家具附近，按下表操作。

设备设置和常见问题见[完整试玩指南](docs/PLAY_ZH.md)。

| 操作 | 功能 |
| --- | --- |
| 左摇杆 | 移动 |
| 右摇杆 | 转向 |
| 右手柄射线 | 指向并高亮可交互物件 |
| 右手柄侧握键 | 抬起或放下高亮物件 |
| 右手柄扳机 | 在物件抬起时切换款式 |

## 源码与验证

本仓库包含原 HUB_SH 工程快照与试玩文档。源工程记录的版本是 **Unity 2022.3.38f1**（`c5d5a7410213`）。试玩包使用独立副本，通过 **Unity 2022.3.62f2** 构建。 [上游工程快照](https://github.com/maimaimai084/HUB_SH/tree/8e1821bae6c21f352d270e561fe0a25554257ea5) · [构建与依赖版本](docs/BUILD_AND_VALIDATION.md)

想查看源场景时，可克隆仓库，在 Unity Hub 中添加工程根目录，等资源导入后打开 `Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/` 下的 P3D 场景。普通试玩请下载发布页的 Windows ZIP，电脑无需安装 Unity 编辑器。

Windows 程序已成功构建，桌面启动检查确认进入了 Safe House。头显全流程仍待实测。第三方资源沿用各自的原授权与声明。 [构建与验证记录](docs/BUILD_AND_VALIDATION.md)
