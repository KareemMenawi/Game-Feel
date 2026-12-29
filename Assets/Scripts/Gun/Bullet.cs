using System;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private int _damageAmount = 2;
    [SerializeField] private float _knockbackThrust = 20;

    [SerializeField] private GameObject _splatterEffectPrefab;
    [SerializeField] private LayerMask _groundLayer;
    public GameObject SplatterEffect => _splatterEffectPrefab;

    public static Action<Bullet> OnHit;
    private Vector2 _fireDirection;

    private Rigidbody2D _rigidBody;
    private Gun _gun;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    public void Init(Gun gun, Vector2 bulletSpawnPos, Vector2 mousePos)
    {
        _gun = gun;
        transform.position = bulletSpawnPos;
        _fireDirection = (mousePos - bulletSpawnPos).normalized;
    }

    private void FixedUpdate()
    {
        _rigidBody.linearVelocity = _fireDirection * _moveSpeed;
    }
    private void OnDisable()
    {
        OnHit?.Invoke(this);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & _groundLayer) != 0)
        {
            _gun.ReleaseBulletFromPool(this);
            return; 
        }
        if (other.TryGetComponent(out IHittable hittable))
        {
            hittable.TakeHit();

            if (other.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damageAmount, _knockbackThrust);
            }

            _gun.ReleaseBulletFromPool(this);
        }
    }
}