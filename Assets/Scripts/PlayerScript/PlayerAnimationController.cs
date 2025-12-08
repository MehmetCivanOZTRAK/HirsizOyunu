using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
[SerializeField] private Animator _playerAnimator;


private PlayerController _playerController;
private StateController _stateController;

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _stateController = GetComponent<StateController>();
    }

    private void Update()
    {
        SetPlayerAnimation();
    }

    private void SetPlayerAnimation()
    {
        var currentState = _stateController.GetCurrentState();

        switch (currentState)
        {
            case PlayerState.Idle:
                _playerAnimator.Play("Idle");
                break;
            case PlayerState.Walking:
                _playerAnimator.Play("Walk");
                break;
            case PlayerState.Jumping:
                _playerAnimator.Play("Jump");
                break;
            case PlayerState.Crouching:
                _playerAnimator.Play("Crouch");
                break;
        }
    }
}
