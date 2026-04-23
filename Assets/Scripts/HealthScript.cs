using UnityEngine;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    private float currHealth;
    public float maxHealth;
    public Slider healthBar;
    public Transform respawn;
    void Start()
    {
        currHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        if (damage > currHealth)
        {
            Die();
        }
        else
        {
            currHealth -= damage;
            healthBar.value = currHealth / maxHealth;
        }
    }
    public void Die()
    {
        if (respawn != null)
        {
            currHealth = maxHealth;
            transform.position = respawn.position;
        }
        else
        {
            Destroy(gameObject);
        }

    }
}
