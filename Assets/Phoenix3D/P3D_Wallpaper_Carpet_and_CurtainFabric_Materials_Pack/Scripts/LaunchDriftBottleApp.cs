//using System;
//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;

///// <summary>Launches a separate installed Android app from the existing crystal interactable.</summary>
//[DisallowMultipleComponent]
//public sealed class LaunchDriftBottleApp : MonoBehaviour
//{
//    [Tooltip("Copy the Android Package Name from DriftBottleDemo. Do not use the APK filename.")]
//    [SerializeField] private string targetPackageName = "";

//    [Tooltip("Existing XR Simple Interactable on the crystal's Glass_Shell child.")]
//    [SerializeField] private XRBaseInteractable crystalInteractable;

//    [Tooltip("Minimum seconds between launch attempts, including failed attempts.")]
//    [SerializeField, Min(1f)] private float launchCooldownSeconds = 3f;

//    private XRBaseInteractable subscribedInteractable;
//    private bool launchInProgress = false;
//    private float nextLaunchTime;

//    private void Awake()
//    {
//        if (crystalInteractable == null)
//            crystalInteractable = GetComponent<XRBaseInteractable>();

//        if (crystalInteractable == null)
//        {
//            Debug.LogError("[LaunchDriftBottleApp] Assign the existing crystal XRBaseInteractable in Inspector.", this);
//            enabled = false;
//        }
//    }

//    private void OnEnable()
//    {
//        if (crystalInteractable == null)
//            return;

//        subscribedInteractable = crystalInteractable;
//        // One runtime listener only. Do not also wire this script in Inspector events.
//        subscribedInteractable.activated.AddListener(OnActivated);
//    }

//    private void OnDisable()
//    {
//        if (subscribedInteractable != null)
//            subscribedInteractable.activated.RemoveListener(OnActivated);

//        subscribedInteractable = null;
//    }

//    private void LateUpdate()
//    {
//        if (subscribedInteractable == null || !subscribedInteractable.isActiveAndEnabled)
//            return;

//        // XRI 2.6 normally requires Select unless Allow Hovered Activate is enabled.
//        // Bridge only this crystal, using the controller's existing Activate state.
//        // Leave the ray, controller bindings, manager and other interactables untouched.
//        var hovering = subscribedInteractable.interactorsHovering;
//        for (int i = 0; i < hovering.Count; i++)
//        {
//            var ray = hovering[i] as XRRayInteractor;
//            if (ray == null || !ray.isActiveAndEnabled || !ray.allowActivate ||
//                ray.allowHoveredActivate || ray.hasSelection || ray.xrController == null)
//                continue;

//            if (!ray.xrController.activateInteractionState.activatedThisFrame)
//                continue;

//            subscribedInteractable.activated.Invoke(new ActivateEventArgs
//            {
//                interactorObject = ray,
//                interactableObject = subscribedInteractable
//            });
//            break;
//        }
//    }

//    private void OnActivated(ActivateEventArgs args)
//    {
//        var ray = args.interactorObject as XRRayInteractor;
//        if (ray == null || subscribedInteractable == null ||
//            !subscribedInteractable.interactorsHovering.Contains(ray))
//            return;

//        TryLaunch();
//    }

//    private void TryLaunch()
//    {
//        if (launchInProgress || Time.realtimeSinceStartup < nextLaunchTime)
//        {
//            Debug.LogWarning("[LaunchDriftBottleApp] Repeated activation ignored during launch cooldown.", this);
//            return;
//        }

//        nextLaunchTime = Time.realtimeSinceStartup + Mathf.Max(1f, launchCooldownSeconds);

//#if UNITY_ANDROID && !UNITY_EDITOR
//        string packageName = (targetPackageName ?? string.Empty).Trim();
//        if (string.IsNullOrEmpty(packageName))
//        {
//            Debug.LogError("[LaunchDriftBottleApp] Target Package Name is empty. Copy it from DriftBottleDemo > Project Settings > Player > Android > Package Name.", this);
//            return;
//        }

//        if (packageName == Application.identifier)
//        {
//            Debug.LogError("[LaunchDriftBottleApp] Target is HUB's own package. Enter DriftBottleDemo's package instead.", this);
//            return;
//        }

//        launchInProgress = true;
//        try
//        {
//            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
//            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
//            {
//                if (activity == null)
//                    throw new InvalidOperationException("Unity currentActivity is null.");

//                using (var packageManager = activity.Call<AndroidJavaObject>("getPackageManager"))
//                {
//                    if (packageManager == null)
//                        throw new InvalidOperationException("Android PackageManager is null.");

//                    try
//                    {
//                        using (var appInfo = packageManager.Call<AndroidJavaObject>("getApplicationInfo", packageName, 0))
//                        {
//                            if (appInfo == null)
//                                throw new InvalidOperationException("PackageManager returned null ApplicationInfo.");
//                        }
//                    }
//                    catch (AndroidJavaException exception)
//                    {
//                        if (!exception.Message.Contains("NameNotFoundException"))
//                            throw;

//                        Debug.LogError($"[LaunchDriftBottleApp] Package not found or not visible: {packageName}. Check installation, exact Package Name, device user and AndroidManifest <queries>. Details: {exception.Message}", this);
//                        return;
//                    }

//                    using (var intent = packageManager.Call<AndroidJavaObject>("getLaunchIntentForPackage", packageName))
//                    {
//                        if (intent == null)
//                        {
//                            Debug.LogError($"[LaunchDriftBottleApp] No Launch Intent for {packageName}. Check enabled/exported MAIN + LAUNCHER activity and package visibility.", this);
//                            return;
//                        }

//                        // FLAG_ACTIVITY_NEW_TASK: bring the external app's task forward.
//                        using (var flaggedIntent = intent.Call<AndroidJavaObject>("addFlags", 0x10000000))
//                            activity.Call("startActivity", flaggedIntent);

//                        Debug.Log($"[LaunchDriftBottleApp] startActivity sent for {packageName}.", this);
//                    }
//                }
//            }
//        }
//        catch (Exception exception)
//        {
//            Debug.LogError($"[LaunchDriftBottleApp] Android launch failed for {packageName}: {exception}", this);
//        }
//        finally
//        {
//            launchInProgress = false;
//        }
//#else
//        Debug.Log($"[LaunchDriftBottleApp] Activate received for '{targetPackageName}'. External APK launch requires an Android / Quest device; Editor and Windows do not call Android APIs.", this);
//#endif
//    }

//    private void OnApplicationPause(bool paused)
//    {
//        if (!paused)
//            nextLaunchTime = Time.realtimeSinceStartup + Mathf.Max(1f, launchCooldownSeconds);
//    }
//}




using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[DisallowMultipleComponent]
public class LaunchDriftBottleApp : MonoBehaviour
{
    [Header("Target Android App")]
    [SerializeField]
    private string targetPackageName = "com.myproject.driftbottle";

    [Header("XR Interaction")]
    [SerializeField]
    private XRBaseInteractable crystalInteractable;

    [SerializeField]
    private XRRayInteractor rightHandRay;

    [Header("Launch Settings")]
    [SerializeField]
    private float cooldown = 3f;

    private float nextLaunchTime;

    private void Awake()
    {
        if (crystalInteractable == null)
            crystalInteractable =
                GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (crystalInteractable != null)
            crystalInteractable.activated.AddListener(OnActivated);
    }

    private void OnDisable()
    {
        if (crystalInteractable != null)
            crystalInteractable.activated.RemoveListener(OnActivated);
    }

    private void OnActivated(ActivateEventArgs args)
    {
        // Only accept the right-hand ray.
        if (args.interactorObject != rightHandRay)
            return;

        if (!IsRightRayHovering())
            return;

        LaunchApp();
    }

    private bool IsRightRayHovering()
    {
        return crystalInteractable != null &&
               rightHandRay != null &&
               crystalInteractable.interactorsHovering
                   .Contains(rightHandRay);
    }

    private void LateUpdate()
    {
        // XRI may require Select before Activate.
        // Support right-trigger activation while hovering.
        if (!IsRightRayHovering())
            return;

        if (!rightHandRay.isActiveAndEnabled ||
            !rightHandRay.allowActivate ||
            rightHandRay.xrController == null)
            return;

        // The normal activated event handles this mode.
        if (rightHandRay.allowHoveredActivate)
            return;

        if (rightHandRay.hasSelection)
            return;

        if (rightHandRay.xrController
            .activateInteractionState.activatedThisFrame)
        {
            LaunchApp();
        }
    }

    private void LaunchApp()
    {
        if (Time.realtimeSinceStartup < nextLaunchTime)
            return;

        nextLaunchTime =
            Time.realtimeSinceStartup + Mathf.Max(1f, cooldown);

#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unityPlayer =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity =
                unityPlayer.GetStatic<AndroidJavaObject>(
                    "currentActivity"))
            using (AndroidJavaObject packageManager =
                activity.Call<AndroidJavaObject>(
                    "getPackageManager"))
            using (AndroidJavaObject intent =
                packageManager.Call<AndroidJavaObject>(
                    "getLaunchIntentForPackage", targetPackageName))
            {
                if (intent == null)
                {
                    Debug.LogError(
                        "DriftBottle launch intent unavailable: " +
                        targetPackageName);
                    return;
                }

                const int FlagActivityNewTask = 0x10000000;
                intent.Call<AndroidJavaObject>(
                    "addFlags", FlagActivityNewTask);

                // Ask DriftBottleActivity to restart the Unity experience.
                using (AndroidJavaObject restartIntent =
                    intent.Call<AndroidJavaObject>(
                        "putExtra", "restartExperience", true))
                {
                    activity.Call("startActivity", restartIntent);
                }

                Debug.Log(
                    "Launching DriftBottle: " + targetPackageName);
            }
        }
        catch (Exception e)
        {
            Debug.LogError(
                "Failed to launch DriftBottle: " + e);
        }
#else
        Debug.Log(
            "DriftBottle trigger detected. " +
            "Android launch requires a Quest APK build.");
#endif
    }
}
