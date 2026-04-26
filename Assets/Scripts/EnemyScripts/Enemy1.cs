using UnityEngine;
using UnityEngine.AI;

public class Enemy1 : MonoBehaviour
{
    public NavMeshAgent agent;
    public Animator swordAnim;
    public Transform player;
    public float startDistance;

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(player.position, transform.position) < startDistance)
        {
            agent.SetDestination(player.position);
            transform.LookAt(player.position);
            if (swordAnim.GetBool("shouldSwing") == false && Vector3.Distance(player.position, transform.position) < agent.stoppingDistance)
            {
                swordAnim.SetBool("shouldSwing", true);
            }
            else if (swordAnim.GetBool("shouldSwing") == true && Vector3.Distance(player.position, transform.position) >= agent.stoppingDistance)
            {
                swordAnim.SetBool("shouldSwing", false);
            }
        }
    }
}
