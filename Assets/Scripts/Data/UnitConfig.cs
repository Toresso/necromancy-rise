using UnityEngine;

[CreateAssetMenu(menuName = "Configs/UnitConfig")]
public class UnitConfig : ScriptableObject
{
    [Header("Cost")]
    public int deathEnergyCost = 10;
    public int bonesCost = 0;
    public bool isTemporary = false;
    public float lifetimeSeconds = 0f;

    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float acceleration = 8f;
    public float angularSpeed = 360f;
    public float stoppingDistance = 0.2f;

    [Header("Combat")]
    public float meleeRange = 1.6f;
    public float hitRadius = 0.45f;
    public float attackRate = 1.2f;
    public float attackDamage = 6f;
    public float hitDelay = 0.15f;

    [Header("Behavior")]
    public float aggroRadius = 10f;
    public float repathInterval = 0.25f;
}
