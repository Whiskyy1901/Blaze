using System;
using Unity.Mathematics;
using UnityEngine;

public class ProjectileWeapon : MonoBehaviour
{
    //Bullet already handles damage and speed but that should be controllable from this script
    //Gun should have controllable spread, knockback, Damage falloff

    private PlayerInput _input;
    
    [Header("Bullet")]
    [SerializeField] private GameObject _bulletType;
    [SerializeField] private float _bulletSpeed;
    [SerializeField] private float _bulletDamage;
    
    [Header("Gun Settings")]
    [Tooltip("Bullets per Second")][SerializeField] private float _fireRate = 1;
    private float _timeBetweenShots;
    private float _timeSinceLastShot;
    [SerializeField] private Transform _firePos;

    private void Awake()
    {
        _input = this.gameObject.transform.root.GetComponentInChildren<PlayerInput>();
        _timeBetweenShots = 1 / _fireRate;
    }

    private void Update()
    {
        _timeSinceLastShot += Time.deltaTime;
        if(_input.IsShootPressed && _timeSinceLastShot >= _timeBetweenShots)
        {
            Shoot();
            _timeSinceLastShot = 0;
        }
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(_bulletType, _firePos.position, Quaternion.identity);
        BulletBase bulletBase = bullet.GetComponent<BulletBase>();
        bulletBase.UpdateProperties(_bulletSpeed, _bulletDamage);
    }
}
