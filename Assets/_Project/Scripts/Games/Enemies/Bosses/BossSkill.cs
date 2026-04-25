using System.Collections;
using UnityEngine;

public abstract class BossSkill : ScriptableObject
{
    public float cooldown;
    public abstract IEnumerator Execute(BossController boss, Transform target);
}
