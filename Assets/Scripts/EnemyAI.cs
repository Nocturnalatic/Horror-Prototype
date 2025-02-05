using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class EnemyAI : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    [Header("Audio Files")]
    [SerializeField]
    List<AudioSource> footstepSounds;
    List<AudioSource> currentFootsteps;

    [SerializeField]
    TextMeshProUGUI debugText;
    NavMeshAgent agent;
    struct InvestigateTarget
    {
        public Vector3 position;
        public int priority;

        public void Set(Vector3 pos, int pri) { position = pos; priority = pri; }
        public void Set(SoundArea area) { position = area.transform.position; priority = area.priority; }
    }
    InvestigateTarget currentInvestigateTarget = new();
    Vector3 targetPosition, dir;
    float FSMTimer = 15; //Use this for idle
    bool canHear = false; //Use to check if the enemy can hear
    public GameObject fakeEnemyPrefab;
    FSM_STATE state = FSM_STATE.IDLE;

    public enum FSM_STATE
    {
        IDLE, //Not Moving
        MOVE, //Patrolling
        INVESTIGATE, //Moving to position
        CHASE, //Player Spotted
    }

    public void SetTargetPosition(Vector3 pos)
    {
        targetPosition = pos;
    }

    public void SetFSM(FSM_STATE targetState, float timer)
    {
        state = targetState;
        FSMTimer = timer;
    }

    private void Start()
    {
        currentFootsteps = new(footstepSounds);
        agent = GetComponent<NavMeshAgent>();
        HallucinationManager.instance.LoadEnemy(this);
    }

    public void PlayFootstep()
    {
        footstepSounds[0].Play();
        //if (currentFootsteps.Count == 0)
        //{
        //    currentFootsteps = new(footstepSounds);
        //}
        //print(currentFootsteps[0].name);
        //currentFootsteps[0].Play();
        //currentFootsteps.RemoveAt(0);
    }

    public void MoveTo(Vector3 pos)
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(pos, out hit, 5, 1))
        {
            targetPosition = hit.position;
            agent.SetDestination(targetPosition);
        }
        else
        {
            Debug.LogError("Error: Unable to SetDestination");
        }
    }

    public void Patrol()
    {
        state = FSM_STATE.MOVE;
        agent.speed = 3.5f;

        Vector3 randomDirection;
        NavMeshHit hit;

        // Try finding a valid position
        do
        {
            randomDirection = Random.insideUnitSphere * 80; //max 50m
            randomDirection.y = 0;
            randomDirection += transform.position;
        } while (randomDirection.magnitude <= 2); // Keep looping until the magnitude is larger than 2

        // Sample the position from the NavMesh
        if (NavMesh.SamplePosition(randomDirection, out hit, 5, 1))  // 5m Error Margin
        {
            targetPosition = hit.position; // Adjust Y in the NavMesh sample if needed
            agent.SetDestination(targetPosition);
        }
        else
        {
            // If no valid position found, you can either retry or do something else
            Patrol();
            return;
        }
    }


    private void Update()
    {
        UpdateFSM();
    }

    private void UpdateFSM()
    {
        animator.speed = 1f;
        //debugText.text = state.ToString();
        animator.SetBool("IsIdling", false);
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
        if (FSMTimer > 0)
        {
            animator.SetBool("IsIdling", true);
            FSMTimer -= Time.deltaTime;
        }
        else
        {
            switch (state) //Change between states
            {
                case FSM_STATE.IDLE:
                    {
                        canHear = true; 
                        Patrol();
                        break;
                    }
                case FSM_STATE.MOVE: //Keep checking if enemy is moving
                    {
                        agent.speed = 2.5f;
                        animator.SetBool("IsWalking", true);
                        animator.speed = 1.5f;
                        if (!agent.pathPending && !agent.hasPath) //Enemy finish moving
                        {
                            currentInvestigateTarget.Set(Vector3.zero, 0);
                            FSMTimer = Random.Range(2.0f, 4.0f);
                            state = FSM_STATE.IDLE;

                        }
                        break;
                    }
                case FSM_STATE.INVESTIGATE:
                    {
                        agent.speed = 5.0f;
                        animator.speed = 3f;
                        animator.SetBool("IsWalking", true);
                        if (!agent.pathPending && !agent.hasPath) //Enemy finish moving
                        {
                            currentInvestigateTarget.Set(Vector3.zero, 0);
                            FSMTimer = Random.Range(1.0f, 2.0f);
                            state = FSM_STATE.IDLE;
                        }
                        break;
                    }
                case FSM_STATE.CHASE:
                    {
                        animator.speed = 1.8f;
                        animator.SetBool("IsRunning", true);
                        MoveTo(targetPosition);
                        agent.speed = 14f;
                        if (!agent.pathPending && !agent.hasPath) //Reached last seen position
                        {
                            currentInvestigateTarget.Set(Vector3.zero, 0);
                            state = FSM_STATE.IDLE;
                            FSMTimer = Random.Range(3.0f, 5.0f);
                        }
                        break;
                    }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && state == FSM_STATE.CHASE) //Caught Player
        {
            Vector3 respawnPosition;
            NavMeshHit hit;
            bool validPosition = false;
            int retryCount = 10;
            // Try finding a valid position
            do
            {
                Vector3 dirAwayFromPlayer = (Vector3.zero - other.transform.position).normalized;
                dirAwayFromPlayer.y = 0f;
                respawnPosition = dirAwayFromPlayer * 40;
                if (NavMesh.SamplePosition(respawnPosition, out hit, 20, 1))
                {
                    targetPosition = hit.position; // Adjust Y in the NavMesh sample if needed
                    agent.ResetPath();
                    agent.Warp(targetPosition); //Respawn Enemy
                    validPosition = true;
                }
                retryCount--;
            } while (!validPosition && retryCount > 0);
            if (!validPosition)
            {
                Debug.LogWarning("Warning, unable to respawn enemy furthest from player, reverting to fallback.");
                targetPosition = new Vector3(-33.3899994f, 1.29999995f, -45.3600006f);
                agent.ResetPath();
                agent.Warp(targetPosition);
            }
            canHear = false;
            FSMTimer = 30; //Give player 30 seconds of downtime.
            state = FSM_STATE.IDLE;
            other.GetComponent<PlayerSanity>().ModifySanity(-15);
            other.GetComponent<PlayerSanity>().PlayerCaught(2, 5);
        }

        if (other.CompareTag("Sound") && canHear)
        {
            SoundArea soundArea = other.transform.GetComponent<SoundArea>();
            if (state == FSM_STATE.CHASE) //If enemy is already chasing player, guarantee to hear
            {
                currentInvestigateTarget.Set(soundArea);
                state = FSM_STATE.CHASE;
                MoveTo(currentInvestigateTarget.position);
                return;
            }
            float distanceFromSound = (transform.position - soundArea.transform.position).magnitude;
            float normalizedDistance = Mathf.InverseLerp(soundArea.radius * 0.90f, soundArea.radius * 0.20f, distanceFromSound);
            float hearingChanceProbability = Mathf.Clamp01(normalizedDistance);
            float rng = Random.Range(0, 1f);
            //Compare Range, Enemy is more likely to hear the nearer it is
            if (rng <= hearingChanceProbability) //Enemy hears the sound, proceed
            {
                if (currentInvestigateTarget.priority == 0) //Enemy not investigating disturbance
                {
                    currentInvestigateTarget.Set(soundArea);
                    MoveTo(currentInvestigateTarget.position);
                    SetFSM(FSM_STATE.INVESTIGATE, 0);
                    agent.speed = 6.0f;
                    return;
                }
                else //Enemy already investigating something, priority plays a part now
                {
                    if (soundArea.priority >= currentInvestigateTarget.priority) //This sound has more attention
                    {
                        currentInvestigateTarget.Set(soundArea);
                        MoveTo(currentInvestigateTarget.position);
                        SetFSM(FSM_STATE.INVESTIGATE, 0);
                        agent.speed = 6.0f;
                    }
                    else //Ignore this sound as it is softer
                    {
                        return;
                    }
                }
            }
            else //Enemy thought it was the wind
            {
                print("Enemy didn't hear you");
                return;
            }
        }
    }

    public void SpawnHallucination()
    {
        print("Fake Enemy Event");
        Vector3 randomDirection;
        NavMeshHit hit;

        // Try finding a valid position
        do
        {
            randomDirection = Random.insideUnitSphere * 70; //max 50m
            randomDirection.y = 0;
        } while (randomDirection.magnitude <= 10); // Keep looping until the magnitude is larger than 2

        // Sample the position from the NavMesh
        if (NavMesh.SamplePosition(randomDirection, out hit, 20, NavMesh.AllAreas))  // 5m Error Margin
        {
            Instantiate(fakeEnemyPrefab, hit.position, Quaternion.identity);   
        }
        else
        {
            print("Warning, cannot spawn hallucination");
        }
    }
}
