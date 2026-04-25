using Core.Components;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(menuName = "Boss/Skill/SpecialHit")]
public class SpecialHitSkill : BossSkill
{
    public int spawnCount = 5;
    public float warningTime = 0.5f;
    public float spawnRadius = 6f;
    public float damageRadius = 1.5f;
    public float damage;

    public override IEnumerator Execute(BossController boss, Transform target)
    {
        boss.BossAnimation.PlaySpecialSkill(SmokerBossAnimationState.Start);
        BossSkillGizmoDebugger gizmo =
            boss.GetComponent<BossSkillGizmoDebugger>();

        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());

        boss.BossAnimation.PlaySpecialSkill(SmokerBossAnimationState.Casting);
        for (int i = 0; i < spawnCount; i++)
        {
            Vector2 pos = (Vector2)boss.transform.position + Random.insideUnitCircle * spawnRadius;

            WarningZoneRenderer zone = Instantiate(boss.WarningZone);
            zone.Setup(pos, damageRadius);

            gizmo?.AddMeteor(new MeteorDebugData
            {
                position = pos,
                warningTime = warningTime,
                damageRadius = damageRadius
            });

            yield return new WaitForSeconds(warningTime);

            Collider2D[] hits = Physics2D.OverlapCircleAll(pos, damageRadius);
            foreach (var hit in hits)
            {
                Debug.Log($"Special hit hit: {hit.name}");
                if (hit.CompareTag("Player"))
                {
                    hit.GetComponent<Games.CharacterController>().TakeDamage(damage);
                }
            }

            zone.DestroyZone();
        }

        gizmo?.Clear();
        boss.BossAnimation.PlaySpecialSkill(SmokerBossAnimationState.End);
        yield return new WaitForSeconds(boss.BossAnimation.GetCurrentAnimationLength());
    }
}