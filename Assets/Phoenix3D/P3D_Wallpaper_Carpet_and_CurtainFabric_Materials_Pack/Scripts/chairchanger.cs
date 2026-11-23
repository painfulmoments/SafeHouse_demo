using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRSimpleInteractable))]
public class ChairChanger : MonoBehaviour
{
    [Header("按键绑定 (千万别绑串了)")]
    [Tooltip("绑定中指 Grip: 控制起降")]
    public InputActionReference gripButton;
    [Tooltip("绑定食指 Trigger: 控制变身")]
    public InputActionReference triggerButton;

    [Header("椅子设置")]
    public GameObject[] chairModels;
    public float liftHeight = 0.5f;

    private bool isHovered = false;
    private bool isElevated = false;
    private int currentIndex = 0;
    private Vector3 originalPosition;
    private XRSimpleInteractable interactable;

    void Start()
    {
        // 记录出生点并显示默认椅子
        originalPosition = transform.position;
        UpdateChairDisplay();

        // 自动挂载射线监听，确保 Hover 状态百分百准确
        interactable = GetComponent<XRSimpleInteractable>();
        interactable.hoverEntered.AddListener(x => isHovered = true);
        interactable.hoverExited.AddListener(x => isHovered = false);

        // 注册中指按键事件
        if (gripButton != null && gripButton.action != null)
        {
            gripButton.action.Enable();
            gripButton.action.performed += OnGripPressed;
        }

        // 注册食指按键事件
        if (triggerButton != null && triggerButton.action != null)
        {
            triggerButton.action.Enable();
            triggerButton.action.performed += OnTriggerPressed;
        }
    }

    // 按下中指时触发
    private void OnGripPressed(InputAction.CallbackContext context)
    {
        // 逻辑：只有射线指着它，或者它已经在空中时，才允许起降
        if (isHovered || isElevated)
        {
            isElevated = !isElevated;
            transform.position = isElevated ? originalPosition + Vector3.up * liftHeight : originalPosition;
        }
    }

    // 按下食指时触发
    private void OnTriggerPressed(InputAction.CallbackContext context)
    {
        // 逻辑：只有椅子悬空时，按食指才能切换
        if (isElevated)
        {
            currentIndex++;
            if (currentIndex >= chairModels.Length) currentIndex = 0; // 循环切
            UpdateChairDisplay();
        }
    }

    void UpdateChairDisplay()
    {
        for (int i = 0; i < chairModels.Length; i++)
        {
            if (chairModels[i] != null)
                chairModels[i].SetActive(i == currentIndex);
        }
    }

    // 良好的习惯：脚本销毁时注销按键事件，防止内存报错
    void OnDestroy()
    {
        if (gripButton != null && gripButton.action != null)
            gripButton.action.performed -= OnGripPressed;
        if (triggerButton != null && triggerButton.action != null)
            triggerButton.action.performed -= OnTriggerPressed;
    }
}