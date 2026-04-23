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
        if (Physics.Raycast(cam.position, cam.forward, out hit, maxRange, ~playerMask))
        {
            grapplePoint = hit.point;
            pm.isGrapple = true;
            lr.enabled = true;
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = grapplePoint;
            joint.spring = stiffness;
        }
    }
    void StopGrapple()
    {
        pm.isGrapple = false;
        lr.enabled = false;
        joint.spring = 0f;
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
