using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private int _damageAmount = 1;
    [SerializeField] private float _knockbackThrust = 20;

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Enemy _))
        {
            Health health = other.gameObject.GetComponent<Health>();
            health?.TakeDamage(_damageAmount);

            if (other.TryGetComponent(out Knockback _))
            {
                Knockback knockback = other.gameObject.GetComponent<Knockback>();
                knockback.GetKnockback(PlayerController.Instance.transform.position, _knockbackThrust);
            }

            if (other.TryGetComponent(out Flash _))
            {
                Flash flash = other.gameObject.GetComponent<Flash>();
                flash.FlashObject(Color.white);
            }
            _gun.ReleaseBulletFromPool(this);
        }
    }
}