using System.Security.Principal;
using UnityEngine;

public class MobEntity : MonoBehaviour, IEntityStats
{
    [Header("Identity")]
    [SerializeField] private string entityName = "Zombie";
    [SerializeField] private int level = 1;

    [Header("Vitals & Defense")]
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private float currentHealth = 50f;
    [SerializeField] private float defense = 2f;

    [Header("Combat Stats")]
    [SerializeField] private float attackDamage = 8f;
    [SerializeField] private float attackSpeed = 1.0f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float movementSpeed = 3.2f;

    [Header("Rewards")]
    [Tooltip("EXP points granted to the player when this mob is defeated")]
    [SerializeField] private float expReward = 25f;

    private float nextAttackTime = 0f;

    // Interface Properties
    public string EntityName => entityName;
    public int Level => level;
    public bool IsAlive => currentHealth > 0f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public float Defense => defense;

    public float AttackDamage => attackDamage;
    public float AttackSpeed => attackSpeed;
    public float AttackRange => attackRange;
    public float MovementSpeed => movementSpeed;

    public float ExpPoints => expReward;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Optional helper so TowerGeneratorScript can scale mob stats by floor level.
    /// </summary>
    public void ScaleForFloor(int floorNumber)
    {
        level = Mathf.Max(1, floorNumber);
        float multiplier = 1f + (level - 1) * 0.15f;

        maxHealth *= multiplier;
        currentHealth = maxHealth;
        defense *= multiplier;
        attackDamage *= multiplier;
        expReward = Mathf.RoundToInt(expReward * multiplier);
    }

    public void Attack(IEntityStats target)
    {
        if (!IsAlive || target == null || !target.IsAlive) return;
        if (Time.time < nextAttackTime) return;

        float cooldown = attackSpeed > 0f ? 1f / attackSpeed : 1f;
        nextAttackTime = Time.time + cooldown;

        target.TakeDamage(attackDamage, this);
    }
    public void TakeDamage(float rawDamage, IEntityStats attacker = null)
    {
        if (!IsAlive) return;

        float finalDamage = Mathf.Max(1f, rawDamage * (100f / (100f + Mathf.Max(0f, defense))));
        currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

        if (currentHealth <= 0f)
        {
            Die(attacker);
        }
    }
    public void Heal(float amount)
    {
        if (!IsAlive || amount <= 0f) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }
    public void Die(IEntityStats killer = null)
    {
        // Award EXP if defeated by an entity that receives EXP (e.g., the Player)
        if (killer is IExperienceReceiver expReceiver)
        {
            expReceiver.GainExp(expReward);
        }

        Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!IsAlive) return;

        // Optional: Add simple AI behavior for the mob to move towards the player or attack if in range

    }
}
