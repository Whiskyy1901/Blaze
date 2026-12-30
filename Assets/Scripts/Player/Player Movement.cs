    using System;
    using System.Collections;
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
    public class PlayerMovement : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private PlayerInput _input;
        
        [Header("Movement Variables")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _acceleration = 60f;
        
        [Header("Dash Settings")]
        [SerializeField] private float _dashForce = 10f;
        [SerializeField] private float _dashDuration = 0.2f;
        [SerializeField] private float _dashCooldown = 1f;
        private float _timeSinceLastDash;
        private bool _isDashing;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _input = GetComponent<PlayerInput>();

            _rb.gravityScale = 0f;
        }

        private void Update()
        {
            _timeSinceLastDash += Time.deltaTime;

            if (_input.IsDashPressed && _timeSinceLastDash >= _dashCooldown && _input.MoveInput != Vector2.zero)
            {
                _timeSinceLastDash = 0;
                StartCoroutine(Dash(_input.MoveInput.normalized * _dashForce, _dashDuration));
            } 
            else if (_input.IsDashPressed && _timeSinceLastDash >= _dashCooldown && _input.MoveInput == Vector2.zero)
            {
                _timeSinceLastDash = 0;
                StartCoroutine(Dash(Vector2.down * _dashForce, _dashDuration));
            }
        }

        private void FixedUpdate()
        {
            if (_isDashing) return;
            
            Vector2 target = _input.MoveInput.normalized * _moveSpeed;
            _rb.linearVelocity = Vector2.MoveTowards(_rb.linearVelocity, target, _acceleration * Time.fixedDeltaTime);
        }

        private IEnumerator Dash(Vector2 dashForce, float dashDuration)
        {
            _isDashing = true;
            _rb.AddForce(dashForce, ForceMode2D.Impulse);
            yield return new WaitForSeconds(dashDuration);
            _isDashing = false;
        } 
    }
