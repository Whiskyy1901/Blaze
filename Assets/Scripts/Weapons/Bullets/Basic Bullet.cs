using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BasicBullet : BulletBase
{
    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    protected override void LastSequence()
    {
        Destroy(this.gameObject);
    }

    protected override void Move()
    {
        Vector2 target = Vector2.right *_moveSpeed;
        _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, target, 100 * Time.fixedDeltaTime);
    }
}
