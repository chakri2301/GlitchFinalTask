using UnityEditor.Playables;
using UnityEngine;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    //Mouse Controls ------------------------
    public Camera cam;// Reference to camera to control it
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
    //Slide
    public float slideForce;
    private bool sliding = false;
    private Rigidbody rb; // To move player
    public Transform bottom;
    //Jump
    public float jumpForce;
    public float secondTimeJumpForce;
    private bool doubledJumped = false;
    public LayerMask Ground;
    //--------------------------
    public bool isGrapple = false;
    //Collectible 
    private int coinsCollected;
    private int starsCollected;
    public Text progressDisplay;
    //utility
    public GameObject[] utility;
    private int utilityIndex = 0;
    //audio
    public AudioSource audioSource;
    public AudioClip slideAudio;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        mouseSensitivity = GameManagerScript.mouseSensitivity;
    }
    void Update()
    {
        LookAround();
        MoveAround();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            SwitchUtility();
        }
    }
    void SwitchUtility()
    {
        utility[utilityIndex].SetActive(false);
        utilityIndex += 1;
        if (utilityIndex >= utility.Length)
        {
            utilityIndex = 0;
        }
        utility[utilityIndex].SetActive(true);
    }
    void Slide()
    {
        audioSource.PlayOneShot(slideAudio);
        sliding = true;
        rb.AddForce(transform.forward * slideForce * Time.deltaTime, ForceMode.Impulse);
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
        float mouseY = Input.GetAxis("Mouse Y");
        float mouseX = Input.GetAxis("Mouse X");
        if (!sliding)
        {
            yRotation += mouseX * mouseSensitivity;
        }
        xRotation -= mouseY * mouseSensitivity;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation = Quaternion.Euler(0f, yRotation, 0f);

    }
    void MoveAround()
    {
        verticalInput = (int)Input.GetAxisRaw("Vertical");
        horizontalInput = (int)Input.GetAxisRaw("Horizontal");
        if (verticalInput == 1 || horizontalInput == 1 || verticalInput != prevVerticalInput || horizontalInput != prevHorizontalInput)
        {
            //Debug.Log("Vertical input changed from " + prevVerticalInput + " to " + verticalInput);
            if (!sliding)
            {
                rb.linearVelocity = (transform.forward * verticalInput + transform.right * horizontalInput).normalized * moveVelocity + transform.up * rb.linearVelocity.y;
                prevHorizontalInput = horizontalInput;
                prevVerticalInput = verticalInput;
            }
            else if (sliding)
            {
                if (verticalInput > 0)
                {
                    Slide();
                }
                else
                {
                    sliding = false;
                    cam.fieldOfView = 60f;
                }
            }
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                sliding = true;
                cam.fieldOfView = 80f;
            }
        }
    }
    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Coin"))
        {
            UpdateDisplay(1);
        }
        else if (collider.CompareTag("Star"))
        {
            UpdateDisplay(0);
        }
    }
    void UpdateDisplay(int obj)
    {
        if (obj == 1)
        {
            coinsCollected++;
        }
        else if (obj == 0)
        {
            starsCollected++;
        }
        progressDisplay.text = "Coins:" + coinsCollected + "\nStars:" + starsCollected;
        GameManagerScript.Instance.coinsCollected = coinsCollected;
        GameManagerScript.Instance.starsCollcted = starsCollected;
    }
}
