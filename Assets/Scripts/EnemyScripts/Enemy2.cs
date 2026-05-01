using System.Collections;

using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

public class Enemy2 : MonoBehaviour
{
    //refernces
    public NavMeshAgent agent;
    public Transform player;
    public HealthScript hbPlayer;
    public float maxTimer;
    //Color blink on near
    private bool blinking = false;
    public Material enemyMat;
    public Color normalColor;
    public Color blinkColor;
    private bool isNormalColor = true;
    public float blinkInterval;
    //imp Variables
    public float startDistance;
    //Audio
    public AudioClip explotionAudio;
    public AudioSource audioSource;
    void Start()
    {
        enemyMat.color = normalColor;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(player.position, transform.position) < startDistance)
        {
            if (blinking)
            {
                return;
            }
            if (Vector3.Distance(transform.position, player.position) > agent.stoppingDistance)
            {
                transform.LookAt(player.position);
                agent.SetDestination(player.position);
            }
            else
            {
                blinking = true;
                StartCoroutine(StartBlink());
            }
        }
    }
    IEnumerator StartBlink()
    {
        float timer = 0f;
        float blinkTimer = 0f;
        while (timer < maxTimer)
        {
            if (Vector3.Distance(transform.position, player.position) <= agent.stoppingDistance)
            {
                timer += Time.deltaTime;
                blinkTimer += Time.deltaTime;
                if (blinkTimer >= blinkInterval)
                {
                    enemyMat.color = (isNormalColor) ? blinkColor : normalColor;
                    isNormalColor = !isNormalColor;
                    blinkTimer = 0f;
                }
                yield return null;
            }
            else
            {
                enemyMat.color = normalColor;
                blinking = false;
                yield break;
            }
        }
        audioSource.PlayOneShot(explotionAudio);
        hbPlayer.TakeDamage(40);
        enemyMat.color = normalColor;
        Destroy(gameObject);
        yield break;
    }
}
