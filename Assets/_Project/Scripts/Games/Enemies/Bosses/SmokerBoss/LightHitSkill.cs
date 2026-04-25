using Core.Components;
using System.Collections;
using UnityEngine;

public class LightHitSkill : BossSkill
{
    public float windUpTime = 0.3f;
    public float damage;
    public float hitRadius = 1.5f;
    public float hitDuration = 1f;

    public override IEnumerator Execute(BossController boss, Transform target)
    {
        boss.BossAnimation.PlayLightAttack(SmokerBossAnimationState.Start);
        BossSkillGizmoDebugger gizmo =
            boss.GetComponent<BossSkillGizmoDebugger>();

        Vector2 attackDir = (target.position - boss.transform.position).normalized;

        yield return new WaitForSeconds(windUpTime);
        boss.BossAnimation.PlayLightAttack(SmokerBossAnimationState.Casting);

        Vector2 center = (Vector2)boss.transform.position + attackDir * hitRadius * 0.6f;
        boss.WarningZone.Setup(center, hitRadius);

        if (gizmo != null)
        {
            gizmo.drawLight = true;
            gizmo.lightRadius = hitRadius;
            gizmo.lightOffset = attackDir;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll((Vector2)boss.transform.position + attackDir, hitRadius);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                hit.GetComponent<Games.CharacterController>().TakeDamage(damage);
            }
        }

        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());

        boss.WarningZone.TurnOffWarningZone();
        gizmo?.Clear();
        boss.BossAnimation.PlayLightAttack(SmokerBossAnimationState.End);
        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());
    }
}