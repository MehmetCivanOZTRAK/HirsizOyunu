using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private Transform _playerOrientation;
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;


    [Header("Jump Settings")]
    [SerializeField] private float jumpForce;
    [SerializeField] private bool _canJump;
    [SerializeField] private float _jumpCooldown;
    [SerializeField] private float _airMultiplier;

    [Header("Crouch Settings")]
    [SerializeField] private float _crouchSpeed;
    [SerializeField] private float _crouchHeight;
    [SerializeField] private KeyCode _crouchKey = KeyCode.LeftControl;
    private float _StartYScale;

    [Header("Ground Check")]
    [SerializeField] private float _playerheight;
    [SerializeField] private LayerMask _gronudLayer;


    private Rigidbody _playerRigidbody;
    private Vector3 _movement;
    private float moveHorizontal, moveVertical;
    private Animator _playerAnimator;
    private StateController _stateController;


    private void Awake()
    {
        _stateController = GetComponent<StateController>();
        _playerRigidbody = GetComponent<Rigidbody>();
        _playerRigidbody.freezeRotation = true;
        _playerAnimator = GetComponentInChildren<Animator>();
        _StartYScale = transform.localScale.y;
    }
    private void Update()
    {
        SetInputs();
        SetStates();

    }
    private void FixedUpdate()
    {
        SetPlayerMovement();
    }

    private void SetInputs()
    {
        moveHorizontal = Input.GetAxisRaw("Horizontal");
        moveVertical = Input.GetAxisRaw("Vertical");

        if (Input.GetKeyDown(KeyCode.Space) && _canJump && IsGrounded())
        {
            _canJump = false;
            SetJump();
            Invoke(nameof(ResetJumping), _jumpCooldown);


        }

    }

    private void SetStates()
    {
        var movementDirection = GetMovementDirection();
        var isGrounded = IsGrounded();
        var _currentState = _stateController.GetCurrentState();

        var newState = _currentState switch
        {
            _ when movementDirection == Vector3.zero && isGrounded => PlayerState.Idle,
            _ when movementDirection != Vector3.zero && isGrounded => PlayerState.Walking,
            _ when !_canJump && !isGrounded => PlayerState.Jumping,
            _ when Input.GetKey(KeyCode.LeftControl) && isGrounded => PlayerState.Crouching,
            _ => _currentState
        };

        if (newState != _currentState)
        {
            _stateController.ChangeState(newState);
        }
        Debug.Log(newState);
    }

    private void SetPlayerMovement()
    {
       

        _movement = _playerOrientation.forward * moveVertical + _playerOrientation.right * moveHorizontal;

        _playerRigidbody.linearVelocity = new Vector3(_movement.normalized.x * _speed , _playerRigidbody.linearVelocity.y,
        _movement.normalized.z * _speed);


    }

    private void SetJump()
    {
        _playerRigidbody.linearVelocity = new Vector3(_playerRigidbody.linearVelocity.x, 0f, _playerRigidbody.linearVelocity.z);
        _playerRigidbody.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJumping()
    {
        _canJump = true;
    }

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, _playerheight * 0.5f + 0.2f, _gronudLayer);
    }

    private Vector3 GetMovementDirection()
    {
        return _movement.normalized;
    }

   




}
