using Core.Components;
using Games;
using System.Collections;
using UnityEngine;

public class HeavyHitSkill : BossSkill
{
    public float duration = 3f;
    public float tickRate = 0.5f;
    public float radius = 3f;
    public float damagePerTick;

    public override IEnumerator Execute(BossController boss, Transform target)
    {
        boss.BossAnimation.PlayHeavyAttack(SmokerBossAnimationState.Start);
        BossSkillGizmoDebugger gizmo =
            boss.GetComponent<BossSkillGizmoDebugger>();

        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());

        boss.BossAnimation.PlayHeavyAttack(SmokerBossAnimationState.Casting);
        boss.WarningZone.Setup(boss.transform.position, radius);

        if (gizmo != null)
        {
            gizmo.drawHeavy = true;
            gizmo.heavyRadius = radius;
        }

        float timer = 0f;

        while (timer < duration)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(boss.transform.position, radius);
            foreach (var hit in hits)
            {
                if (hit.CompareTag("Player"))
                {
                    hit.GetComponent<Games.CharacterController>().TakeDamage(damagePerTick);
                }
            }

            timer += tickRate;
            yield return new WaitForSeconds(tickRate);
        }

        boss.WarningZone.TurnOffWarningZone();
        gizmo?.Clear();
        boss.BossAnimation.PlayHeavyAttack(SmokerBossAnimationState.End);
        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());
    }
}
