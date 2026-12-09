using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform BulletSpawnPoint => _bulletSpawnPoint;
    private Vector2 _mousePos;

    [SerializeField] private Transform _bulletSpawnPoint;
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private float _gunFireCD =0.02f;
    private float _lastFireTime = -Mathf.Infinity;

    private void Update()
    {
        RotateGun();
        Shoot();
    }

    private void Shoot()
    {
       if (Input.GetMouseButton(0) && Time.time >= _lastFireTime + _gunFireCD)
     {
        ShootProjectile();
     }
    }

    private void ShootProjectile()
    {
        _lastFireTime = Time.time;
        Bullet newBullet = Instantiate(_bulletPrefab, _bulletSpawnPoint.position, Quaternion.identity);
        newBullet.Init(_bulletSpawnPoint.position, _mousePos);
    }
    
    private void RotateGun()
    {
        _mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        var direction = PlayerController.Instance.transform.InverseTransformPoint(_mousePos);
        var angleLimit = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(0, 0, angleLimit);
    }

}
