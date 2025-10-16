using UnityEngine;

[CreateAssetMenu(fileName = "ZombieData", menuName = "Zombie/New Zombie Type")]
public class ZombieData : ScriptableObject
{
    [Header("Thông tin cơ bản")]
    public string zombieName = "Default Zombie";
    public int maxHealth = 100;
    public float moveSpeed = 2f;

    [Header("Cự ly & hành vi")]
    public float chaseRange = 10f;
    public float attackRange = 2f;
    public float wanderRadius = 5f;
    public float maxDetectRange = 15f;

    [Header("Tấn công")]
    public float attackCooldown = 2f;

    [Header("Chống chịu")]
    [Range(0f, 0.9f)] public float damageResistance = 0f;
}
