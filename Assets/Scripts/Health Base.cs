using System;
using UnityEngine;

public abstract class HealthBase : MonoBehaviour
{
    [SerializeField] protected float _maxHealth = 3f;
    private float _currentHealth;
    private bool _isAlive = true;

    protected virtual void Start()
    {
        _currentHealth = _maxHealth;
    }

    public virtual void Damage(float damageAmount)
    {
        if(!_isAlive)
            return;
        if (_currentHealth - damageAmount <= 0)
        {
            _isAlive = false;
            _currentHealth = 0;
            DeathSequence();
        }
        else
            _currentHealth -= damageAmount;
    }
    
    public virtual void Heal(float healAmount)
    {
        if(!_isAlive)
            return;
        if (_currentHealth + healAmount >= _maxHealth)
            _currentHealth = _maxHealth;
        else
            _currentHealth += healAmount;
    }

    protected abstract void DeathSequence();
}
