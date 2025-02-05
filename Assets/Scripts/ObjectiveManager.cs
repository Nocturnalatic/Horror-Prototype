using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class ObjectiveManager : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject Enemy;
    public GameObject gameOverScreen;
    public GameObject winScreen;

    public enum END_GAME_STATE
    {
        GAME_OVER,
        WIN,
    }

    public List<GameObject> exitDoorsReference;
    float RevealDoorDelay = 240f; //First door reveals after 5 minutes;
    float doorTimer = 30f; //Delay between doors opening and closing and choosing of doors;

    List<GameObject> exitDoors;
    GameObject chosenDoor = null;
    int doorsEnabled = 0; //This must match the number of doors to start opening the doors;
    public static ObjectiveManager instance;

    // Start is called before the first frame update
    void Start()
    {
        exitDoors = new(exitDoorsReference);
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        if (doorsEnabled < exitDoorsReference.Count) //Doors not revealed yet
        {
            if (RevealDoorDelay > 0)
            {
                RevealDoorDelay -= Time.deltaTime;
            }
            else
            {
                doorsEnabled++;
                print("Revealing Door");
                List<GameObject> doorsNotRevealed = new(exitDoors.Where(x => !x.activeInHierarchy));
                GameObject doorToBeEnabled = doorsNotRevealed[Random.Range(0, doorsNotRevealed.Count)];
                doorToBeEnabled.SetActive(true);
                exitDoors = new(exitDoorsReference);
                RevealDoorDelay = 60;
            }
        }
        else //All doors revealed, now open a random door
        {
            if (doorTimer > 0)
            {
                doorTimer -= Time.deltaTime;
            }
            else
            {
                if (chosenDoor == null) //No Doors are opened
                {
                    print("Opening Door");
                    chosenDoor = exitDoors[Random.Range(0, exitDoors.Count)];
                    chosenDoor.GetComponentInChildren<ExitDoor>().OpenDoor();
                    doorTimer = 30f; //Open for this duration
                }
                else //Close the door
                {
                    print("Closing Door");
                    chosenDoor.GetComponentInChildren<ExitDoor>().CloseDoor();
                    doorTimer = 60f; //Time before the next door opens
                    chosenDoor = null;
                }
            }
        }
    }

    public void StartGame()
    {
        LightManager.instance.TriggerPopLightEvent(LightManager.LIGHT_SELECTOR.ALL, Vector3.zero);
        Enemy.SetActive(true);
    }

    public void TriggerEndGame(END_GAME_STATE state)
    {
        switch (state)
        {
            case END_GAME_STATE.GAME_OVER:
                {
                    StartCoroutine(GameOver());
                    break;
                }
            case END_GAME_STATE.WIN:
                {
                    StartCoroutine(WinScreen());
                    break;
                }
        }
    }

    public IEnumerator GameOver()
    {
        gameOverScreen.SetActive(true);
        yield return new WaitForSeconds(3);
        Application.Quit();
    }

    public IEnumerator WinScreen()
    {
        winScreen.SetActive(true);
        yield return new WaitForSeconds(3);
        Application.Quit();
    }
}
