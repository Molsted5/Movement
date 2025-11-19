using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement1 : MonoBehaviour
{
    public float runSpeed = 12f;
    public float airSpeed = 12f;
    public float runAccel = 120f;
    public float airAccel = 120f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;
    public float friction = 10f;
    public float sphereRadius = 0.4f;
    public float groundDistance = 0.4f;
    public Vector3 velocity;
    public LayerMask groundMask;

    Vector3 wishDir;
    Vector3 slopeNormal;
    bool isGrounded;
    bool isJumping;
    Transform groundCheck;
    CharacterController characterController;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        groundCheck = transform.Find( "GroundCheck" );
    }

    void Update()
    {
        //isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        isGrounded = CheckGrounded();

        // reset velocity if the player is grounded
        if( isGrounded && velocity.y < 0 ) {
            velocity.y = 0f; 
        }

        // returns -1, 0 or 1 for wasd
        float x = Input.GetAxisRaw( "Horizontal" );
        float z = Input.GetAxisRaw( "Vertical" );

        // calculate movement vector based on input
        wishDir = transform.right * x + transform.forward * z; // transform.right is the object's local coordinate system in world space
        
        // Normalize the movement vector to ensure it doesn't exceed a magnitude of 1
        if( wishDir.magnitude > 1 ) {
            wishDir = wishDir.normalized;
        }

        // Get current velocity
        Vector3 currentVelocity = characterController.velocity;

        if( isGrounded && !isJumping ) {
            currentVelocity = ApplyFriction( currentVelocity, Time.deltaTime );
        }

        // Project current velocity onto wish direction
        float currentSpeed = Vector3.Dot( currentVelocity, wishDir );

        // Calculate add speed
        float maxSpeed = isGrounded ? runSpeed : airSpeed;
        float maxAccel = isGrounded ? runAccel : airAccel;
        float addSpeed = Mathf.Max( 0, Mathf.Min( maxSpeed - currentSpeed, maxAccel * Time.deltaTime ) );
        // Adjust movement direction for slope
        if( isGrounded ) {
            Vector3 projectedMove = Vector3.Cross( Vector3.Cross( slopeNormal, wishDir ).normalized, slopeNormal ); // project the movement vector onto the slope plane and normalize it
            wishDir = projectedMove.normalized * wishDir.magnitude;                                                 // scale the projected vector to preserve the original magnitude
        }

        currentVelocity += wishDir * addSpeed;

        // Jump
        if( (Input.GetButtonDown( "Jump" ) || (Input.GetAxis( "Mouse ScrollWheel" ) < 0 ) ) && isGrounded ) {
            currentVelocity.y = Mathf.Sqrt( jumpHeight * -2f * gravity );
            StartCoroutine( JumpingCoroutine( 0.15f ) ); // The action of jumping
        }

        // Gravity
        currentVelocity.y += gravity * Time.deltaTime;

        // Move
        print( "runspeed: " + runSpeed + " currentSpeed: " + currentSpeed + " addspeed: " + addSpeed + " speed: " + characterController.velocity.magnitude );
        characterController.Move( currentVelocity * Time.deltaTime );

    }

    bool CheckGrounded() {

        // SphereCast for broader ground detection
        if( Physics.SphereCast( groundCheck.position, sphereRadius, -transform.up, out RaycastHit hit, groundDistance, groundMask ) ) {
            if( IsValidGround( hit.normal ) ) {
                slopeNormal = hit.normal;
                return true;
            }
        }

        // Raycast as a fallback
        if( Physics.Raycast( groundCheck.position, -transform.up, out hit, groundDistance, groundMask ) ) {
            if( IsValidGround( hit.normal ) ) {
                slopeNormal = hit.normal;
                return true;
            }
        }

        // fallback when no valid ground is detected
        slopeNormal = Vector3.up;
        return false;
    }

    bool IsValidGround( Vector3 normal ) {
        // check the slope angle to determine if the surface is valid ground
        float maxSlopeAngle = characterController.slopeLimit;
        return Vector3.Angle( Vector3.up, normal ) <= maxSlopeAngle;
    }

    Vector3 ApplyFriction( Vector3 velocity, float deltaTime ) {
        float speed = velocity.magnitude;
        if( speed != 0 ) {
            float drop = speed * friction * deltaTime;
            velocity *= Mathf.Max( speed - drop, 0 ) / speed;
        }
        return velocity;
    }

    IEnumerator JumpingCoroutine( float jumpDuration ) {
        isJumping = true;
        yield return new WaitForSeconds( jumpDuration );
        isJumping = false;
    }

}
