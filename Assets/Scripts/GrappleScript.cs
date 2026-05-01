using UnityEngine;

public class GrappleScript : MonoBehaviour
{
    public SpringJoint spring;
    public float stiffness;
    public Transform gunTip;
    public SpringJoint joint;
    private Vector3 grapplePoint;
    public float maxRange;
    public PlayerScript pm;
    public Transform cam;
    public LineRenderer lr;
    public LayerMask playerMask;
    //audio
    public AudioClip grappleAudio;
    public AudioSource audioSource;
    void Start()
    {
        lr.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire2"))
        {


            StartGrapple();

        }
        if (Input.GetButtonUp("Fire2"))
        {
            StopGrapple();
        }
    }
    void StartGrapple()
    {
        RaycastHit hit;

        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, maxRange))
        {
            print("came here ");
            audioSource.PlayOneShot(grappleAudio);
            pm.isGrapple = true;
            lr.enabled = true;
            grapplePoint = hit.point;
            joint.connectedAnchor = grapplePoint;
            joint.autoConfigureConnectedAnchor = false;
            joint.spring = stiffness;
        }
    }
    void StopGrapple()
    {
        lr.enabled = false;
        joint.spring = 0f;
        pm.isGrapple = false;
    }

    void OnDisable()
    {
        StopGrapple();
    }
    void LateUpdate()
    {
        if (pm.isGrapple)
        {
            lr.SetPosition(0, gunTip.position);
            lr.SetPosition(1, grapplePoint);
        }
    }
}
