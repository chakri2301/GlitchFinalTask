using UnityEngine;

public class Enemy1SwordScript : MonoBehaviour
{
    public float swordDamage;
    //audio
    public AudioSource audioSource;
    void OnTriggerEnter(Collider collider)
    {
        HealthScript hb = collider.GetComponent<HealthScript>();
        if (hb != null)
        {
            audioSource.Play();
            hb.TakeDamage(swordDamage);
        }
    }
}
