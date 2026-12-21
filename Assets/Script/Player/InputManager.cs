using UnityEngine;
using UnityEngine.InputSystem;

using static InputSystem_Actions;

using UnityEngine.EventSystems;

public class InputManager : MonoBehaviour, IPlayerActions
{
    public InputSystem_Actions _inputActions;

    [SerializeField]
    private float moveSpeed = 10;

    private Vector2 moveInput;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();

        _inputActions.Player.SetCallbacks(this);
    }

    private void Update()
    {
        
        if(Keyboard.current.aKey.isPressed)
        {
            transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
            Debug.Log("A Press");
        }
        if(Keyboard.current.dKey.isPressed)
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
            Debug.Log("D Press");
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
