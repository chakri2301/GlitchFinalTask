using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

[CreateAssetMenu(fileName = "GunScript", menuName = "Scriptable Objects/GunScript")]
public class GunScript : ScriptableObject
{
    public float damage;
    public float range;
    public float reloadDelay;
    public float recoilDelay;
    public int maxAmmo;
    public bool isAutomatic;
    public AudioClip shootAudio;
}
