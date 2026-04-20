using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    //Mouse Controls ------------------------
    public Transform cam;// Reference to camera to control it
    public float mouseSensitivity;
    private float xRotation = 0f;
    private float yRotation = 0f;
    //----------------------------
    //KeyBoard Controls--------------
    private int verticalInput;
    private int horizontalInput;
    public float moveVelocity;
    private int prevVerticalInput;
    private int prevHorizontalInput;
    private Rigidbody rb; // To move player
    public Transform bottom;
    //Jump
    public float jumpForce;
    public float secondTimeJumpForce;
    private bool doubledJumped = false;
    public LayerMask Ground;
    //--------------------------

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        LookAround();
        MoveAround();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }
    void Jump()
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            doubledJumped = false;
        }
        else if (doubledJumped == false)
        {
            rb.AddForce(Vector3.up * secondTimeJumpForce, ForceMode.Impulse);
            doubledJumped = true;
        }
    }
    bool IsGrounded()
    {
        return Physics.CheckSphere(bottom.position, 0.5f, Ground);
    }
    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        xRotation -= mouseY * mouseSensitivity;
        yRotation += mouseX * mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
    }
    void MoveAround()
    {
        verticalInput = (int)Input.GetAxisRaw("Vertical");
        horizontalInput = (int)Input.GetAxisRaw("Horizontal");
        if (verticalInput == 1 || horizontalInput == 1 || verticalInput != prevVerticalInput || horizontalInput != prevHorizontalInput)
        {
            //Debug.Log("Vertical input changed from " + prevVerticalInput + " to " + verticalInput);
            rb.linearVelocity = (transform.forward * verticalInput + transform.right * horizontalInput).normalized * moveVelocity + transform.up * rb.linearVelocity.y;
            prevHorizontalInput = horizontalInput;
            prevVerticalInput = verticalInput;
        }
    }
}
