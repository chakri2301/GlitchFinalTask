using UnityEngine;

public class AirGun : MonoBehaviour
{
    public Rigidbody rb;
    public float AirForce;
    public float airDelay = 2f;
    private bool canShoot = true;
    //audio
    public AudioClip airAudio;
    public AudioSource audioSource;
    void Update()
    {
        if (Input.GetButtonDown("Fire2") && canShoot)
        {
            Shoot();
        }
    }
    void Shoot()
    {
        audioSource.PlayOneShot(airAudio);
        canShoot = false;
        Invoke(nameof(ResetDelay), airDelay);
        rb.AddForce(-Camera.main.transform.forward * AirForce, ForceMode.Impulse);
    }
    void ResetDelay()
    {
        canShoot = true;
    }
}
