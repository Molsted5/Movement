using UnityEngine;

public class PlayerMovementBackup: MonoBehaviour {
    private Rigidbody rb;

    public float runSpeed = 12;
    public float currentSpeed;
    public float addSpeed;
    public float maxAcceleration = 300;
    public float movementScale = 2100;
    public float jumpHeight = 3;
    private Vector3 wishDirection;

    private Transform cameraTransform;
    public float mouseSensitivity = 170f;
    private float xRotation = 0f;

    private Transform groundCheckTransform;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    private bool isGrounded;
    private Vector3 slopeNormal;
    public float sphereRadius = 0.4f;

    private float jumpBufferTime = 0.2f;
    private float jumpBufferCounter = 0;

    void MouseLook() {
        float mouseX = Input.GetAxis( "Mouse X" ) * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis( "Mouse Y" ) * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp( xRotation, -90, 90 );

        cameraTransform.localRotation = Quaternion.Euler( xRotation, 0, 0 );
        transform.Rotate( Vector3.up * mouseX );
    }

    bool CheckGrounded() {
        Collider[] colliders = Physics.OverlapSphere( groundCheckTransform.position, groundDistance, groundMask );
        foreach( var collider in colliders ) {
            slopeNormal = collider.transform.up;
            return true;
        }
        slopeNormal = Vector3.up;
        return false;
    }

    void ApplyMovement() {
        // Calculate forward velocity
        Vector3 forwardVelocity = Vector3.Dot( rb.linearVelocity, transform.forward ) * transform.forward;
        currentSpeed = Vector3.Dot( forwardVelocity, wishDirection );

        float tempAddSpeed = runSpeed - currentSpeed;
        tempAddSpeed = Mathf.Min( maxAcceleration * Time.fixedDeltaTime, tempAddSpeed );
        addSpeed = Mathf.Max( tempAddSpeed, 0 );

        // Apply movement force
        Vector3 movementForce = addSpeed * movementScale * wishDirection;
        rb.AddForce( movementForce * Time.fixedDeltaTime, ForceMode.Acceleration );

        // Prevent sliding on slopes
        if( isGrounded ) {
            rb.linearVelocity = Vector3.ProjectOnPlane( rb.linearVelocity, slopeNormal );
        }
    }

    void HandleJump() {
        // Handle jump based on buffer and grounded state
        if( isGrounded && jumpBufferCounter > 0 ) {
            rb.AddForce( Vector3.up * Mathf.Sqrt( jumpHeight * -2f * Physics.gravity.y ), ForceMode.Impulse );
            jumpBufferCounter = 0;
        }
    }

    void Start() {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // Prevent unwanted rotations

        Cursor.lockState = CursorLockMode.Locked;

        GameObject camera = GameObject.Find( "Main Camera" );
        cameraTransform = camera.transform;

        GameObject groundCheck = GameObject.Find( "GroundCheck" );
        groundCheckTransform = groundCheck.transform;
    }

    void Update() {
        MouseLook();

        isGrounded = CheckGrounded();

        float x = Input.GetAxis( "Horizontal" );
        float z = Input.GetAxis( "Vertical" );
        Vector3 move = transform.right * x + transform.forward * z;

        if( move.magnitude > 1 ) {
            move = move.normalized;
        }

        // Store movement direction for FixedUpdate
        if( isGrounded ) {
            Vector3 projectedMove = Vector3.Cross( Vector3.Cross( slopeNormal, move ).normalized, slopeNormal );
            wishDirection = projectedMove.normalized * move.magnitude;
        } else {
            wishDirection = move * 0.5f; // Reduced control in air
        }

        // Handle jump buffering in Update
        if( Input.GetButtonDown( "Jump" ) ) {
            jumpBufferCounter = jumpBufferTime; // Buffer the jump input
        }

        jumpBufferCounter -= Time.deltaTime;
    }

    void FixedUpdate() {
        // Physics calculations happen here
        ApplyMovement();
        HandleJump();
    }

}
