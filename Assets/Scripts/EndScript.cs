using Unity.VisualScripting;
using UnityEngine;

public class EndScript : MonoBehaviour
{
    void OnTriggerEnter(Collider collider)
    {
        HealthScript hb = collider.GetComponent<HealthScript>();
        if (hb != null)
        {
            hb.Die();
        }
        else
        {
            Destroy(collider.gameObject);
        }
    }
}
