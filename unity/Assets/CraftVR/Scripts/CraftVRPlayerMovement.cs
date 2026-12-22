using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Basic controller-driven locomotion for a Unity XR Origin.
/// Assign a CharacterController on the XR Origin, the headset camera,
/// and Input System actions for move (Vector2) and turn (float).
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CraftVRPlayerMovement : MonoBehaviour
{
    [Header("XR references")]
    [SerializeField] private Transform headCamera;

    [Header("Input actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference turnAction;

    [Header("Movement")]
    [SerializeField, Min(0.1f)] private float moveSpeed = 2.5f;
    [SerializeField, Min(0f)] private float gravity = 9.81f;

    [Header("Turning")]
    [SerializeField] private bool useSnapTurning = true;
    [SerializeField, Range(15f, 90f)] private float snapTurnDegrees = 45f;
    [SerializeField, Range(0.1f, 1f)] private float snapTurnCooldown = 0.35f;
    [SerializeField, Min(30f)] private float smoothTurnSpeed = 90f;

    private CharacterController characterController;
    private float verticalVelocity;
    private float nextSnapTurnTime;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        moveAction?.action?.Enable();
        turnAction?.action?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.action?.Disable();
        turnAction?.action?.Disable();
    }

    private void Update()
    {
        if (headCamera == null || characterController == null)
            return;

        MovePlayer();
        TurnPlayer();
    }

    private void MovePlayer()
    {
        Vector2 input = moveAction?.action != null
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        Vector3 forward = Vector3.ProjectOnPlane(headCamera.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(headCamera.right, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -1f;
        else
            verticalVelocity -= gravity * Time.deltaTime;

        Vector3 velocity = direction * moveSpeed;
        velocity.y = verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);
    }

    private void TurnPlayer()
    {
        if (turnAction?.action == null)
            return;

        float input = turnAction.action.ReadValue<float>();
        if (useSnapTurning)
        {
            if (Mathf.Abs(input) > 0.7f && Time.time >= nextSnapTurnTime)
            {
                transform.Rotate(0f, Mathf.Sign(input) * snapTurnDegrees, 0f);
                nextSnapTurnTime = Time.time + snapTurnCooldown;
            }
        }
        else
        {
            transform.Rotate(0f, input * smoothTurnSpeed * Time.deltaTime, 0f);
        }
    }
}
