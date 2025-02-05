using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ExitDoor : MonoBehaviour
{
    public bool exitEnabled = false; //To prevent accidental wins when the door is closed.
    public Volume volume; //Effects near the door
    public Animator doorAnimator;

    public void OpenDoor()
    {
        doorAnimator.SetTrigger("OpenDoor");
        volume.enabled = true;
        exitEnabled = true;
    }

    public void CloseDoor()
    {
        doorAnimator.SetTrigger("CloseDoor");
        volume.enabled = false;
        exitEnabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && exitEnabled)
        {
            ObjectiveManager.instance.TriggerEndGame(ObjectiveManager.END_GAME_STATE.WIN);
            print("You've Escaped. But will you be back here again?");
        }
    }
}
