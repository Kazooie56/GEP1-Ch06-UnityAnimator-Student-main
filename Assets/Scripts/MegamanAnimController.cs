using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class MegamanAnimController : MonoBehaviour
{
    public Animator animController;
    public Vector2 moveInput;
    private int moveInputXHash = Animator.StringToHash("MoveInputX");
    void Start()
    {
        animController = GetComponent<Animator>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (context.performed || context.canceled)
        {
            animController.SetFloat(moveInputXHash, moveInput.x);
        }
    }
}
