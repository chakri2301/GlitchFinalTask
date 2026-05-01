using UnityEngine;
using UnityEngine.UI;

public class GunController : MonoBehaviour
{
    private GunScript gun;
    public Transform cam;
    public AttachedGunScript[] gunArray;
    public Text ammoDisplay;
    private int currIdx = 0;
    public LayerMask ignoreGun;
    private bool canShoot = true;
    //Audio
    public AudioSource audioSource;
    public AudioClip reloadAudio;
    void Start()
    {
        gun = gunArray[currIdx].gScript;
        ammoDisplay.text = gunArray[currIdx].currAmmo.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") || (Input.GetButton("Fire1") && gun.isAutomatic))
        {
            if (canShoot)
            {
                if (gunArray[currIdx].currAmmo > 0)
                {
                    Shoot();
                    canShoot = false;
                    Invoke(nameof(RecoilComplete), gun.recoilDelay);
                }
                else if (gunArray[currIdx].currAmmo <= 0)
                {
                    canShoot = false;
                    gunArray[currIdx].anim.SetTrigger("Reload");
                    audioSource.PlayOneShot(reloadAudio);
                    Invoke(nameof(ReloadComplete), gun.reloadDelay);
                }
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchGun(0);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchGun(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SwitchGun(2);
        }
    }
    void RecoilComplete()
    {
        canShoot = true;
    }
    void ReloadComplete()
    {
        canShoot = true;
        ChangeAmmo(gun.maxAmmo);
    }
    void Shoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, gun.range, ~ignoreGun))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return;
            }
            Rigidbody rb2 = hit.collider.GetComponent<Rigidbody>();
            if (rb2 != null)
            {
                ChangeAmmo(-1);
                gunArray[currIdx].anim.SetTrigger("Recoil");
                audioSource.PlayOneShot(gun.shootAudio);
                rb2.AddForceAtPosition(cam.forward * gun.damage, hit.point, ForceMode.Impulse);
            }
            else
            {
                HealthScript hb = hit.collider.GetComponent<HealthScript>();
                if (hb != null)
                {
                    ChangeAmmo(-1);
                    gunArray[currIdx].anim.SetTrigger("Recoil");
                    audioSource.PlayOneShot(gun.shootAudio);
                    hb.TakeDamage(gun.damage);
                }
            }
        }
    }
    void SwitchGun(int index)
    {
        if (!canShoot) return;
        if (index > gunArray.Length)
        {
            Debug.Log("Invalid Gun Index");
            return;
        }
        gunArray[currIdx].gameObject.SetActive(false);
        currIdx = index;
        gunArray[currIdx].gameObject.SetActive(true);
        gun = gunArray[currIdx].gScript;
    }
    void ChangeAmmo(int diff)
    {
        gunArray[currIdx].currAmmo += diff;
        if (gunArray[currIdx].currAmmo == 0)
        {
            ammoDisplay.text = "Click to reload";
        }
        ammoDisplay.text = gunArray[currIdx].currAmmo.ToString();
    }
}
