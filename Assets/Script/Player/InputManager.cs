using UnityEngine;
using UnityEngine.InputSystem;

using static InputSystem_Actions;

using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour, IPlayerActions
{
    public InputSystem_Actions _inputActions;

    private Vector2 moveInput;

    [SerializeField]
    private PlayerMovement _playerMovement;
    [SerializeField]
    private ThrowObject _throwObject;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();

        _inputActions.Player.SetCallbacks(this);
    }

    private void Update()
    {
        
        if(Keyboard.current.aKey.isPressed)
        {
            _playerMovement.PlayerGoLeft();
        }
        else{
            _playerMovement._animator.SetBool("isWalk", false);
        }
        if(Keyboard.current.dKey.isPressed)
        {
            _playerMovement.PlayerGoRight();
        }else{
            _playerMovement._animator.SetBool("isWalk", false);
        }
        if(Keyboard.current.spaceKey.isPressed)
        {
            _throwObject.ThrowObjectTrig();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

    }

    public void OnLook(InputAction.CallbackContext context)
    {

    }
    public void OnAttack(InputAction.CallbackContext context)
    {

    }
    public void OnInteract(InputAction.CallbackContext context)
    {

    }
    public void OnCrouch(InputAction.CallbackContext context)
    {

    }
    public void OnJump(InputAction.CallbackContext context)
    {

    }
    public void OnPrevious(InputAction.CallbackContext context)
    {

    }
    public void OnNext(InputAction.CallbackContext context)
    {

    }
    public void OnSprint(InputAction.CallbackContext context)
    {

    }


}
