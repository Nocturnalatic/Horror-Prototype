using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField]
    EnemyAI aiHandler;
    Collider currentTarget = null;
    float checkFrequency = 0f;
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 direction = other.transform.position + Vector3.up - transform.position;
            if (Physics.Raycast(transform.position, direction, out RaycastHit hit))
            {
                if (other.gameObject == hit.collider.gameObject) // Player Spotted;
                {
                    if (checkFrequency <= 0f)
                    {
                        PlayerControls player = other.gameObject.GetComponent<PlayerControls>();
                        float rng = Random.Range(0, 1f);
                        float chanceToBeSpotted = 0f; ;
                        switch (player.currentStance)
                        {
                            case PlayerControls.STANCE.IDLE:
                                {
                                    chanceToBeSpotted = 0.1f;
                                    break;
                                }
                            case PlayerControls.STANCE.SNEAK:
                                {
                                    chanceToBeSpotted = 0.25f;
                                    break;
                                }
                            case PlayerControls.STANCE.WALK:
                                {
                                    chanceToBeSpotted = 0.5f;
                                    break;
                                }
                            case PlayerControls.STANCE.SPRINT:
                                {
                                    chanceToBeSpotted = 0.9f;
                                    break;
                                }
                        }
                        if (rng <= chanceToBeSpotted || currentTarget != null) //Actually spot the player
                        {
                            currentTarget = hit.collider;
                            aiHandler.SetTargetPosition(currentTarget.transform.position);
                            aiHandler.SetFSM(EnemyAI.FSM_STATE.CHASE, 0);
                        }
                        else
                        {
                            print("Enemy didn't see you");
                            checkFrequency = 0.25f;
                        }
                    }
                    else
                    {
                        checkFrequency -= Time.deltaTime;
                    }
                }
                else
                {
                    currentTarget = null;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (currentTarget != null)
        {
            if (other.gameObject == currentTarget.gameObject)
            {
                print("Player Left Vision Range");
                currentTarget = null;
            }
        }
    }

    private void Update()
    {
        if (currentTarget)
        {
            aiHandler.SetTargetPosition(currentTarget.transform.position);
            Vector3 direction = currentTarget.transform.position + Vector3.up - transform.position;
            if (Physics.Raycast(transform.position, direction, out RaycastHit hit))
            {
                if (currentTarget.gameObject == hit.collider.gameObject)
                {
                    currentTarget = hit.collider;
                    aiHandler.SetTargetPosition(currentTarget.transform.position);
                    aiHandler.SetFSM(EnemyAI.FSM_STATE.CHASE, 0);
                }
                else
                {
                    print("Player Broke LOS");
                    currentTarget = null;
                }
            }
        }
    }
}
