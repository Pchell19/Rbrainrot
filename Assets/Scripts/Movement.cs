using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] public float gravity = 1f;
    [SerializeField] private float jumpForce = 1f;
    [SerializeField] private GameObject cameraPoint;

    private Vector3 moveInput;

    private Quaternion targetRotation;
    private Vector3 cameraPointRotation;


    private float verticalVelocity;
    private Vector3 movement;

    private bool onGround;
    private bool jumpReqwested = false;

    private CharacterController CC;
    private Animator Ator;

    private Input inputActions;

    void Awake()
    {
        CC = GetComponent<CharacterController>();
        Ator = GetComponent<Animator>();
        inputActions = new Input();
        inputActions.Player.Jump.performed += OnJump;
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    void FixedUpdate()
    {
        moveInput = new Vector3(inputActions.Player.Move.ReadValue<Vector2>().x, 0 , inputActions.Player.Move.ReadValue<Vector2>().y);
        //Ator.SetBool("inAir", !onGround);

        onGround = CC.isGrounded;
        Gravity();
        Rotate(rotationSpeed);
        
        

        if (jumpReqwested && onGround)
        {
            Debug.LogWarning("Ïðûæîê!");
            Jump();
            //Ator.SetBool("Jump", true);
        }
        else
        {
            //Ator.SetBool("Jump", false);
        }

        Move(moveSpeed);
    }

    private void Rotate(float rotationSpeed)
    {
        if (moveInput.magnitude > 0)
        {
            cameraPointRotation = cameraPoint.transform.rotation.eulerAngles.y * Vector3.up;
            targetRotation = Quaternion.LookRotation(moveInput) * Quaternion.Euler(cameraPointRotation);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed);
        }
    }

    private void Move(float moveSpeed)
    {
        if (moveInput.magnitude > 0)
        {
            //Ator.SetFloat("moveSpeed", moveSpeed);
            movement = moveSpeed * transform.forward * Time.fixedDeltaTime;
        }
        else
        {
            //Ator.SetFloat("moveSpeed", 0f);
            movement = Vector3.zero;
        }
        movement.y = verticalVelocity;
        CC.Move(movement);
    }

    private void Gravity()
    {
        if (onGround)
        {
            verticalVelocity = -0.1f;
        }
        else
        {
            verticalVelocity -= gravity * Time.fixedDeltaTime;
        }
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (onGround)
        {
            jumpReqwested = true;
        }  
    }

    private void Jump()
    {
        verticalVelocity = jumpForce;
        jumpReqwested = false;
    }

    private void OnDisable()
    {
        inputActions.Disable();
        inputActions.Player.Jump.performed -= OnJump;
    }
}

