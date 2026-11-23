# 在 Windows 上试玩安全屋

[中文主页](../README.zh-CN.md) · [English play guide](PLAY_EN.md) · [v0.1.0 下载页](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0)

## 需要准备

- 此私有 GitHub 仓库的访问权限。
- 能运行 Meta Horizon Link 的 Windows x64 电脑。
- 一台已连接的 Quest 3 和两只 Touch 手柄。程序在电脑端使用 OpenXR。
- 完整解压的试玩文件夹。头显通过 Quest Link 进入电脑端场景。

## 启动试玩

1. 进入 [v0.1.0 发布页](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0)，在 **Assets（附件）** 中下载 [SafeHouse-Windows-x64-v0.1.0.zip](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SafeHouse-Windows-x64-v0.1.0.zip)。下载这个指定的试玩附件，**Source code** 压缩包用于获取源码。
2. 将 ZIP 完整解压到同一个文件夹。把 `SafeHouse.exe`、`SafeHouse_Data` 和运行库放在一起。
3. 在 PC 打开 Meta Horizon Link。需要时在 **设置 → 常规 → OpenXR Runtime** 将 Meta Horizon Link 设为活动运行时。在头显内进入 **Quest Link**，唤醒两只手柄。[Meta 的 Link 设置指南](https://developers.meta.com/vr/documentation/unity/unity-link/)
4. 进入 Link 后，在 Windows 上双击 **`SafeHouse.exe`**。程序会从安全屋场景开始。

## 移动与更换家具

| 操作 | 功能 |
| --- | --- |
| 左摇杆 | 移动 |
| 右摇杆 | 转向 |
| 右手柄射线 | 瞄准可交互的家具或摆件 |
| 右手柄侧握键 | 抬起或放下高亮物件 |
| 右手柄扳机 | 抬起后切换物件款式 |

可以先试试沙发或椅子。用右手柄指向家具，按侧握键将它抬起，按扳机更换款式。再次按侧握键即可放下。

## 常见问题

| 现象 | 建议 |
| --- | --- |
| 还停留在 Quest 主界面 | 确认电脑与头显已连接，先进 Quest Link，再启动程序。 |
| 电脑窗口打开后，头显里没有场景 | 确认 Meta Horizon Link 是活动 OpenXR 运行时，进入 Quest Link 后关闭并重新打开程序。 |
| 右扳机没有反应 | 瞄准可交互物件，先用右侧握键抬起，再按右扳机。 |
| 提示找不到文件或数据 | 重新完整解压，确认 `SafeHouse_Data` 和运行库与 `SafeHouse.exe` 同目录。 |

发布页提供 Windows 试玩程序，只有查看或重建源码时才需要 Unity 编辑器。已经完成的检查见[发布说明](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0)。
