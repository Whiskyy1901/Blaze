using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D _rb;
    private PlayerInput _input;
    
    [Header("Movement Variables")]
    [SerializeField] public float _moveSpeed = 5f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<PlayerInput>();

        _rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void Update()
    {
        //Face Towards Cursor
        _rb.rota
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _input.MoveInput.normalized * _moveSpeed;
    }
}
