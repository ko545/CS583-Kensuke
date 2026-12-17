using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Purpose: Make the Player move
[RequireComponent(typeof(CharacterController))]

public class Movement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 10f;
    [SerializeField] private float gravity = 9.82f;
    [SerializeField] float soundTimer;
    private CharacterController charController;
    private InputAction moveAction;
    private Vector3 moveDirection = Vector3.zero;
    private AudioSource footStepSource;
    private bool alternatingFootstepBool;

    private void Start()
    {
        charController = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        footStepSource = charController.gameObject.AddComponent<AudioSource>();
    }

    private void Update()
    {
        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        HandleMovement(moveVector);
        handleSoundMovement(moveVector.magnitude);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        // from local to world space
        // isnt this the WASD, both vertical and horizontal movement ? 
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;
        Vector2 newSpeed = new Vector2(moveVector.y * walkSpeed, moveVector.x * walkSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = oldY;
        
        // gravity
        if (!charController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // move the actual char controller
        charController.Move(moveDirection * Time.deltaTime);

        
    }

    private void handleSoundMovement(float magnitude)
    {
     if(magnitude > 0)
     {
        if(soundTimer >= 0)
        {
            soundTimer -= Time.deltaTime;
        }   
        if(soundTimer < 0)
        {
            if(alternatingFootstepBool == true)
            {
                footStepSource.pitch = 0.5f;
            }
            else
            {
                footStepSource.pitch = 1.0f;
            }
            alternatingFootstepBool = !alternatingFootstepBool;
            
            footStepSource.PlayOneShot(SoundManager.sfx.sounds[2],0.5f);
            soundTimer = 0.25f;

         }
     }
     else
     {
        soundTimer = 0;
        footStepSource.Stop();
     }
    }
}

