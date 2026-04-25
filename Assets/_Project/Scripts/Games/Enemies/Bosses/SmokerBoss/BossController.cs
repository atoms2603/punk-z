using UnityEngine;

public class BossController : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Header("Refs")]
    [SerializeField] private SmokerBossAnimation bossAnimation;
    [SerializeField] private WarningZoneRenderer warningZoneRenderer;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float attackRange = 2.5f;
    [SerializeField] private float stopDistance = 2.3f;

    [Header("Skill")]
    [SerializeField] private BossSkillHandler skillHandler;

    private bool isCasting;

    public SmokerBossAnimation BossAnimation => bossAnimation;
    public WarningZoneRenderer WarningZone => warningZoneRenderer;

    void Update()
    {
        if (target == null) return;

        if (isCasting)
        {
            return;
        }

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist > stopDistance)
        {
            MoveToTarget();
            bossAnimation.SetWalk(true);
        }
        else
        {
            bossAnimation.SetWalk(false);
            TryCastSkill();
        }
    }

    void MoveToTarget()
    {
        Vector3 dir = (target.position - transform.position);
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.01f) return;

        // Move
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );
        transform.localScale = new Vector3(
            Mathf.Sign(-dir.x) * Mathf.Abs(transform.localScale.x),
            transform.localScale.y,
            transform.localScale.z
        );
    }

    void TryCastSkill()
    {
        if(isCasting) return;

        isCasting = true;
        skillHandler.CastRandomSkill(this, () =>
        {
            isCasting = false;
        });
    }
}