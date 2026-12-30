using System;
using Unity.Cinemachine;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public static Action OnShoot;
    public Transform BulletSpawnPoint => _bulletSpawnPoint;

    private Vector2 _aimTargetPos;
    private Vector2 _mouseScreenPos;
    private Vector2 _gamepadAimDir = Vector2.right;
    private bool _isUsingPointer = true;
    private bool _isFiring;

    [SerializeField] private Transform _bulletSpawnPoint;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _gunFireCD = 0.02f;
    private float _lastFireTime = -Mathf.Infinity;
    private static readonly int FIRE_HASH = Animator.StringToHash("Fire");

    private Animator animator;
    private CinemachineImpulseSource _impulseSource;
    void Start()
    {
        animator = GetComponent<Animator>();
        _impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void Update()
    {
        RotateGun();
        Shoot();
    }
    private void OnEnable()
    {
        OnShoot += FireAnimation;
        OnShoot += ShootProjectile;
        OnShoot += ResetLastFireTime;
        OnShoot += GunScreenShake;
        PlayerInput.FireAction += HandleFireInput;
        PlayerInput.LookAction += HandleLookInput;
    }
    private void OnDisable()
    {
        OnShoot -= FireAnimation;
        OnShoot -= ShootProjectile;
        OnShoot -= ResetLastFireTime;
        OnShoot -= GunScreenShake;
        PlayerInput.FireAction -= HandleFireInput;
        PlayerInput.LookAction -= HandleLookInput;

    }

    private void Shoot()
    {
        if (_isFiring && Time.time >= _lastFireTime + _gunFireCD)
        {
            OnShoot?.Invoke();
        }
    }
    private void HandleFireInput(bool isFiring)
    {
        _isFiring = isFiring;
    }

    private void ShootProjectile()
    {
        GameObject bullet = GameManager.Instance.PoolManager.Get(_bulletPrefab.gameObject, _bulletSpawnPoint.position, Quaternion.identity);
        Bullet newBullet = bullet.GetComponent<Bullet>();
        newBullet.Init(this, _bulletSpawnPoint.position, _aimTargetPos);
    }

    private void ResetLastFireTime()
    {
        _lastFireTime = Time.time + _gunFireCD;
    }

    private void RotateGun()
    {
        Vector3 localDirection;

        if (_isUsingPointer)
        {
            _aimTargetPos = Camera.main.ScreenToWorldPoint(_mouseScreenPos);
            localDirection = PlayerController.Instance.transform.InverseTransformPoint(_aimTargetPos);
        }
        else
        {
            _aimTargetPos = (Vector2)_bulletSpawnPoint.position + _gamepadAimDir;
            localDirection = PlayerController.Instance.transform.InverseTransformDirection(_gamepadAimDir);
        }

        float angle = Mathf.Atan2(localDirection.y, localDirection.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0f, 0f, angle);
    }
    private void HandleLookInput(Vector2 lookValue, bool isPointer)
    {
        _isUsingPointer = isPointer;

        if (isPointer)
        {
            _mouseScreenPos = lookValue;
        }
        else if (lookValue.sqrMagnitude > 0.01f)
        {
            _gamepadAimDir = lookValue.normalized;
        }
    }
    private void FireAnimation()
    {
        animator.Play(FIRE_HASH, 0, 0f);
    }


    public void ReleaseBulletFromPool(Bullet bullet)
    {
        GameManager.Instance.PoolManager.Release(bullet.gameObject);
    }

    private void GunScreenShake()
    {
        _impulseSource.GenerateImpulse();
    }

}
