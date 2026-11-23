using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ReturnToHub : MonoBehaviour
{
    [Header("右手中指A键的输入引用")]
    public InputActionReference aButtonAction;

    [Header("Hub场景的精确名称")]
    public string hubSceneName = "Hub";

    private void OnEnable()
    {
        // 激活时订阅按键按下事件
        if (aButtonAction != null)
        {
            aButtonAction.action.Enable();
            aButtonAction.action.performed += TriggerReturn;
        }
    }

    private void OnDisable()
    {
        // 禁用时取消订阅，防止内存泄漏
        if (aButtonAction != null)
        {
            aButtonAction.action.performed -= TriggerReturn;
        }
    }

    private void TriggerReturn(InputAction.CallbackContext context)
    {
        // 按下A键时加载Hub场景
        SceneManager.LoadScene(hubSceneName);
    }
}