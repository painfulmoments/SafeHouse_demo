using UnityEngine;

public class HoverElevate : MonoBehaviour
{
    [Header("悬停设置")]
    [Tooltip("射线指上时，向上抬起的高度")]
    public float elevateHeight = 0.05f;
    [Tooltip("抬起和回落的平滑速度")]
    public float speed = 8f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Start()
    {
        // 记录水晶球一开始的原始位置
        startPosition = transform.position;
        targetPosition = startPosition;
    }

    void Update()
    {
        // 每一帧都平滑地向着目标位置移动，呈现出丝滑的升降动画
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * speed);
    }

    // 给 XR 事件调用的方法：悬停进入，设定目标位置为高处
    public void HoverEnter()
    {
        targetPosition = startPosition + new Vector3(0, elevateHeight, 0);
    }

    // 给 XR 事件调用的方法：悬停离开，设定目标位置为原点
    public void HoverExit()
    {
        targetPosition = startPosition;
    }
}
