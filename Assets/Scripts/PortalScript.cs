using UnityEngine;

public class PortalScript : MonoBehaviour
{
    public int nextIndex = 0;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManagerScript.Instance.StartLevel(nextIndex);
        }
    }
}
