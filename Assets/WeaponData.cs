using UnityEngine;

public enum WeaponType
{
    Melee,
    Ranged
}
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    public string weaponName = "Wooden Sword";
    public WeaponType weaponType = WeaponType.Melee;
    public GameObject weaponPrefab; // Optional 3D model attached to the player's hand

    [Header("Combat Stats")]
    [Min(0f)] public float attackDamage = 15f;
    [Min(0.5f)] public float attackRange = 2.5f;   // Distance in Unity units (blocks)
    [Min(0.1f)] public float attackSpeed = 1.5f;   // Attacks per second
}
