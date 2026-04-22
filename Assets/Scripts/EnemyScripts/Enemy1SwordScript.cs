using UnityEngine;

public class Enemy1SwordScript : MonoBehaviour
{
    public float swordDamage;
    void OnTriggerEnter(Collider collider)
    {
        HealthScript hb = collider.GetComponent<HealthScript>();
        if (hb != null)
        {
            hb.TakeDamage(swordDamage);
        }
    }
}
