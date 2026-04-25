using System;
using UnityEngine;

[Serializable]
public class AttackCombo
{
    public string name;
    public float damage;
    public float duration;
    public float hitRange;
}

[CreateAssetMenu(menuName = "Game/Character Config")]
public class CharacterConfig : ScriptableObject
{
    [Header("Stats")]
    public float moveSpeed = 5f;
    public float dashSpeed = 5f;
    public float dashCooldown = 1f;

    [Header("Combat")]
    public AttackCombo[] combos;

    [Header("Health")]
    public int maxHP = 100;

    [Header("Prefab")]
    public GameObject prefab;
}