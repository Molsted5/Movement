using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SourceMovementController: MonoBehaviour {
    public float sensitivity = 2f;
    public float runSpeed = 10f;
    public float airSpeed = 5f;
    public float runAccel = 120f;
    public float airAccel = 120f;
    public float gravityScale = 2f;
    public float jumpForce = 12f;
    //public float friction = 5f;
    public float groundDistance = 0.4f;
    public float sphereRadius = 0.4f;
    public float maxSlopeAngel = 45f;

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
    private bool isJumping;

    void Start() {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        groundCheck = transform.Find( "GroundCheck" );
    }

    void Update() {
        CheckGrounded();

        // Get mouse input for yaw and pitch
        mouseX = Input.GetAxis( "Mouse X" ) * sensitivity; //raw?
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
        if( ( Input.GetButtonDown( "Jump" ) || (Input.GetAxis( "Mouse ScrollWheel" ) < 0 ) ) && isGrounded && !isJumping ) {
            jump = true;
        }
    }

    void FixedUpdate() {
        // Calculate wish direction based on move input and camera direction
        Vector3 wishDirection = ( cameraHolderTransform.forward * moveVertical + cameraHolderTransform.right * moveHorizontal ).normalized;

        // Get current velocity
        Vector3 currentVelocity = rb.linearVelocity;

        // Apply friction using current velocity if not grounded and not jumping

        // Project current velocity onto wish direction
        float currentSpeed = Vector3.Dot( currentVelocity, wishDirection );

        // Calculate add speed
        float maxSpeed = isGrounded ? runSpeed : airSpeed;
        float maxAccel = isGrounded ? runAccel : airAccel;
        float addSpeed = Mathf.Max( 0, Mathf.Min( maxSpeed - currentSpeed, maxAccel * Time.fixedDeltaTime ) );

        // Slope adjusted wishDirection
        if( isGrounded ) {
            Vector3 projectedMove = Vector3.Cross( Vector3.Cross( slopeNormal, wishDirection ).normalized, slopeNormal );   // project the movement vector onto the slope plane and normalize it
            wishDirection = projectedMove.normalized * wishDirection.magnitude;                                             // scale the projected vector to preserve the original magnitude (if we had accounted for console. Right now wishDir does not)
        }

        // Calculate and apply the movement force
        Vector3 force = addSpeed * wishDirection;
        //rb.AddForce( force, ForceMode.Acceleration );
        rb.linearVelocity += force;
        
        // Apply jump force
        if( jump ) {
            rb.AddForce( Vector3.up * jumpForce, ForceMode.VelocityChange );
            jump = false;
            StartCoroutine( JumpingCoroutine( 0.15f ) ); // The action of jumping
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

    IEnumerator JumpingCoroutine( float jumpDuration ) {
        isJumping = true;
        yield return new WaitForSeconds( jumpDuration );
        isJumping = false;
    }
}