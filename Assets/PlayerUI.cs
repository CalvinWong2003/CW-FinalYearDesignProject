using UnityEngine;

public class PlayerUI : MonoBehaviour, EntityStats
{
    public int currentHealth 
    {
        get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException();
    }
    public int maxHealth 
    {
        get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException();
    }
    public int movementSpeed 
    {
        get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException();
    }
    public float attackDamage { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float attackSpeed { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float attackRange { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float defense { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float EXPpoints { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public int currentEXPLevel { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public int maxEXPLevel { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void die()
    {
        throw new System.NotImplementedException();
    }

    public void gainEXP(float amount)
    {
        throw new System.NotImplementedException();
    }

    public void heal(float amount)
    {
        throw new System.NotImplementedException();
    }

    public void takeDamage(float damage)
    {
        throw new System.NotImplementedException();
    }
}
