using UnityEngine;

public class CircleDrawer : MonoBehaviour
{
    [Header("圆形设置")]
    public float radius = 5.0f;           // 圆形半径
    public int segments = 32;             // 圆形分段数（越多越平滑）
    public Color circleColor = Color.red; // 圆形颜色
    public float lineWidth = 0.1f;        // 线条宽度

    private LineRenderer lineRenderer;
    private Transform player;             // 玩家对象

    void Start()
    {
        // 获取玩家对象（假设脚本挂在玩家上）
        player = transform;

        // 创建LineRenderer组件
        CreateCircleRenderer();

        // 绘制圆形
        DrawCircle();
    }

    void Update()
    {
        // 每帧更新圆形位置以跟随玩家
        if (lineRenderer != null && player != null)
        {
            lineRenderer.transform.position = player.position;
        }
    }

    private void CreateCircleRenderer()
    {
        // 添加LineRenderer组件
        lineRenderer = gameObject.AddComponent<LineRenderer>();

        // 设置LineRenderer属性
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = circleColor;
        lineRenderer.endColor = circleColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.loop = true; // 闭合线条形成圆形
        lineRenderer.useWorldSpace = false; // 使用局部空间
    }

    private void DrawCircle()
    {
        if (lineRenderer == null) return;

        // 设置顶点数量
        lineRenderer.positionCount = segments + 1;

        // 计算圆形顶点
        float angleStep = 360f / segments;

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0
            );
            lineRenderer.SetPosition(i, point);
        }
    }

    // 动态改变圆形半径
    public void SetRadius(float newRadius)
    {
        radius = newRadius;
        DrawCircle();
    }

    // 动态改变圆形颜色
    public void SetColor(Color newColor)
    {
        if (lineRenderer != null)
        {
            lineRenderer.startColor = newColor;
            lineRenderer.endColor = newColor;
        }
    }
}