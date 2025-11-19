using Unity.VisualScripting;
using UnityEngine;

public class SourceMovementController: MonoBehaviour {
    public float runSpeed = 10f;
    public float maxAcceleration = 5f;
    public float movementScale = 1f;
    public float sensitivity = 2f;
    public float jumpForce = 12f;
    public float gravityScale = 2f;
    public float friction = 5f;
    public float groundDistance = 0.4f;
    public float sphereRadius = 0.4f;
    public float maxSlopeAngel = 45f;
    public float acceleration = 10f; // Similar to Unreal's "Acceleration"
    public float maxSpeed = 5f; // Similar to Unreal's "Max Walk Speed"
    public float airControlMultiplier = 1.8f;
    public float noInputFrictionMultiplier = 2f;
    public bool externalForceActive = false; // Set to true when external forces are active
    public LayerMask groundMask;
    public Transform cameraHolderTransform;
    public Transform cameraTransform;

    private Rigidbody rb;
    private Transform groundCheck;
    private float yaw;
    private float pitch;
    private float moveHorizontal;
    private float moveVertical;
    private float mouseX;
    private float mouseY;
    private Vector3 slopeNormal;
    private bool isGrounded;
    private bool jump;

    void Start() {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        groundCheck = transform.Find( "GroundCheck" );
    }

    void Update() {
        CheckGrounded();

        // Get mouse input for yaw and pitch
        mouseX = Input.GetAxis( "Mouse X" ) * sensitivity;
        mouseY = Input.GetAxis( "Mouse Y" ) * sensitivity;
                
        // Update yaw and pitch
        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp( pitch, -90f, 90f );

        // Rotate the CameraHolder horizontally (yaw)
        cameraHolderTransform.rotation = Quaternion.Euler( 0f, yaw, 0f );
        // Rotate the camera vertically (pitch)
        cameraTransform.localRotation = Quaternion.Euler( pitch, 0f, 0f );

        // Get input values for movement
        moveHorizontal = Input.GetAxisRaw( "Horizontal" );
        moveVertical = Input.GetAxisRaw( "Vertical" );

        // Handle jump input
        if( ( Input.GetButtonDown( "Jump" ) || (Input.GetAxis( "Mouse ScrollWheel" ) < 0 ) ) && isGrounded ) {
            jump = true;
        }
    }

    void FixedUpdate() {
        // Calculate wish direction based on input and camera direction
        Vector3 wishDirection = ( cameraHolderTransform.forward * moveVertical + cameraHolderTransform.right * moveHorizontal ).normalized;

        // Get current velocity
        Vector3 currentVelocity = rb.linearVelocity;

        // Project current velocity onto wish direction
        float currentSpeed = Vector3.Dot( currentVelocity, wishDirection );

        // Calculate add speed
        float addSpeed = Mathf.Max( 0, Mathf.Min( runSpeed - currentSpeed, maxAcceleration * Time.fixedDeltaTime ) );

        // Slope adjusted wishDirection
        if( isGrounded ) {
            Vector3 projectedMove = Vector3.Cross( Vector3.Cross( slopeNormal, wishDirection ).normalized, slopeNormal );   // project the movement vector onto the slope plane and normalize it
            wishDirection = projectedMove.normalized * wishDirection.magnitude;                                             // scale the projected vector to preserve the original magnitude (if we had accounted for console. Right now wishDir does not)
        }

        // Dynamically adjust movement scale based on grounded/airborne state
        float adjustedMovementScale = isGrounded ? movementScale : movementScale * airControlMultiplier; // Increase turning in the air

        // Calculate and apply the movement force
        Vector3 force = addSpeed * adjustedMovementScale * wishDirection;
        rb.AddForce( force, ForceMode.Acceleration );
        
        // Apply jump force
        if( jump ) {
            rb.AddForce( Vector3.up * jumpForce, ForceMode.VelocityChange );
            jump = false;
            isGrounded = false;
        }

        // Apply custom gravity
        Vector3 customGravity = Physics.gravity * gravityScale;
        rb.AddForce( customGravity, ForceMode.Acceleration );
    }

    void CheckGrounded() {
        // SphereCast for broader ground detection
        if( Physics.SphereCast( groundCheck.position, sphereRadius, -transform.up, out RaycastHit hit, groundDistance, groundMask ) ) {
            if( IsValidGround( hit.normal ) ) {
                slopeNormal = hit.normal;
                isGrounded = true;
                return;
            }
        }
                
        // Raycast as a fallback
        if( Physics.Raycast( groundCheck.position, -transform.up, out hit, groundDistance, groundMask ) ) {
            if( IsValidGround( hit.normal ) ) {
                slopeNormal = hit.normal;
                isGrounded = true;
                return;
            }
        } 

        // fallback when no valid ground is detected
        slopeNormal = Vector3.up;
        isGrounded = false;
    }

    bool IsValidGround( Vector3 normal ) {
        // check the slope angle to determine if the surface is valid ground
        return Vector3.Angle( Vector3.up, normal ) <= maxSlopeAngel;
    }

}