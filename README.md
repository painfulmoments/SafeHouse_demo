# HUB_SH

Unity 项目，包含 Hub 场景和 P3D (safehouse) 场景，并使用 XR Interaction Toolkit 与 OpenXR。

## 开发环境

- **Unity 编辑器：2022.3.38f1**（revision：`c5d5a7410213`）
- Universal Render Pipeline（URP）：14.0.11
- XR Interaction Toolkit：2.6.3
- OpenXR Plugin：1.13.1

Unity 版本以 `ProjectSettings/ProjectVersion.txt` 为准，依赖以 `Packages/manifest.json` 与 `Packages/packages-lock.json` 为准。

## 打开项目

1. 安装 Unity Hub，并安装 **Unity 2022.3.38f1**。
2. 如需构建 Android / Quest 应用，安装该版本对应的 Android Build Support（包括 SDK、NDK 和 OpenJDK）。
3. 克隆本仓库，在 Unity Hub 中添加包含 `Assets`、`Packages`、`ProjectSettings` 的项目根目录。
4. 使用对应版本编辑器打开，等待依赖解析和资源导入。首次导入可能需要较长时间。
5. 打开 `Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack.unity`。

Build Settings 中已启用 Hub 和 P3D 场景。外部 DriftBottle 应用的启动配置请参阅 [LaunchDriftBottleApp_SETUP.md](https://github.com/maimaimai084/HUB_SH/blob/main/LaunchDriftBottleApp_SETUP.md)。

## 仓库内容

保留 Unity 源资源、对应 `.meta` 文件、包配置和项目设置。`Library`、`Temp`、`Logs`、IDE 生成文件、个人设置及构建产物由 `.gitignore` 排除，打开项目时会按需重新生成。

`Assets/Recordings/` 和 `Assets/Recordings.zip` 是未被项目资源引用的录屏输出，仅保留在本地，不随源码上传。

项目包含第三方资源包；使用或分发相关资源时请遵守各自的许可条款。
