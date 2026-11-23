
//using UnityEngine;
//using UnityEngine.InputSystem;
//using UnityEngine.XR.Interaction.Toolkit;

//[RequireComponent(typeof(XRSimpleInteractable))]
//public class FurnitureChanger : MonoBehaviour
//{
//    [Header("按键绑定")]
//    public InputActionReference gripButton;
//    public InputActionReference triggerButton;

//    [Header("家具设置")]
//    public GameObject[] furnitureModels;
//    public float liftHeight = 0.5f;

//    [Header("高级高亮设置 (自发光提亮)")]
//    [Tooltip("悬停时提亮的强度，数值越大越亮 (推荐 0.15 到 0.4)")]
//    [Range(0f, 1f)]
//    public float highlightBrightness = 0.25f;

//    private bool isHovered = false;
//    private bool isElevated = false;
//    private int currentIndex = 0;
//    private Vector3 originalPosition;

//    private MeshRenderer currentRenderer;
//    private Material currentMatInstance;
//    private XRSimpleInteractable interactable;

//    void Start()
//    {
//        originalPosition = transform.position;
//        UpdateFurnitureDisplay();

//        interactable = GetComponent<XRSimpleInteractable>();

//        // 修改点 1：在这里拦截事件，只有左手射线才能触发高亮和状态改变
//        interactable.hoverEntered.AddListener(x =>
//        {
//            if (IsLeftHand(x.interactorObject.transform))
//            {
//                isHovered = true;
//                OnHoverEnter();
//            }
//        });

//        interactable.hoverExited.AddListener(x =>
//        {
//            if (IsLeftHand(x.interactorObject.transform))
//            {
//                isHovered = false;
//                OnHoverExit();
//            }
//        });

//        if (gripButton != null && gripButton.action != null)
//        {
//            gripButton.action.Enable();
//            gripButton.action.performed += OnGripPressed;
//        }
//        if (triggerButton != null && triggerButton.action != null)
//        {
//            triggerButton.action.Enable();
//            triggerButton.action.performed += OnTriggerPressed;
//        }
//    }

//    // 修改点 2：增加一个判断是否为左手的方法
//    private bool IsLeftHand(Transform interactorTransform)
//    {
//        Transform current = interactorTransform;
//        // 沿着层级往上找，只要射线本身或者它的父节点（比如 Left Controller）名字包含 left，就放行
//        while (current != null)
//        {
//            if (current.name.ToLower().Contains("left"))
//            {
//                return true;
//            }
//            current = current.parent;
//        }
//        return false;
//    }

//    private void OnHoverEnter()
//    {
//        if (currentRenderer != null && currentMatInstance != null)
//        {
//            // 开启材质的自发光通道，并注入一层柔和的白光
//            currentMatInstance.EnableKeyword("_EMISSION");
//            currentMatInstance.SetColor("_EmissionColor", new Color(highlightBrightness, highlightBrightness, highlightBrightness));
//        }
//    }

//    private void OnHoverExit()
//    {
//        if (currentRenderer != null && currentMatInstance != null)
//        {
//            // 关闭自发光，瞬间恢复原本的完美材质
//            currentMatInstance.DisableKeyword("_EMISSION");
//            currentMatInstance.SetColor("_EmissionColor", Color.black);
//        }
//    }

//    private void OnGripPressed(InputAction.CallbackContext context)
//    {
//        if (isHovered || isElevated)
//        {
//            isElevated = !isElevated;
//            transform.position = isElevated ? originalPosition + Vector3.up * liftHeight : originalPosition;
//        }
//    }

//    private void OnTriggerPressed(InputAction.CallbackContext context)
//    {
//        if (isElevated)
//        {
//            OnHoverExit(); // 切换前先关掉发光
//            currentIndex++;
//            if (currentIndex >= furnitureModels.Length) currentIndex = 0;
//            UpdateFurnitureDisplay();
//            if (isHovered) OnHoverEnter(); // 切换后如果还指着，点亮新家具
//        }
//    }

//    void UpdateFurnitureDisplay()
//    {
//        for (int i = 0; i < furnitureModels.Length; i++)
//        {
//            if (furnitureModels[i] != null)
//                furnitureModels[i].SetActive(i == currentIndex);
//        }

//        // 刷新获取当前家具的材质实例
//        currentRenderer = GetComponentInChildren<MeshRenderer>(false);
//        if (currentRenderer != null)
//        {
//            currentMatInstance = currentRenderer.material;
//        }
//    }

//    void OnDestroy()
//    {
//        if (gripButton != null && gripButton.action != null)
//            gripButton.action.performed -= OnGripPressed;
//        if (triggerButton != null && triggerButton.action != null)
//            triggerButton.action.performed -= OnTriggerPressed;
//    }
//}




using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRSimpleInteractable))]
public class FurnitureChanger : MonoBehaviour
{
    [Header("按键绑定")]
    public InputActionReference gripButton;
    public InputActionReference triggerButton;

    [Header("家具设置")]
    public GameObject[] furnitureModels;
    public float liftHeight = 0.5f;

    [Header("高级高亮设置 (自发光提亮)")]
    [Tooltip("悬停时提亮的强度，数值越大越亮 (推荐 0.15 到 0.4)")]
    [Range(0f, 1f)]
    public float highlightBrightness = 0.25f;

    private bool isHovered = false;
    private bool isElevated = false;
    private int currentIndex = 0;
    private Vector3 originalPosition;

    private MeshRenderer currentRenderer;
    private Material currentMatInstance;
    private XRSimpleInteractable interactable;

    void Start()
    {
        originalPosition = transform.position;
        UpdateFurnitureDisplay();

        interactable = GetComponent<XRSimpleInteractable>();

        // 修改点 1：变更为判断是否为右手
        interactable.hoverEntered.AddListener(x =>
        {
            if (IsRightHand(x.interactorObject.transform))
            {
                isHovered = true;
                OnHoverEnter();
            }
        });

        interactable.hoverExited.AddListener(x =>
        {
            if (IsRightHand(x.interactorObject.transform))
            {
                isHovered = false;
                OnHoverExit();
            }
        });

        if (gripButton != null && gripButton.action != null)
        {
            gripButton.action.Enable();
            gripButton.action.performed += OnGripPressed;
        }
        if (triggerButton != null && triggerButton.action != null)
        {
            triggerButton.action.Enable();
            triggerButton.action.performed += OnTriggerPressed;
        }
    }

    // 修改点 2：改为 IsRightHand，并识别 "right" 关键字
    private bool IsRightHand(Transform interactorTransform)
    {
        Transform current = interactorTransform;
        while (current != null)
        {
            if (current.name.ToLower().Contains("right"))
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }

    private void OnHoverEnter()
    {
        if (currentRenderer != null && currentMatInstance != null)
        {
            currentMatInstance.EnableKeyword("_EMISSION");
            currentMatInstance.SetColor("_EmissionColor", new Color(highlightBrightness, highlightBrightness, highlightBrightness));
        }
    }

    private void OnHoverExit()
    {
        if (currentRenderer != null && currentMatInstance != null)
        {
            currentMatInstance.DisableKeyword("_EMISSION");
            currentMatInstance.SetColor("_EmissionColor", Color.black);
        }
    }

    private void OnGripPressed(InputAction.CallbackContext context)
    {
        if (isHovered || isElevated)
        {
            isElevated = !isElevated;
            transform.position = isElevated ? originalPosition + Vector3.up * liftHeight : originalPosition;
        }
    }

    private void OnTriggerPressed(InputAction.CallbackContext context)
    {
        if (isElevated)
        {
            OnHoverExit();
            currentIndex++;
            if (currentIndex >= furnitureModels.Length) currentIndex = 0;
            UpdateFurnitureDisplay();
            if (isHovered) OnHoverEnter();
        }
    }

    void UpdateFurnitureDisplay()
    {
        for (int i = 0; i < furnitureModels.Length; i++)
        {
            if (furnitureModels[i] != null)
                furnitureModels[i].SetActive(i == currentIndex);
        }

        currentRenderer = GetComponentInChildren<MeshRenderer>(false);
        if (currentRenderer != null)
        {
            currentMatInstance = currentRenderer.material;
        }
    }

    void OnDestroy()
    {
        if (gripButton != null && gripButton.action != null)
            gripButton.action.performed -= OnGripPressed;
        if (triggerButton != null && triggerButton.action != null)
            triggerButton.action.performed -= OnTriggerPressed;
    }
}