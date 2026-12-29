using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class Gun : MonoBehaviour
{
    public static Action OnShoot;
    public Transform BulletSpawnPoint => _bulletSpawnPoint;
    private Vector2 _mousePos;

    [SerializeField] private Transform _bulletSpawnPoint;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _gunFireCD =0.02f;
    private float _lastFireTime = -Mathf.Infinity;
    //private ObjectPool<Bullet> _bulletPool;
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

    }
    private void OnDisable()
    {
        OnShoot -= FireAnimation;
        OnShoot -= ShootProjectile;
        OnShoot -= ResetLastFireTime;
        OnShoot -= GunScreenShake;

    }

    private void Shoot()
    {
       if (Input.GetMouseButton(0) && Time.time >= _lastFireTime + _gunFireCD)
     {
        OnShoot?.Invoke();
     }
    }

    private void ShootProjectile()
    {
        //Bullet newBullet = Instantiate(_bulletPrefab, _bulletSpawnPoint.position, Quaternion.identity);
       // Bullet newBullet = _bulletPool.Get();
        GameObject bullet = GameManager.Instance.PoolManager.Get(_bulletPrefab.gameObject, _bulletSpawnPoint.position, Quaternion.identity);
        Bullet newBullet = bullet.GetComponent<Bullet>();
        newBullet.Init(this, _bulletSpawnPoint.position, _mousePos);
    }

    private void ResetLastFireTime()
    {
        _lastFireTime = Time.time + _gunFireCD;
    }
    
    private void RotateGun()
    {
        _mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var direction = PlayerController.Instance.transform.InverseTransformPoint(_mousePos);
        var angleLimit = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0, 0, angleLimit);
    }
    private void FireAnimation()
    {
        animator.Play(FIRE_HASH, 0, 0f);
    }

    //private void CreateBulletPool()
    //{
    //    _bulletPool = new ObjectPool<Bullet>
    //    (
    //        ()=> {return Instantiate(_bulletPrefab);} , bullet => {bullet.gameObject.SetActive(true);} , bullet => {bullet.gameObject.SetActive(false);} , bullet => {Destroy(bullet);}, false, 20, 40
    //    );
    //}
    public void ReleaseBulletFromPool(Bullet bullet)
    {
        GameManager.Instance.PoolManager.Release(bullet.gameObject);
    }
    
    private void GunScreenShake()
    {
        _impulseSource.GenerateImpulse();
    }

}
