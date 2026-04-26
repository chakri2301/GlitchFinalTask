using UnityEngine;

public class LadderScript : MonoBehaviour
{
    public float ladderSpeed;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.attachedRigidbody.useGravity = false;
            other.attachedRigidbody.linearVelocity = other.transform.up * ladderSpeed;
        }
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.attachedRigidbody.useGravity = true;
        }
    }
}
