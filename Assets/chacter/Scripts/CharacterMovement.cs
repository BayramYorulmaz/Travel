using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterMovement : MonoBehaviour
{

    private CharacterController characterController;
    private CharacterInputAction characterInputAction;
    private Vector2 moveInput;
    private bool SpringHeld;
    [Header("speeds")]
    public float moveSpeed = 3.5f;

    public float springSpeed = 6.5f;

    public float acceliration = 10f;

    public float deceleration = 15f;

    private Vector3 velocity;


    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        if (characterInputAction == null)
        {
            characterInputAction = new CharacterInputAction();
        }
        characterInputAction.Enable();
        characterInputAction.Character.move.performed += OnMovePerfermed;
        characterInputAction.Character.move.canceled += OnMoveCanceled;
    }
    private void OnDisable()
    {
        if (characterInputAction != null)
        {
            characterInputAction.Character.move.performed -= OnMovePerfermed;
            characterInputAction.Character.move.canceled -= OnMoveCanceled;
            characterInputAction.Disable();

        }
    }
    // Update is called once per frame
    void Update()
    {
        float dt = Time.deltaTime;
        Vector3 inputDir;
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        Vector3 left = Vector3.left;
        Vector3 down = Vector3.down;

        inputDir = (right * moveInput.x + forward * moveInput.y);

        float targetSpeed = (SpringHeld ? springSpeed : moveSpeed);

        Vector3 targetHorizontalVel = inputDir * targetSpeed;

        Vector3 HorizontalVel = new Vector3(velocity.x, 0f, velocity.z);

        float rate = (targetHorizontalVel.magnitude > HorizontalVel.magnitude ? acceliration : deceleration);
        HorizontalVel = Vector3.MoveTowards(HorizontalVel, targetHorizontalVel, rate * dt);

        velocity = new Vector3(HorizontalVel.x, velocity.y, HorizontalVel.z);

        characterController.Move(velocity * dt);
    }

    private void OnMovePerfermed(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
        moveInput = Vector2.zero;
    }



}
