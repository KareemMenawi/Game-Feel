 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public GameObject SplatterEffect => _splatterEffectPrefab;
    public GameObject DeathEffect => _deathEffectPrefab;

    public static Action<Health> OnDeath;
    [SerializeField] private int _startingHealth = 3;
    [SerializeField] private GameObject _splatterEffectPrefab;
    [SerializeField] private GameObject _deathEffectPrefab;


    private int _currentHealth;

    private void Start() {
        ResetHealth();
    }

    public void ResetHealth() {
        _currentHealth = _startingHealth;
    }

    public void TakeDamage(int amount) {
        _currentHealth -= amount;

        if (_currentHealth <= 0) 
        {
            Destroy(gameObject);
            OnDeath?.Invoke(this);
        }
    }

}
