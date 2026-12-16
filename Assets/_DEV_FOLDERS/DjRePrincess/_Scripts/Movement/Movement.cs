using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Purpose: Make the Player move
[RequireComponent(typeof(CharacterController))]
public class Movement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float gravity = 9.82f;

    private CharacterController charController;
    private InputAction moveAction;
    private Vector3 moveDirection = Vector3.zero;

    private bool IsMainMenuOpen()
    {
        return SceneManager.GetActiveScene().name == "MainMenu";
    }

    private void Start()
    {
        charController = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        // Disable movement while the main menu is active.
        if (IsMainMenuOpen())
        {
            moveDirection = Vector3.zero;
            return;
        }

        if (moveAction == null)
            return;

        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        HandleMovement(moveVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        // Convert local movement direction to world space.
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(
            moveVector.y * walkSpeed,
            moveVector.x * walkSpeed
        );

        moveDirection = (forward * newSpeed.x) +
                        (right * newSpeed.y);

        moveDirection.y = oldY;

        // Apply gravity.
        if (!charController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // Move the player.
        charController.Move(moveDirection * Time.deltaTime);
    }

    public void SetMovementSpeed(float speed)
    {
        walkSpeed = speed;
    }
}