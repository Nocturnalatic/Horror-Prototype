using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.AI;
using System.ComponentModel;
using System.Collections.Generic;
using System.IO.Ports;

public class PlayerSanity : MonoBehaviour
{
    public TMPro.TextMeshProUGUI sanityText;

    [Header("Sanity Effects")]
    public Volume globalVolume;
    public AudioSource heartbeat, ringing;

    AudioReverbFilter reverbFilter;
    AudioLowPassFilter lowPassFilter;
    Vignette vig;
    ColorAdjustments ca;
    FilmGrain filmGrain;
    ChromaticAberration chromaticAberration;
    LensDistortion lensDistortion;
    MotionBlur motionBlur;


    bool startRandomSounds;

    [Header("Sanity Settings")]
    public float maxSanity = 100f;
    public float currentSanity;
    public float passiveDrainRate = 1f; // Sanity lost per second
    public float lowSanityThreshold = 30f; // Below this, effects intensify

    [Header("Sanity Recovery")]
    public bool allowRecovery = false;
    public float recoveryRate = 2f; // Sanity gained per second in safe zones

    private bool inSafeZone = false;
    private bool doRinging = false;

    GameObject enemyRef;
    private bool inDanger = false; //Enemy is near the player
    private bool canSeeEnemy = false; //Player can see the enemy
    public GameObject fakeEnemyPrefab;

    void Start()
    {
        reverbFilter = Camera.main.GetComponent<AudioReverbFilter>();
        lowPassFilter = Camera.main.GetComponent<AudioLowPassFilter>();
        currentSanity = maxSanity; // Start at full sanity
        StartCoroutine(PassiveSanityDrain());
    }

    IEnumerator PassiveSanityDrain()
    {
        yield return new WaitUntil(() => enemyRef != null);
        while (true)
        {
            inDanger = (enemyRef.transform.position - transform.position).magnitude <= 15f;
            canSeeEnemy = CanSeeEnemy();
            if (!inSafeZone)
            {
                float finalSanityDrain = passiveDrainRate;
                if (inDanger && EnemyInLOS())
                {
                    finalSanityDrain += 0.4f;
                }
                if (canSeeEnemy)
                {
                    finalSanityDrain += 0.8f;
                }
                ModifySanity(-finalSanityDrain * Time.fixedDeltaTime);
            }
            else if (allowRecovery)
            {
                ModifySanity(recoveryRate * Time.fixedDeltaTime);
            }
            yield return new WaitForFixedUpdate();
        }
    }

    public void ModifySanity(float amount)
    {
        currentSanity = Mathf.Clamp(currentSanity + amount, 0, maxSanity);
    }

    private void CheckSanityEffects()
    {
        sanityText.text = $"{Mathf.Round(currentSanity * 10) / 10}";
        if (currentSanity <= 75 && globalVolume.profile.TryGet(out ca))
        {
            ca.saturation.value = Mathf.Lerp(0, -100, Mathf.InverseLerp(75, 25, currentSanity));
        }
        if (currentSanity <= 50 && globalVolume.profile.TryGet(out vig) && globalVolume.profile.TryGet(out filmGrain))
        {
            vig.intensity.value = Mathf.Lerp(0, 0.5f, (50 - currentSanity) / 50);
            filmGrain.intensity.value = Mathf.Lerp(0, 1f, (50 - currentSanity) / 50);
            reverbFilter.enabled = true;
            reverbFilter.reverbLevel = Mathf.Lerp(-10000, -613, Mathf.InverseLerp(50, 0, currentSanity));
            lowPassFilter.enabled = true;
            lowPassFilter.cutoffFrequency =  Mathf.Lerp(800f, 200f, Mathf.InverseLerp(50, 0, currentSanity));
        }
        if (currentSanity <= 25 && globalVolume.profile.TryGet(out chromaticAberration))
        {
            chromaticAberration.intensity.value = Mathf.Lerp(0, 1f, (25 - currentSanity) / 25);
        }
        if (currentSanity <= 10 && globalVolume.profile.TryGet(out motionBlur) && globalVolume.profile.TryGet(out lensDistortion))
        {
            lensDistortion.intensity.value = Mathf.Lerp(0f, -0.5f, (10 - currentSanity) / 10);
            motionBlur.intensity.value = Mathf.Lerp(0, 1f, (10 - currentSanity) / 10);
        }
        if (inDanger && EnemyInLOS())
        {
            heartbeat.volume = 1f;
        }
        else if (currentSanity <= 50f)
        {
            heartbeat.volume = Mathf.InverseLerp(0.1f, 0.6f, 0.6f - currentSanity * 0.6f / 50f);
        }
        else
        {
            heartbeat.volume = 0;
        }
        if (currentSanity <= 10.0f)
        {
            if (!doRinging)
            {
                doRinging = true;
                ringing.volume = 0.05f;
                StartCoroutine(StartRinging());
            }
        }
        if (currentSanity <= 0) //DEATH
        {
            PlayerCaught(3, 2);
            ObjectiveManager.instance.TriggerEndGame(ObjectiveManager.END_GAME_STATE.GAME_OVER);
        }
    }


    IEnumerator StartRinging()
    {
        float time = 0f;
        
        while (time < 4f)
        {
            ringing.pitch = Mathf.Lerp(2.2f, 0.8f, time / 4f);
            time += Time.deltaTime;
            yield return null;
        }
    }

    private void Update()
    {
        if (enemyRef == null)
        {
            enemyRef = GameObject.FindGameObjectWithTag("Enemy");
        }
        StartCoroutine(InitHallucinations());
        startRandomSounds = currentSanity <= 75.0f;
        if (startRandomSounds)
        {
            StartCoroutine(HallucinationManager.instance.StartHallucinations());
        }
        CheckSanityEffects();
    }

    IEnumerator InitHallucinations()
    {
        yield return new WaitUntil(() => HallucinationManager.instance != null);
        HallucinationManager.instance.LoadPlayer(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("SafeZone"))
        {
            inSafeZone = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SafeZone"))
        {
            inSafeZone = false;
            Destroy(other.gameObject);
            ObjectiveManager.instance.StartGame();
        }
    }

    private bool EnemyInLOS()
    {
        Vector3 dirToEnemy = (enemyRef.transform.position - transform.position).normalized;
        RaycastHit hit; //Check if the enemy is in LOS
        if (Physics.Raycast(transform.position + (Vector3.up * 1.76f), dirToEnemy, out hit, 30f, LayerMask.GetMask("Enemy", "Default"), QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                return true;
            }
        }
        return false;
    }

    private bool CanSeeEnemy()
    {
        Vector3 dirToEnemy = (enemyRef.transform.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.forward, dirToEnemy);
        if (dot > 0.7f) // Check if facing the enemy)
        {
            return EnemyInLOS();
        }
        return false;
    }

    public void PlayerCaught(float blackoutDuration, float fadeDuration)
    {
        StartCoroutine(LerpEffects(blackoutDuration, fadeDuration));
        transform.GetComponent<PlayerControls>().Stagger(fadeDuration * 4f, 0.2f);
    }

    IEnumerator LerpEffects(float blackoutDuration, float fadeDuration)
    {
        if (globalVolume.profile.TryGet(out ca))
        {
            ca.colorFilter.Override(Color.black);
        }
        yield return new WaitForSeconds(blackoutDuration);
        Color start = Color.black;
        Color end = Color.white;
        float elapsedTime = 0f;
        float lerpDuration = fadeDuration;

        while (elapsedTime < lerpDuration)
        {
            if (globalVolume.profile.TryGet(out ca))
            {
                float t = Mathf.Clamp01(elapsedTime / lerpDuration);
                ca.colorFilter.Override(Color.Lerp(start, end, t));
                elapsedTime += Time.deltaTime;
            }
            yield return null;
        }
    }
}
