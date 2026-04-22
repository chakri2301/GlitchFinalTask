using UnityEngine;
using UnityEngine.UI;

public class GunController : MonoBehaviour
{
    private GunScript gun;
    public Transform cam;
    public AttachedGunScript[] gunArray;
    public Text ammoDisplay;
    private int currIdx = 0;
    private bool canShoot = true;
    private bool recoiling = false;
    void Start()
    {
        gun = gunArray[currIdx].gScript;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1") || (Input.GetButton("Fire1") && gun.isAutomatic))
        {
            if (canShoot && gunArray[currIdx].currAmmo > 0)
            {
                Shoot();
                canShoot = false;
                Invoke(nameof(ReloadComplete), gun.recoilDelay);
            }
            else if (gunArray[currIdx].currAmmo <= 0)
            {
                ChangeAmmo(gun.maxAmmo);
            }
        }
        // if (Input.GetKeyDown(KeyCode.Alpha1))
        // {

        // }
    }
    void ReloadComplete()
    {
        canShoot = true;
    }
    void Shoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, gun.range))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return;
            }
            Rigidbody rb2 = hit.collider.GetComponent<Rigidbody>();
            if (rb2 != null)
            {
                ChangeAmmo(-1);
                rb2.AddForceAtPosition(cam.forward * gun.damage, hit.point, ForceMode.Impulse);
            }
            HealthScript hb = hit.collider.GetComponent<HealthScript>();
            if (hb != null)
            {
                ChangeAmmo(-1);
                hb.TakeDamage(gun.damage);
            }
        }
    }
    void SwitchGun(int index)
    {
        if (index > gunArray.Length)
        {
            Debug.Log("Invalid Gun Index");
            return;
        }
        currIdx = index;
        gun = gunArray[currIdx].gScript;
    }
    void ChangeAmmo(int diff)
    {
        gunArray[currIdx].currAmmo += diff;
        ammoDisplay.text = gunArray[currIdx].currAmmo.ToString();
    }
}
