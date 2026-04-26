using UnityEngine;

public class BulletScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody rb;
    public float damage;
    public float speed;
    public float aliveTime;
    void Start()
    {
        rb.linearVelocity = transform.forward * speed;
        Invoke(nameof(Die), aliveTime);
    }
    void Die()
    {
        Destroy(gameObject);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealthScript hb = other.GetComponent<HealthScript>();
            hb.TakeDamage(damage);
            Die();
        }
    }
}
