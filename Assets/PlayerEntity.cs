using System.Security.Principal;
using UnityEngine;

public class PlayerEntity : MonoBehaviour, IEntityStats, IExperienceReceiver
{
    [Header("Identity")]
    [SerializeField] private string entityName = "Hero";
    [SerializeField] private int level = 1;

    [Header("Vitals & Defense")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;
    [SerializeField] private float defense = 5f;

    [Header("Base / Unarmed Stats (Used when no weapon is equipped)")]
    [SerializeField] private float baseAttackDamage = 5f;
    [SerializeField] private float baseAttackSpeed = 1.2f;
    [SerializeField] private float baseAttackRange = 1.5f;
    [SerializeField] private float movementSpeed = 5f;

    [Header("Equipment")]
    [SerializeField] private WeaponData equippedWeapon;
    [Tooltip("Optional Transform on the player rig where the weapon prefab will spawn")]
    [SerializeField] private Transform weaponHandSocket;

    [Header("Progression")]
    [SerializeField] private float expPoints = 0f;
    [SerializeField] private float expToNextLevel = 100f;

    private float nextAttackTime = 0f;
    private GameObject currentWeaponModel;

    // Interface Properties
    public string EntityName => entityName;
    public int Level => level;
    public bool IsAlive => currentHealth > 0f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public float Defense => defense;

    // Damage and Range directly match the equipped weapon (or unarmed fallback)
    public float AttackDamage => equippedWeapon != null ? equippedWeapon.attackDamage : baseAttackDamage;
    public float AttackRange => equippedWeapon != null ? equippedWeapon.attackRange : baseAttackRange;
    public float AttackSpeed => equippedWeapon != null ? equippedWeapon.attackSpeed : baseAttackSpeed;
    public float MovementSpeed => movementSpeed;

    public WeaponData EquippedWeapon => equippedWeapon;

    public float ExpPoints => expPoints;
    public float ExpToNextLevel => expToNextLevel;

    /// <summary>
    /// Equips a new weapon asset, updating AttackDamage, AttackRange, AttackSpeed, and optional 3D model.
    /// Pass null to unequip back to base unarmed stats.
    /// </summary>
    public void EquipWeapon(WeaponData newWeapon)
    {
        equippedWeapon = newWeapon;

        // Clean up previous weapon visual model
        if (currentWeaponModel != null)
        {
            Destroy(currentWeaponModel);
            currentWeaponModel = null;
        }

        // Spawn new weapon model if a socket and prefab are assigned
        if (equippedWeapon != null && equippedWeapon.weaponPrefab != null && weaponHandSocket != null)
        {
            currentWeaponModel = Instantiate(equippedWeapon.weaponPrefab, weaponHandSocket);
            currentWeaponModel.transform.localPosition = Vector3.zero;
            currentWeaponModel.transform.localRotation = Quaternion.identity;
        }

        string activeName = equippedWeapon != null ? equippedWeapon.weaponName : "Unarmed";
        Debug.Log($"[Equipment] {entityName} equipped {activeName} (DMG: {AttackDamage}, RNG: {AttackRange}, SPD: {AttackSpeed})");
    }

    public void Attack(IEntityStats target)
    {
        if (!IsAlive || target == null || !target.IsAlive) return;
        if (Time.time < nextAttackTime) return;

        // Range check using AttackRange (from equipped weapon)
        if (target is MonoBehaviour targetObj)
        {
            float distance = Vector3.Distance(transform.position, targetObj.transform.position);
            if (distance > AttackRange) return;
        }

        float cooldown = AttackSpeed > 0f ? 1f / AttackSpeed : 1f;
        nextAttackTime = Time.time + cooldown;

        target.TakeDamage(AttackDamage, this);
    }

    public void TakeDamage(float rawDamage, IEntityStats attacker = null)
    {
        if (!IsAlive) return;

        float finalDamage = Mathf.Max(1f, rawDamage * (100f / (100f + Mathf.Max(0f, defense))));
        currentHealth = Mathf.Max(0f, currentHealth - finalDamage);

        Debug.Log($"{entityName} took {finalDamage:F1} damage. HP: {currentHealth:F1}/{maxHealth}");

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

    public void GainExp(float amount)
    {
        if (amount <= 0) return;

        expPoints += amount;
        Debug.Log($"{entityName} gained {amount} EXP! ({expPoints}/{expToNextLevel})");

        while (expPoints >= expToNextLevel)
        {
            expPoints -= expToNextLevel;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        level++;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.25f);

        maxHealth += 15f;
        currentHealth = maxHealth;
        defense += 2f;
        baseAttackDamage += 3f;

        Debug.Log($"[Level Up] {entityName} reached Level {level}!");
    }

    public void Die(IEntityStats killer = null)
    {
        Debug.Log($"{entityName} has been defeated!");
    }

    // Visualizes the equipped weapon's AttackRange in the Unity Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
    private void Awake()
    {
        currentHealth = maxHealth;

        if (equippedWeapon != null)
        {
            EquipWeapon(equippedWeapon);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();

        if(Input.GetMouseButtonDown(0) && equippedWeapon != null && equippedWeapon.weaponType == WeaponType.Melee)
        {
            // For testing, attack the first enemy found in the scene
            MobEntity enemy = FindObjectOfType<MobEntity>();
            if (enemy != null)
            {
                Attack(enemy);
            }
        }
        if(Input.GetMouseButtonDown(1) && equippedWeapon != null && equippedWeapon.weaponType == WeaponType.Ranged)
        {
            // For testing, attack the first enemy found in the scene
            MobEntity enemy = FindObjectOfType<MobEntity>();
            if (enemy != null)
            {
                Attack(enemy);
            }
        }
    }

    public void PlayerMovement()
    {
        if(Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.forward * MovementSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.back * MovementSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * MovementSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * MovementSpeed * Time.deltaTime);
        }
    }
}