using UnityEngine;

public class InputTest : MonoBehaviour
{
    private Input inputActions;
    void Awake()
    {
        inputActions = new Input();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (inputActions.Player.Jump.triggered)
        {
            Debug.Log("Jump");
        }
    }
}
