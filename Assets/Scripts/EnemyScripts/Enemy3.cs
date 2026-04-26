using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy3 : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;
    public GameObject bullet;
    public Transform shootPos;
    public float startDistance;
    public float minShootInterval = 1f;
    public float maxShootInterval = 2f;
    private float timer = 0f;
    private bool canShoot = true;
    void Start()
    {
    }
    void Update()
    {
        if (Vector3.Distance(player.position, transform.position) < startDistance)
        {
            agent.SetDestination(player.position);
            if (canShoot)
            {
                StartCoroutine(Shoot());
            }
        }
    }
    IEnumerator Shoot()
    {
        canShoot = false;
        float end = Random.Range(minShootInterval, maxShootInterval);
        while (timer < end)
        {
            timer += Time.deltaTime;
            if (Vector3.Distance(player.position, transform.position) > startDistance)
            {
                canShoot = true;
                timer = 0;
                yield break;
            }
            else
            {
                yield return null;
            }
        }
        shootPos.LookAt(player);
        Instantiate(bullet, shootPos.position, shootPos.rotation);
        canShoot = true;
        timer = 0;
        yield break;
    }
}
