using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _jumpForce = 7f;
    [SerializeField] private float _jumpInterval = 4f;
    [SerializeField] private float _changeDirectionInterval = 3f;


    private Rigidbody2D _rigidBody;
    private Locomotion locomotion;
    private Knockback _knockback;
    private Health _health;
    private Flash _flash;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
        locomotion = GetComponent<Locomotion>();
        _health = GetComponent<Health>();
        _flash = GetComponent<Flash>();
        _knockback = GetComponent<Knockback>();
    }

    private void Start()
    {
        StartCoroutine(ChangeDirectionRoutine());
        StartCoroutine(RandomJumpRoutine());
    }



    private IEnumerator ChangeDirectionRoutine()
    {
        while (true)
        {
            float _currentDirection = UnityEngine.Random.Range(0, 2) * 2 - 1; // 1 or -1
            locomotion.SetCurrentDirection(_currentDirection);
            yield return new WaitForSeconds(_changeDirectionInterval);
        }
    }

    private IEnumerator RandomJumpRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_jumpInterval);
            float randomDirection = Random.Range(-1, 1);
            Vector2 jumpDirection = new Vector2(randomDirection, 1f).normalized;
            _rigidBody.AddForce(jumpDirection * _jumpForce, ForceMode2D.Impulse);
        }
    }

    public void TakeHit()
    {
        _flash.FlashObject(Color.white);
    }

    public void TakeDamage(int damageAmount, float knockbackAmount)
    {
        _health.TakeDamage(damageAmount);
        _knockback.GetKnockback(PlayerController.Instance.transform.position, knockbackAmount);
    }
}
