# Play Safe House on Windows

[Project home](../README.md) · [中文试玩指南](PLAY_ZH.md) · [Release v0.1.0](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0)

## What you need

- Access to the private GitHub repository.
- A Windows x64 PC that can run Meta Horizon Link.
- A connected Quest 3 and both Touch controllers. The demo uses OpenXR on the PC.
- The complete extracted player folder. The headset runs the PC experience through Quest Link.

## Start the demo

1. Open [Release v0.1.0](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0). Under **Assets**, download [SafeHouse-Windows-x64-v0.1.0.zip](https://github.com/painfulmoments/SafeHouse_demo/releases/download/v0.1.0/SafeHouse-Windows-x64-v0.1.0.zip). The separate **Source code** archives contain the Unity project.
2. Extract all files from the ZIP into one folder. Leave `SafeHouse.exe`, `SafeHouse_Data`, and the libraries in the same directory.
3. Open Meta Horizon Link on the PC. Under **Settings → General → OpenXR Runtime**, choose **Set Meta Horizon Link as active** if needed. Enter Quest Link in the headset with both controllers awake. [Meta's Link setup guide](https://developers.meta.com/vr/documentation/unity/unity-link/)
4. Double-click **`SafeHouse.exe`** on the PC after entering Link. The first scene is Safe House.

## Move and change furniture

| Input | Action |
| --- | --- |
| Left thumbstick | Walk |
| Right thumbstick | Turn |
| Right controller ray | Aim at a supported piece of furniture or room object |
| Right grip | Raise or lower the highlighted object |
| Right trigger | Cycle the raised object's available models |

Try the sofa or a chair first. Keep the right controller aimed at the object, raise it with the grip, and use the trigger to change the model. Press the grip again to lower it.

## Troubleshooting

| What you see | What to check |
| --- | --- |
| The headset stays in the Quest home environment | Confirm that the PC and headset are connected and that you are inside Quest Link before launching. |
| The program opens a PC window and there is no headset view | Set Meta Horizon Link as the active OpenXR runtime, enter Quest Link, then close and reopen the program. |
| The right trigger has no effect | Aim at a supported object and raise it with the right grip before pressing the right trigger. |
| An error mentions missing files or data | Extract the whole ZIP again. Check that `SafeHouse_Data` and the bundled libraries are next to `SafeHouse.exe`. |

The release provides a Windows player. Unity Editor is used only to open or rebuild the source. The [release notes](https://github.com/painfulmoments/SafeHouse_demo/releases/tag/v0.1.0) state which checks have been completed.
