using UnityEngine;
using UnityEngine.InputSystem;

public class BoolAnimationController : MonoBehaviour
{
    // THIS IS IRRELEVANT I BELIEVE



    /// <summary> Convert Strings to Pre-cached Hashes for Animator Parameters
    /// 
    /// Using Strings to reference Animator parameters is discouraged in high-performance scenarios.
    /// 
    /// Example: animator.SetBool("isRotating", true);  
    /// 
    /// This works but is inefficient because Unity must "hash" (convert) the string to an integer 
    /// and perform a dictionary lookup every single time the line is called.
    /// 
    /// Using a Pre-cached Hash (int) is the professional standard:
    /// 1. We convert the string to an ID once at startup: Animator.StringToHash("isRotating").
    /// 2. We use that ID for all future calls.
    /// 
    /// This allows the Animator to jump directly to the memory address of the parameter,
    /// skipping the search process entirely.
    /// 
    /// </summary>


    public Animator animator;


    // Store Animator references using a hash for better performance
    private int IsRotatingHash = Animator.StringToHash("isRotating");


    public void ToggleSpin(InputAction.CallbackContext context)
    {
        if (context.performed && (animator.GetBool(IsRotatingHash) == true))
        {
            animator.SetBool(IsRotatingHash, false);
        }

        else if (context.performed && (animator.GetBool(IsRotatingHash) == false))
        {
            animator.SetBool(IsRotatingHash, true);
        }
    }
}
