using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;

    private Transform playerTransform;

    private float xRotation = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.Find( "First Person Player CharacterController" );
        playerTransform = player.transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis( "Mouse X" ) * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis( "Mouse Y" ) * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp( xRotation, -90, 90 );

        // seperating the rotation of pitch and yaw helps to prevent gimbal lock
        transform.localRotation = Quaternion.Euler( xRotation, 0, 0 ); // localRotation is used so it is possible to clamp
        playerTransform.Rotate( Vector3.up * mouseX );
    }
}
