
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.XR.Interaction.Toolkit;

//public class SceneTransition : MonoBehaviour
//{
//    [Header("目标场景名称")]
//    [SerializeField]
//    private string targetSceneName =
//        "P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack";

//    private XRBaseInteractable interactable;
//    private bool isLoading = false;

//    private void Awake()
//    {
//        // 获取当前物体上的 XR 交互组件
//        interactable = GetComponent<XRBaseInteractable>();

//        if (interactable == null)
//        {
//            Debug.LogError(
//                "SceneTransition 所在物体没有 XRBaseInteractable！",
//                this
//            );
//        }
//    }

//    private void OnEnable()
//    {
//        if (interactable != null)
//        {
//            interactable.selectEntered.AddListener(OnSelected);
//        }
//    }

//    private void OnDisable()
//    {
//        if (interactable != null)
//        {
//            interactable.selectEntered.RemoveListener(OnSelected);
//        }
//    }

//    // 当左手或右手射线成功选中水晶球时触发
//    private void OnSelected(SelectEnterEventArgs args)
//    {
//        Debug.Log("成功选中 SafeHouse 水晶球！");

//        if (args.interactorObject != null)
//        {
//            Debug.Log(
//                "触发交互的对象：" +
//                args.interactorObject.transform.name
//            );
//        }

//        GoToSafeHouse();
//    }

//    public void GoToSafeHouse()
//    {
//        if (isLoading)
//            return;

//        if (string.IsNullOrEmpty(targetSceneName))
//        {
//            Debug.LogError("目标场景名称为空！");
//            return;
//        }

//        if (!Application.CanStreamedLevelBeLoaded(targetSceneName))
//        {
//            Debug.LogError(
//                "无法加载目标场景，请检查场景名称和 Scenes In Build：" +
//                targetSceneName
//            );
//            return;
//        }

//        isLoading = true;

//        Debug.Log("正在跳转到 P3D 场景：" + targetSceneName);

//        SceneManager.LoadScene(targetSceneName);
//    }
//}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class SceneTransition : MonoBehaviour
{
    [Header("目标场景名称")]
    [SerializeField]
    private string targetSceneName = "P3D_Wallpaper_Carpet_and_CurtainFabric_Materials_Pack";

    [Header("食指扳机按键 (请将手柄的 UI Press 或 Activate 拖入此处)")]
    [SerializeField]
    private InputActionReference indexTriggerAction;

    private XRBaseInteractable interactable;
    private bool isLoading = false;
    private bool isHovering = false;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
    }

    private void OnEnable()
    {
        if (interactable != null)
        {
            // 监听射线是否指着水晶球
            interactable.hoverEntered.AddListener(OnHoverEntered);
            interactable.hoverExited.AddListener(OnHoverExited);
        }

        if (indexTriggerAction != null)
        {
            // 监听食指扳机按下
            indexTriggerAction.action.performed += OnTriggerPressed;
        }
    }

    private void OnDisable()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
        }

        if (indexTriggerAction != null)
        {
            indexTriggerAction.action.performed -= OnTriggerPressed;
        }
    }

    private void OnHoverEntered(HoverEnterEventArgs args) => isHovering = true;
    private void OnHoverExited(HoverExitEventArgs args) => isHovering = false;

    private void OnTriggerPressed(InputAction.CallbackContext context)
    {
        // 只有当射线指着水晶球时，按食指才会触发跳转
        if (isHovering)
        {
            Debug.Log("成功使用食指扳机选中 SafeHouse 水晶球！");
            GoToSafeHouse();
        }
    }

    public void GoToSafeHouse()
    {
        if (isLoading) return;

        if (string.IsNullOrEmpty(targetSceneName)) return;

        isLoading = true;
        SceneManager.LoadScene(targetSceneName);
    }
}

