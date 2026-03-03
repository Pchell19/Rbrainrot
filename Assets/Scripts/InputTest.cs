using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : MonoBehaviour
{
    private Input inputActions;
    private Vector2 ib;
    void Awake()
    {
        inputActions = new Input();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    void FixedUpdate()
    {
        if (inputActions.Player.Jump.triggered)
        {
            Debug.Log("Jump");
        }

        ib = inputActions.Player.Aim.ReadValue<Vector2>();
        if (ib.magnitude > 0)
        {
            //Debug.Log(ib);
        }
    }
}
