using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSkillHandler : MonoBehaviour
{
    public List<BossSkill> skills;

    public void CastRandomSkill(BossController bossController, Action onComplete)
    {
        var skill = skills[UnityEngine.Random.Range(0, skills.Count)];
        StartCoroutine(Cast(skill, bossController, onComplete));

        Debug.Log($"Boss is casting skill: {skill.name}");
    }

    IEnumerator Cast(BossSkill skill, BossController bossController, Action onComplete)
    {
        yield return skill.Execute(bossController, FindFirstObjectByType<Games.CharacterController>().transform);
        yield return new WaitForSeconds(1);
        onComplete?.Invoke();
    }
}