using UnityEngine;

public class AttachedGunScript : MonoBehaviour
{
    public GunScript gScript;
    public float currAmmo;
    public Animator anim;
    void Start()
    {
        currAmmo = gScript.maxAmmo;
    }
}
