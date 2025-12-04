using UnityEngine;

/// <summary>
/// 相机跟随角色控制器
/// 保持角色在相机中的相对位置不变
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform target; // 要跟随的角色

    [Header("相对偏移量")]
    public Vector3 offset = new Vector3(0, 0, -10); // 相机相对于角色的偏移量

    [Header("跟随平滑度")]
    [Range(0.01f, 1.0f)]
    public float smoothSpeed = 0.125f; // 跟随平滑系数

    [Header("是否保持初始偏移")]
    public bool useFixedOffset = true; // 是否使用初始化时的相对位置

    private Vector3 initialOffset; // 初始偏移量

    void Start()
    {
        // 如果使用固定偏移，则计算初始相对位置
        if (useFixedOffset && target != null)
        {
            initialOffset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target != null)
        {
            // 计算目标位置
            Vector3 desiredPosition;

            if (useFixedOffset)
            {
                // 使用固定的相对偏移
                desiredPosition = target.position + initialOffset;
            }
            else
            {
                // 使用自定义偏移
                desiredPosition = target.position + offset;
            }

            // 平滑插值到目标位置
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
    }

    /// <summary>
    /// 设置新的跟随目标
    /// </summary>
    /// <param name="newTarget">新的目标</param>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        // 更新初始偏移量
        if (useFixedOffset && target != null)
        {
            initialOffset = transform.position - target.position;
        }
    }

    /// <summary>
    /// 立即更新到目标位置（无平滑过渡）
    /// </summary>
    public void SnapToTarget()
    {
        if (target != null)
        {
            Vector3 desiredPosition = useFixedOffset ?
                target.position + initialOffset :
                target.position + offset;

            transform.position = desiredPosition;
        }
    }
}