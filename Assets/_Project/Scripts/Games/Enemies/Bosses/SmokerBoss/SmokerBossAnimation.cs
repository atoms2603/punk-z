using UnityEngine;

public enum SmokerBossAnimationState
{
    Start = 1,
    Casting = 2,
    End = 3
}

[RequireComponent(typeof(Animator))]
public class SmokerBossAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    // Animator parameter names
    private static readonly int IsWalk = Animator.StringToHash("IsWalk");
    private static readonly int Hit = Animator.StringToHash("Hit");
    private static readonly int LightAttack = Animator.StringToHash("LightAttack");
    private static readonly int HeavyAttack = Animator.StringToHash("HeavyAttack");
    private static readonly int SpecialAttack = Animator.StringToHash("SpecialAttack");

    private void Reset()
    {
        animator = GetComponent<Animator>();
    }

    public void SetWalk(bool value)
    {
        animator.SetBool(IsWalk, value);
    }

    public void PlayLightAttack(SmokerBossAnimationState state)
    {
        animator.SetInteger(LightAttack, (int)state);
    }

    public void PlayHeavyAttack(SmokerBossAnimationState state)
    {
        animator.SetInteger(HeavyAttack, (int)state);
    }

    public void PlaySpecialSkill(SmokerBossAnimationState state)
    {
        animator.SetInteger(SpecialAttack, (int)state);
    }

    public void PlayHit()
    {
        animator.SetTrigger(Hit);
    }

    public float GetCurrentAnimationLength(int layer = 0)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(layer);
        return stateInfo.length;
    }
}