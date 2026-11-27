using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FakeEnemy : MonoBehaviour
{
    float lifeTime = 60f;
    GameObject player;
    Animator animator;
    public AudioSource footstepSound;
    bool disable = false;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime < 0)
        {
            Destroy(this.gameObject);
        }
        if (!disable)
        {
            Vector3 dirToPlayer = ((player.transform.position + Vector3.up * 1.76f) - transform.position).normalized;
            Vector3 dirToPlayerNoY = new Vector3(dirToPlayer.x, 0, dirToPlayer.z);
            RaycastHit hit;

            if (Physics.Raycast(transform.position, dirToPlayer, out hit, 15f, LayerMask.GetMask("Default", "IgnoreNavMesh"), QueryTriggerInteraction.Ignore)) //Lunge at player
            {
                if (hit.collider.CompareTag("Player"))
                {
                    disable = true;
                    lifeTime = 3;
                    StartCoroutine(LungeAtPlayer(transform.position + dirToPlayerNoY * hit.distance));
                }
            }
        }

    }

    IEnumerator LungeAtPlayer(Vector3 targetPos)
    {
        transform.rotation = Quaternion.LookRotation((targetPos - transform.position).normalized);
        yield return new WaitForSeconds(1);
        animator.SetBool("IsRunning", true); // Play lunge animation if you have one

        animator.speed = 2.0f;
        float speed = 8; // Adjust speed as needed
        float stoppingDistance = 2f; // To prevent jittering at the end
        while (Vector3.Distance(transform.position, targetPos) > stoppingDistance)
        {
            Vector3 dir = new Vector3(targetPos.x-transform.position.x, 0, targetPos.z-transform.position.z);
            transform.rotation = Quaternion.LookRotation((targetPos - transform.position).normalized);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
            yield return null;
        }
        player.GetComponent<PlayerSanity>().PlayerCaught(0.2f, 1f);
        player.GetComponent<PlayerSanity>().ModifySanity(1.5f);
        Destroy(this.gameObject);
    }

    public void PlayFS()
    {
        footstepSound.Play();
    }
}
