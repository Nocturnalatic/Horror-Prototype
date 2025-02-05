using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class HallucinationManager : MonoBehaviour
{
    public static HallucinationManager instance;
    public GameObject fakeFootstep;
    public GameObject fakeWallPrefab;
    public GameObject liquidLeakPrefab;
    public AudioSource playerPanting;

    PlayerSanity playerRef;
    EnemyAI enemyRef;

    public enum HALLUCINATION_TYPE
    {
        NONE = 0,
        LIGHTS_POP,
        SPAWN_FAKE_ENEMY,
        FAKE_FOOTSTEPS,
        FAKE_FOOTSTEPS_STRONG,
        WHISPERS,
        DISTANT_SCREAMS,
        LIQUID_LEAK,
        BLACKOUT,
        FAKE_WALL,
        PLAYER_SCREAM,
        PLAYER_PANT,
        TOTAL
    }

    public enum HALLUCINATION_SEVERITY
    {
        MILD,
        MODERATE,
        SEVERE,
        CRITICAL
    }

    public List<GameObject> screamPrefabs;
    public List<GameObject> whisperPrefabs;
    public List<GameObject> playerScreams;

    List<HALLUCINATION_TYPE> mildHallucinations;
    List<HALLUCINATION_TYPE> modHallucinations;
    List<HALLUCINATION_TYPE> sevHallucinations;
    List<HALLUCINATION_TYPE> criticalHallucinations;
    bool isHallucinationActive = false;

    public void LoadPlayer(PlayerSanity reference)
    {
        playerRef = reference;
    }

    public void LoadEnemy(EnemyAI enemy)
    {
        enemyRef = enemy;
    }
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        mildHallucinations = new List<HALLUCINATION_TYPE>() { HALLUCINATION_TYPE.WHISPERS, HALLUCINATION_TYPE.LIGHTS_POP, HALLUCINATION_TYPE.FAKE_FOOTSTEPS };
        modHallucinations = new List<HALLUCINATION_TYPE>() { HALLUCINATION_TYPE.SPAWN_FAKE_ENEMY, HALLUCINATION_TYPE.FAKE_FOOTSTEPS_STRONG, HALLUCINATION_TYPE.DISTANT_SCREAMS};
        sevHallucinations = new List<HALLUCINATION_TYPE>() { HALLUCINATION_TYPE.FAKE_WALL, HALLUCINATION_TYPE.PLAYER_SCREAM, HALLUCINATION_TYPE.LIQUID_LEAK, HALLUCINATION_TYPE.PLAYER_PANT };
        criticalHallucinations = new List<HALLUCINATION_TYPE>() { HALLUCINATION_TYPE.BLACKOUT};
    }

    public IEnumerator StartHallucinations()
    {
        if (!isHallucinationActive)
        {
            HALLUCINATION_SEVERITY severity = HALLUCINATION_SEVERITY.MILD;
            severity = playerRef.currentSanity > 50f ? HALLUCINATION_SEVERITY.MILD :
                       playerRef.currentSanity > 25f ? HALLUCINATION_SEVERITY.MODERATE :
                       playerRef.currentSanity > 10f ? HALLUCINATION_SEVERITY.SEVERE :
                       HALLUCINATION_SEVERITY.CRITICAL;
            isHallucinationActive = true;
            HALLUCINATION_TYPE selectedHallucination = HALLUCINATION_TYPE.NONE;

            Dictionary<HALLUCINATION_SEVERITY, List<HALLUCINATION_TYPE>> severityMap = new()
            {
                { HALLUCINATION_SEVERITY.MILD, mildHallucinations },
                { HALLUCINATION_SEVERITY.MODERATE, modHallucinations },
                { HALLUCINATION_SEVERITY.SEVERE, sevHallucinations },
                { HALLUCINATION_SEVERITY.CRITICAL, criticalHallucinations }
            };

            List<HALLUCINATION_TYPE> tobeChosen = new();

            // Accumulate all relevant hallucinations up to the current severity
            foreach (var entry in severityMap)
            {
                tobeChosen.AddRange(entry.Value);
                if (entry.Key == severity) break; // Stop at the current severity
            }
            selectedHallucination = tobeChosen[Random.Range(0, tobeChosen.Count)];

            switch (selectedHallucination)
            {
                case HALLUCINATION_TYPE.LIGHTS_POP:
                    {
                        print("Light Pop Event");
                        int rng = Random.Range(0, 2);
                        if (rng == 1)
                        {
                            LightManager.instance.TriggerPopLightEvent(LightManager.LIGHT_SELECTOR.NEAREST, playerRef.transform.position);
                        }
                        else
                        {
                            LightManager.instance.TriggerPopLightEvent(LightManager.LIGHT_SELECTOR.RANDOM, Vector3.zero);
                        }
                        break;
                    }
                case HALLUCINATION_TYPE.WHISPERS:
                    {
                        print("Whispers Event");
                        Vector3 spawnPos = Random.insideUnitSphere * 20;
                        spawnPos.y = playerRef.transform.position.y + 1.76f;
                        AudioSource whisper = Instantiate(whisperPrefabs[Random.Range(0, whisperPrefabs.Count)]).GetComponent<AudioSource>();
                        whisper.pitch = Random.Range(0.8f, 1.2f);
                        whisper.transform.position = playerRef.transform.position + spawnPos;
                        whisper.Play();
                        Destroy(whisper.gameObject, whisper.clip.length + 1f);
                        break;
                    }
                case HALLUCINATION_TYPE.FAKE_FOOTSTEPS:
                    {
                        print("Fake Footsteps Event");
                        int count = Random.Range(10, 20);
                        float initialDistance = 30f;
                        for (int i = 0; i < count; i++)
                        {
                            float distanceBehindPlayer = initialDistance / ((i + 1) * 0.80f);
                            GameObject footstepFX = Instantiate(fakeFootstep, playerRef.transform.position - (playerRef.transform.forward * distanceBehindPlayer), Quaternion.identity, null);
                            footstepFX.GetComponent<AudioSource>().Play();
                            Destroy(footstepFX, footstepFX.GetComponent<AudioSource>().clip.length + 1f);
                            yield return new WaitForSeconds(0.6f);
                        }
                        break;
                    }
                case HALLUCINATION_TYPE.FAKE_FOOTSTEPS_STRONG:
                    {
                        print("Fake Footsteps Strong Event");
                        int count = Random.Range(10, 20);
                        float initialDistance = 15f;
                        for (int i = 0; i < count; i++)
                        {
                            float distanceBehindPlayer = initialDistance / (i + 1);
                            GameObject footstepFX = Instantiate(fakeFootstep, playerRef.transform.position - (playerRef.transform.forward * distanceBehindPlayer), Quaternion.identity, null);
                            footstepFX.GetComponent<AudioSource>().Play();
                            Destroy(footstepFX, footstepFX.GetComponent<AudioSource>().clip.length + 1f);
                            yield return new WaitForSeconds(0.25f);
                        }
                        break;
                    }
                case HALLUCINATION_TYPE.SPAWN_FAKE_ENEMY:
                    {
                        print("Fake Enemy Event");
                        enemyRef.SpawnHallucination();
                        break;
                    }
                case HALLUCINATION_TYPE.DISTANT_SCREAMS:
                    {
                        print("Scream Event");
                        Vector3 spawnPos = Random.insideUnitSphere * 20;
                        spawnPos.y = playerRef.transform.position.y + 1.76f;
                        AudioSource scream = Instantiate(screamPrefabs[Random.Range(0, screamPrefabs.Count)]).GetComponent<AudioSource>();
                        scream.pitch = Random.Range(0.7f, 0.9f);
                        scream.volume = Random.Range(0.8f, 1f);
                        scream.transform.position = playerRef.transform.position + spawnPos;
                        scream.Play();
                        Destroy(scream.gameObject, scream.clip.length + 1);
                        break;
                    }
                case HALLUCINATION_TYPE.LIQUID_LEAK:
                    {
                        Vector3 spawnPoint = playerRef.transform.position + Random.insideUnitSphere * 3f;
                        spawnPoint.y = 8.8f;
                        GameObject leak = Instantiate(liquidLeakPrefab, spawnPoint, Quaternion.Euler(90, 0, 0));
                        break;
                    }
                case HALLUCINATION_TYPE.BLACKOUT:
                    {
                        playerRef.PlayerCaught(0.5f, 3f);
                        break;
                    }
                case HALLUCINATION_TYPE.FAKE_WALL:
                    {
                        Vector3 spawnPosition = playerRef.transform.position - (playerRef.transform.forward * 5f);
                        spawnPosition.y = 4.1f;
                        GameObject fakeWall = Instantiate(fakeWallPrefab, spawnPosition, Quaternion.LookRotation(playerRef.transform.forward));
                        break;
                    }
                case HALLUCINATION_TYPE.PLAYER_SCREAM:
                    {
                        playerScreams[Random.Range(0, playerScreams.Count)].GetComponent<AudioSource>().Play();
                        SoundArea sa = Instantiate(PlayerControls.instance.soundAreaPrefab, playerRef.transform.position, Quaternion.identity).GetComponent<SoundArea>();
                        sa.radius = 120f;
                        sa.priority = 9;
                        sa.InitSound();
                        break;
                    }
                case HALLUCINATION_TYPE.PLAYER_PANT:
                    {
                        StartCoroutine(TriggerPant());
                        break;
                    }
            }
            float hallucinationInterval = Random.Range(40, 90);
            float sanityMultiplier = Mathf.Lerp(1f, 0.1f, 1 - playerRef.currentSanity / 75f);
            hallucinationInterval *= sanityMultiplier;
            yield return new WaitForSeconds(hallucinationInterval);

            isHallucinationActive = false;
        }
        yield return null;
    }

    IEnumerator TriggerPant()
    {
        float t = 0;
        while (t < 1)
        {
            playerPanting.volume = Mathf.Lerp(0f, 0.5f, t / 1);
            t += Time.deltaTime;
            yield return null;
        }
        playerPanting.volume = 0.5f;
        t = 0f;
        float duration = Random.Range(4, 8f);
        yield return new WaitForSeconds(duration * 0.5f);
        while (t < duration)
        {
            playerPanting.volume = Mathf.Lerp(0.5f, 0f, t / duration);
            t += Time.deltaTime;
            yield return null;
        }
        playerPanting.volume = 0f;
    }
}
