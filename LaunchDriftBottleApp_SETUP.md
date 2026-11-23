# Quest 3 外部 DriftBottle APK 启动配置

## 本次检查和新增内容

- Unity 2022.3.38f1，实际安装 XRI 2.6.3（Samples 文件夹名称仍为 2.5.4）。
- Build Settings 已启用 Hub 和 P3D 场景。
- Hub 场景路径：`Assets/Phoenix3D/P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack/Scenes/Hub.unity`。
- Drift Bottle 的现有层级为 `Hub_UI_Center/Canvas_DriftBottle/Glass_Shell`，并非一个实际名为 DriftBottle 的 GameObject。该 Glass_Shell 有 SphereCollider、XR Simple Interactable（XRBaseInteractable 子类）、HoverElevate；悬停动画事件已配置，Activated 列表为空。
- SafeHouse 的另一个 Glass_Shell 使用 SceneTransition，通过悬停和 InputAction 进行内部场景跳转；本次不修改它。它的 Activated 中有一个方法名为空的无效条目，也不处理。
- Hub 通过 XR Interaction Setup 引用 XR Origin，左右射线继承 Ray Interactor prefab，其 Allow Hovered Activate 为关闭。左右 Activate 的默认绑定分别是 LeftHand/TriggerButton 和 RightHand/TriggerButton。
- HUB 自己的包名为 `com.myproject.hubsh`，这不是 DriftBottleDemo 的包名。当前项目未找到可确认的目标包名。
- 本次只新增 LaunchDriftBottleApp.cs、对应 .meta 和本说明；没有改写任何已有场景、脚本、预制体、Player Settings 或 APK，也没有启动构建。

## 挂载和 Inspector

1. 在 Unity 中打开上述 Hub 场景，等待新脚本导入。
2. 选中 `Hub_UI_Center/Canvas_DriftBottle/Glass_Shell`，Add Component → LaunchDriftBottleApp。不要添加第二个 XR Simple Interactable。
3. Crystal Interactable 拖入同一物体已有的 XR Simple Interactable。挂载在同一物体时，脚本也可以自动获取。
4. 如果希望脚本挂在语义上的入口根节点 `Canvas_DriftBottle`，也可以只在该根节点挂一次，再将子节点 Glass_Shell 的 XR Simple Interactable 拖入 Crystal Interactable。
5. Target Package Name：从 DriftBottleDemo 工程复制真实包名，默认故意为空。不能填写 DriftBottleDemo、APK 文件名或 HUB 的包名。
6. Launch Cooldown Seconds：默认 3 秒，最小 1 秒。成功、失败、Editor 提示均有冷却；从其他应用回到 HUB 后重新冷却，之后可再次启动。
7. 不要在 Activated、Select Entered 或其他事件中再次绑定此脚本。脚本自动且只订阅自己的一份 activated 回调，禁用时只移除自己的回调，保留已有动画等监听。
8. 保留现有 Collider、悬停事件、XR Origin、Manager、射线和输入绑定。
9. 按用户确认后的流程保存 Hub 场景；本次未替你保存或改写场景。

## 无需 Grip 的实现方式

脚本优先接收现有 XRBaseInteractable.activated 事件，并检查触发者是当前悬停这颗球的 XRRayInteractor。

XRI 2.6 原生在没有 Select 且 Allow Hovered Activate 关闭时不会发 activated。为遵守“不修改射线设置”，脚本在 LateUpdate 只检查悬停当前球的射线，读取其现有控制器 activateInteractionState.activatedThisFrame，并转发到同一个 activated 事件。不读取 Grip/Select 输入，不启用或重绑任何 InputAction。

如果射线已经启用 Allow Hovered Activate 或处于 Select，补充转发分支不会运行，避免与原生事件重复。若射线当前选择了另一个物体，请先释放它；脚本不会抢占正在进行的其他交互。左手瞄准并按左食指扳机、右手瞄准并按右食指扳机均可；不采用一手瞄准、另一手按扳机的跨手触发方式。

## 确认包名

打开独立的 DriftBottleDemo 项目：Project Settings → Player → Android → Other Settings → Identification → Package Name。复制该字段完整的 application identifier，区分大小写，不要修改它。若该工程的设置在 APK 构建后改过，以设备上已安装 APK 的真实包名为准。

可用 Android SDK 自带工具核对原 APK：

```powershell
aapt dump badging "实际路径\DriftBottleDemo.apk"
```

读取输出 `package: name='...'` 中的内容，或用 `apkanalyzer manifest application-id`。

设备查询（不卸载、不修改应用）：

```powershell
adb devices
adb shell pm list packages
adb shell pm path 这里替换为真实包名
```

## AndroidManifest.xml：正式构建前需完成

当前 Assets 内没有自定义 AndroidManifest.xml。Android 11+、target API 30+ 下，PackageManager 的安装检查和 Launch Intent 查询受包可见性过滤。HUB 的 Target API 为 Automatic，不能依赖旧系统行为。

在 HUB 的 Player Settings → Android → Publishing Settings 中启用 Custom Main Manifest，让 Unity 生成适用于当前项目的 `Assets/Plugins/Android/AndroidManifest.xml`；若届时已经存在，直接编辑合并，不覆盖其内容。在 `<manifest>` 内、与 `<application>` 同级增加下面片段；若已有 `<queries>`，只增加内部 `<package>`。以下中文占位内容必须替换为和 Inspector 完全一致的真实包名：

```xml
<queries>
    <package android:name="替换为DriftBottleDemo真实包名" />
</queries>
```

根元素保留或声明 `xmlns:android="http://schemas.android.com/apk/res/android"`。保留 Unity/Quest 所有已有 Activity、权限和 XR metadata，不替换整个 manifest。不需要 QUERY_ALL_PACKAGES、存储权限、安装 APK 权限或运行时权限申请。

目标 APK 正常存在可启动的 MAIN + LAUNCHER Activity 时，不需要修改 DriftBottleDemo。getLaunchIntentForPackage 返回 null 时，检查其原始 Manifest 是否有启用且可供外部启动的启动 Activity。该 API 会按 Android 的标准启动入口查找，不使用 SceneManager，也不猜测 Activity 类名。

参考：
- https://developer.android.com/training/package-visibility/declaring
- https://developer.android.com/reference/android/content/pm/PackageManager#getLaunchIntentForPackage(java.lang.String)
- 本地 XRI 源码 `Library/PackageCache/com.unity.xr.interaction.toolkit@2.6.3/Runtime/Interaction/Interactors/XRBaseControllerInteractor.cs` 的 shouldActivate / GetActivateTargets。

## 确认后重新打包 HUB

1. 完成挂载、真实包名、Manifest queries 并保存 Hub 场景。
2. File → Build Settings → Android；如尚未切换则 Switch Platform。保持 Hub 第一、P3D 第二。
3. 保留现有包名 `com.myproject.hubsh`、XR/OpenXR、ARM64/IL2CPP、签名和其他已能工作的 Quest 设置，不修改 DriftBottleDemo 的项目。
4. 可开启 Development Build 以便排查。点击 Build，将结果保存到新文件名，例如 `HUB_SH_DriftBottle_Test.apk`，不要覆盖现有 HUB_SH.apk。此处只是操作说明，本次没有构建。
5. 获得用户安装授权后，用原有侧载工具安装测试包，或 `adb install -r "实际路径\HUB_SH_DriftBottle_Test.apk"`。这会更新设备上的同包名 HUB，须使用兼容签名；不要通过卸载解决签名问题，以免清除数据。磁盘上原 APK 不会因此被覆盖。

## Quest 3 验证

1. 确认两 APK 在同一设备用户下安装，先从 Quest 应用库/未知来源手动运行 DriftBottleDemo，确认其本身正常。
2. 启动更新后的 HUB，进入 HUB 场景，等待初始化及 3 秒冷却。
3. 不按 Grip，左射线瞄准 Drift Bottle，按左食指扳机，确认切到独立 DriftBottle 应用。
4. 通过 Quest 系统菜单切回 HUB，松开扳机、等待冷却，再用右射线和右食指扳机重复。
5. 验证仅瞄准不按扳机、仅按 Grip、射线未瞄准时按扳机均不会启动。快速连续按扳机应有忽略重复触发的警告。
6. 双手同时瞄准时，移开一只手后另一只手仍可激活；脚本按实时悬停列表判断，不使用单一 hover 布尔值。
7. Editor/Windows 中只验证交互日志，不调用 Android API。
8. 如需验证错误处理，用测试构建分别验证包名为空、故意填错、不可启动的已安装包；不要为测试卸载或删除现有 APK。未安装与错误包名在 PackageManager 层通常都是 NameNotFoundException，日志同时提示安装和 queries。
9. 最后回归 HUB → P3D 原有内部跳转。

日志：用 Unity Android Logcat，或 `adb logcat -s Unity ActivityTaskManager AndroidRuntime`，搜索 `[LaunchDriftBottleApp]`。`startActivity sent` 表示系统已接受调用，不代表目标应用已经完成加载；目标自身崩溃需要检查其日志。

## 验证范围

使用本机 Unity 编译器和项目现有程序集分别编译 Editor / Android 条件分支；这不是 APK 构建。没有连接 Quest 执行真机验证。真实包名、Manifest queries、场景挂载及设备运行仍需按以上步骤完成。
