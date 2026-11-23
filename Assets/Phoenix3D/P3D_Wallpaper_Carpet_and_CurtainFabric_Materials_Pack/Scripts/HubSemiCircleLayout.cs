using UnityEngine;

[ExecuteInEditMode]
public class SemiCircleLayout : MonoBehaviour
{
    [Header("Layout Settings")]
    [Tooltip("卡片距离中心的半径 (建议 0.5 - 1.5)")]
    public float radius = 1.0f;

    [Tooltip("卡片分布的总角度 (例如 90度 呈扇形分布)")]
    public float totalAngle = 90f;

    void Update()
    {
        ArrangeChildren();
    }

    void ArrangeChildren()
    {
        int childCount = transform.childCount;
        if (childCount == 0) return;

        // 计算起始角度，确保整个弧线居中于正前方
        float startAngle = -totalAngle / 2f;

        // 计算每个对象之间的角度间隔
        float angleStep = childCount > 1 ? totalAngle / (childCount - 1) : 0;

        for (int i = 0; i < childCount; i++)
        {
            float currentAngle = startAngle + (i * angleStep);
            float angleRad = currentAngle * Mathf.Deg2Rad; // 转换为弧度

            // 在 XZ 平面上计算圆弧位置 (Y 轴为高度，保持为 0)
            float x = Mathf.Sin(angleRad) * radius;
            float z = Mathf.Cos(angleRad) * radius;

            Transform child = transform.GetChild(i);
            child.localPosition = new Vector3(x, 0, z);

            // 强制子对象始终朝向中心点（即玩家视线方向）
            Vector3 directionToCenter = (Vector3.zero - child.localPosition).normalized;
            child.localRotation = Quaternion.LookRotation(-directionToCenter);
        }
    }
}
