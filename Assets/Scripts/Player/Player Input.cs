using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [HideInInspector] public bool isTakingInput;
    
    private InputAction _moveAction;
    private Vector2 _moveInput;
    private InputAction _shootAction;
    private bool _isShootHeld;
    private bool _isShootPressed;
    private InputAction _dashAction;
    private bool _isDashPresses;
    
    public Vector2 MoveInput => _moveInput;
    public bool IsShootHeld => _isShootHeld;
    public bool IsShootPressed => _isShootPressed;
    public bool IsDashPresses => _isDashPresses;

    private void Awake()
    {
        isTakingInput = true;
        _moveAction = InputSystem.actions.FindAction("Move");
        _shootAction = InputSystem.actions.FindAction("Shoot");
        _dashAction = InputSystem.actions.FindAction("Dash");
    }

    private void Update()
    {
        if(!isTakingInput)
            return;
        
        _moveInput = _moveAction.ReadValue<Vector2>();
        _isShootHeld = _shootAction.IsInProgress();
        _isShootPressed = _shootAction.WasPressedThisFrame();
        _isDashPresses = _dashAction.WasPressedThisFrame();
    }
}
