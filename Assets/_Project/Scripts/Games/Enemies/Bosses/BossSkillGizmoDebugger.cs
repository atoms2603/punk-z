using System.Collections.Generic;
using UnityEngine;

public struct MeteorDebugData
{
    public Vector3 position;
    public float warningTime;
    public float damageRadius;
}

public class BossSkillGizmoDebugger : MonoBehaviour
{
    public bool drawGizmos = true;

    [HideInInspector] public bool drawHeavy;
    [HideInInspector] public float heavyRadius;

    [HideInInspector] public bool drawLight;
    [HideInInspector] public float lightRadius;
    [HideInInspector] public Vector3 lightOffset;

    private readonly List<MeteorDebugData> _meteors = new();

    public void AddMeteor(MeteorDebugData data)
    {
        _meteors.Add(data);
    }

    public void Clear()
    {
        _meteors.Clear();
        drawHeavy = false;
        drawLight = false;
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos) return;

        DrawHeavyGizmo();
        DrawLightGizmo();
        DrawSpecialGizmo();
    }

    private void DrawHeavyGizmo()
    {
        if (!drawHeavy) return;

        Vector3 pos = transform.position;

        // Outer danger zone
        Gizmos.color = new Color(0f, 1f, 0f, 0.6f);
        Gizmos.DrawWireSphere(pos, heavyRadius);

        // Inner deadly core
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.8f);
        Gizmos.DrawWireSphere(pos, heavyRadius * 0.4f);
    }

    private void DrawLightGizmo()
    {
        if (!drawLight) return;
        Gizmos.color = Color.cyan;

        Vector2 origin = transform.position;
        Vector2 forward = lightOffset.sqrMagnitude < 0.001f
    ? Vector2.right
    : lightOffset.normalized;


        DrawArc2D(origin, forward, 3f, 90f, 24);

        Gizmos.DrawLine(origin, origin + forward * 3f);
    }

    private void DrawArc2D(
        Vector2 origin,
        Vector2 forward,
        float radius,
        float angle,
        int segments
    )
    {
        float halfAngle = angle * 0.5f;
        Vector3 prevPoint = origin;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float currentAngle = -halfAngle + angle * t;

            Vector2 dir =
                Quaternion.AngleAxis(currentAngle, Vector3.forward) * forward;

            Vector3 point = origin + dir * radius;

            Gizmos.DrawLine(prevPoint, point);
            prevPoint = point;
        }
    }

    private void DrawSpecialGizmo()
    {
        if (_meteors.Count == 0) return;

        foreach (var m in _meteors)
        {
            //DrawMeteorWarning(m.position, m.damageRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(m.position, m.damageRadius);
        }
    }
}