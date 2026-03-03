using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private float cameraSensivity = 1;

    private Vector3 aimVector = Vector3.zero;
    private Input inputActions;
    private bool cameraLocked = true;
    private Quaternion startCameraRotation;
    void Awake()
    {  
        inputActions = new Input();
        startCameraRotation = transform.rotation;
        aimVector.x = startCameraRotation.eulerAngles.x;
        aimVector.y = startCameraRotation.eulerAngles.y;
        inputActions.Player.CursorLocker.performed += switchCameraMode;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    void FixedUpdate()
    {
        if (cameraLocked)
        {   
            Rotate();
        }
    }

    private void switchCameraMode(InputAction.CallbackContext context)
    {
        cameraLocked = !cameraLocked;
        transform.rotation = transform.parent.rotation;
    }

    private void Rotate()
    {
        if (inputActions.Player.GrabCamera.IsPressed())
        {
            Vector2 aimInput = inputActions.Player.Aim.ReadValue<Vector2>() * cameraSensivity;
            aimVector.x = Mathf.Clamp(aimVector.x - aimInput.y, -40f, 90f);
            aimVector.y += aimInput.x;
        }
        transform.rotation = Quaternion.Euler(aimVector);
    }
}