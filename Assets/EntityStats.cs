using UnityEngine;

interface EntityStats
{
    int currentHealth { get; set; }
    int maxHealth { get; set; }
    int movementSpeed { get; set; }
    float attackDamage { get; set; }
    float attackSpeed { get; set; }
    float attackRange { get; set; }
    float defense { get; set; }
    float EXPpoints { get; set; }
    int currentEXPLevel { get; set; }
    int maxEXPLevel { get; set; }

    public int getCurrentHealth()
    {
        return this.currentHealth;
    }
    public int getMaxHealth()
    {
        return this.maxHealth;
    }
    public int getMovementSpeed()
    {
        return this.movementSpeed;
    }
    public float getAttackDamage()
    {
        return this.attackDamage;
    }
    public float getAttackSpeed()
    {
        return this.attackSpeed;
    }
    public float getAttackRange()
    {
        return this.attackRange;
    }
    public float getDefense()
    {
        return this.defense;
    }
    public float getEXPpoints()
    {
        return this.EXPpoints;
    }
    public int getCurrentEXPLevel()
    {
        return this.currentEXPLevel;
    }
    public int getMaxEXPLevel()
    {
        return this.maxEXPLevel;
    }

    public void setCurrentHealth(int currentHealth)
    {
        this.currentHealth = currentHealth;
    }
    public void setMaxHealth(int maxHealth)
    {
        this.maxHealth = maxHealth;
    }
    public void setMovementSpeed(int movementSpeed)
    {
        this.movementSpeed = movementSpeed;
    }
    public void setAttackDamage(float attackDamage)
    {
        this.attackDamage = attackDamage;
    }
    public void setAttackSpeed(float attackSpeed)
    {
        this.attackSpeed = attackSpeed;
    }
    public void setAttackRange(float attackRange)
    {
        this.attackRange = attackRange;
    }
    public void setDefense(float defense)
    {
        this.defense = defense;
    }
    public void setEXPpoints(float EXPpoints)
    {
        this.EXPpoints = EXPpoints;
    }
    public void setCurrentEXPLevel(int currentEXPLevel)
    {
        this.currentEXPLevel = currentEXPLevel;
    }
    public void setMaxEXPLevel(int maxEXPLevel)
    {
        this.maxEXPLevel = maxEXPLevel;
    }

    void gainEXP(float amount);
    void takeDamage(float damage);
    void heal(float amount);
    void die();
}
