using UnityEngine;

public interface IEntityStats
{
    //Identity & Progression
    string EntityName { get; }
    int Level { get; }
    bool IsAlive { get; }

    //Vital Stats
    float CurrentHealth { get; }
    float MaxHealth { get; }
    float Defense { get; }

    //Combat Stats
    float MovementSpeed { get; }
    float AttackDamage { get; }
    float AttackSpeed { get; } //Attacks per second (e.g., 1.5 attacks per second)
    float AttackRange { get; } // Distance in Unity units (blocks)

    //Experience points and leveling
    int ExpPoints { get; }
    int ExpToNextLevel { get; }

    //Core Combat Actions
    void Attack(IEntityStats target);
    void TakeDamage(float rawDamage, IEntityStats attacker = null);
    void Heal(float amount);
    void Die(IEntityStats killer = null);
}
