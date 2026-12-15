using System;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    public Action OnKnockbackStart;
    public Action OnKnockbackStop;

    [SerializeField] private float _knockbackDuration = 0.2f;

    private Vector3 _hitDirection;
    private float _knockbackThrust;

    private Rigidbody2D _rigidbody2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void OnEnable()
    {
        OnKnockbackStart += ApplyKnockbackForce;
        OnKnockbackStop += StopKnockForce;

    }
    private void OnDisable()
    {
        OnKnockbackStart -= ApplyKnockbackForce;
        OnKnockbackStop -= StopKnockForce;
    }
    public void GetKnockback(Vector3 hitDirection, float knockbackThrust)
    {
        Debug.Log($"knocked back");
        _hitDirection = hitDirection;
        _knockbackThrust = knockbackThrust;

        OnKnockbackStart?.Invoke();
    }
    private async void ApplyKnockbackForce()
    {
        Vector3 difference = (transform.position - _hitDirection).normalized * _knockbackThrust * _rigidbody2D.mass;
        _rigidbody2D.AddForce(difference, ForceMode2D.Impulse);
        try
        {
            await Awaitable.WaitForSecondsAsync(_knockbackDuration, destroyCancellationToken);
            OnKnockbackStop?.Invoke();
        }
        catch (OperationCanceledException)
        {
            Debug.LogError($"Enemy was destroyed before knockback finished");
        }
        OnKnockbackStop?.Invoke();
    }
    private void StopKnockForce()
    {
        _rigidbody2D.linearVelocity = Vector2.zero;
    }
}
