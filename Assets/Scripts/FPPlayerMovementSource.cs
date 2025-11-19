using UnityEngine;
using static UnityEditor.Searcher.SearcherWindow.Alignment;
using static UnityEngine.InputSystem.Controls.AxisControl;

public class FPPlayerMovementSource : MonoBehaviour
{
    public float maxGroundSpeed = 320f; // Maximum speed on the ground
    public float maxAirSpeed = 30f; // Maximum speed in the air
    public float maxAccel = 10f * 320f; // Maximum acceleration
    public float jumpSpeed = 10f; // Vertical velocity for jumping
    public float gravity = 20f; // Gravity force applied to the player

    public float friction = 5f; // Ground friction value
    public bool isGrounded; // Ground state tracking

    public float mouseSensitivity = 100f; // Sensitivity for mouse movement

    private CharacterController characterController;

    private Vector3 velocity; // Player's current velocity
    private float rotationY; // Tracks the player's yaw (horizontal rotation)
    private float rotationX; // Tracks the player's pitch (vertical rotation)

    public Transform cameraTransform; // Reference to the player's camera transform
    public float verticalLookLimit = 80f; // Limit for vertical look angle (in degrees)

    private void Start() {
        // Lock the cursor to the game window
        Cursor.lockState = CursorLockMode.Locked;

        characterController = GetComponent<CharacterController>();
    }

    private void Update() {
        // Ground state
        isGrounded = characterController.isGrounded;

        HandleMouseLook();

        float moveHorizontal = Input.GetAxisRaw( "Horizontal" );
        float moveVertical = Input.GetAxisRaw( "Vertical" );
        Vector3 dir = ( transform.right * moveHorizontal + transform.forward * moveVertical ).normalized;

        if( Input.GetButtonDown( "Jump" ) ) {
            if( isGrounded ) {
                velocity.y = jumpSpeed;
                isGrounded = false;
            }
        }

        // Gravity
        velocity.y -= gravity * Time.deltaTime;

        // Movement state
        if( isGrounded ) {
            velocity = UpdateVelocityGround( dir, velocity, Time.deltaTime );
        } else {            
            velocity = UpdateVelocityAir( dir, velocity, Time.deltaTime );
        }

        // Move CharacterController
        characterController.Move( velocity * Time.deltaTime );

        // Prevent downward velocity from stacking when grounded
        if( isGrounded && velocity.y < 0 ) {
            velocity.y = 0;
        }
    }

    private void HandleMouseLook() {
        float mouseX = Input.GetAxis( "Mouse X" ) * mouseSensitivity * Time.deltaTime; // Horizontal rotation (yaw)
        float mouseY = Input.GetAxis( "Mouse Y" ) * mouseSensitivity * Time.deltaTime; // Vertical rotation (pitch)

        // Update rotation
        rotationY += mouseX; 

        rotationX -= mouseY;
        rotationX = Mathf.Clamp( rotationX, -verticalLookLimit, verticalLookLimit );

        // Apply horizontal rotation to the player and vertical rotation to the camera
        transform.rotation = Quaternion.Euler( 0, rotationY, 0 );
        cameraTransform.localRotation = Quaternion.Euler( rotationX, 0, 0 );
    }

    private Vector3 UpdateVelocityGround( Vector3 wishDir, Vector3 currentVelocity, float deltaTime ) {
        //bool isAccelerating = wishDir.magnitude > 0;
        //if( !isAccelerating ) {
        //    currentVelocity = ApplyFriction( currentVelocity, deltaTime );
        //}

        float currentSpeed = Vector3.Dot( currentVelocity, wishDir );
        float addSpeed = Mathf.Clamp( maxGroundSpeed - currentSpeed, 0, maxAccel * deltaTime );
        return currentVelocity + addSpeed * wishDir;
    }

    private Vector3 UpdateVelocityAir( Vector3 wishDir, Vector3 currentVelocity, float deltaTime ) {
        float currentSpeed = Vector3.Dot( currentVelocity, wishDir );
        float addSpeed = Mathf.Clamp( maxAirSpeed - currentSpeed, 0, maxAccel * deltaTime );
        return currentVelocity + addSpeed * wishDir;
    }

    private Vector3 ApplyFriction( Vector3 velocity, float deltaTime ) {
        float speed = velocity.magnitude;

        if( speed != 0 ) {
            float drop = speed * friction * deltaTime;
            float newSpeed = Mathf.Max( speed - drop, 0 );
            velocity = velocity.normalized * newSpeed;
        }

        return velocity;
    }
}
