using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightManager : MonoBehaviour
{
    public enum LIGHT_SELECTOR 
    {
        RANDOM = 0,
        SPECIFIC,
        NEAREST,
        ALL
    }
    List<GameObject> lights;
    public GameObject bulbBurst;
    public static LightManager instance;
    public GameObject LightSparks;

    // Start is called before the first frame update
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        lights = new(GameObject.FindGameObjectsWithTag("Light"));
    }

    public void TriggerPopLightEvent(LIGHT_SELECTOR selector, Vector3 pos, int specificSelector = 0)
    {
        StartCoroutine(PopLight(selector, pos, specificSelector));
    }

    public IEnumerator PopLight(LIGHT_SELECTOR selector, Vector3 pos, int specificSelector = 0)
    {
        switch (selector)
        {
            case LIGHT_SELECTOR.RANDOM:
            {
                GameObject randomLight = lights[Random.Range(0, lights.Count)];
                randomLight.SetActive(false);
                GameObject soundFX = Instantiate(bulbBurst, randomLight.transform.position, Quaternion.identity);
                GameObject sparks = Instantiate(LightSparks, randomLight.transform.position, Quaternion.Euler(new Vector3(90, 0, 0)));
                soundFX.GetComponent<AudioSource>().Play();
                Destroy(soundFX, soundFX.GetComponent<AudioSource>().clip.length);
                yield return new WaitForSeconds(Random.Range(7, 16));
                randomLight.SetActive(true);
                break;
            }
            case LIGHT_SELECTOR.SPECIFIC:
            {
                GameObject specificLight = lights[specificSelector];
                if (specificLight.activeInHierarchy == false)
                {
                    Debug.LogWarning("Warning, Light Already Disabled");
                    break;
                }
                else
                {
                    specificLight.SetActive(false);
                    GameObject soundFX = Instantiate(bulbBurst, specificLight.transform.position, Quaternion.identity);
                    soundFX.GetComponent<AudioSource>().Play();
                    GameObject sparks = Instantiate(LightSparks, specificLight.transform.position, Quaternion.Euler(new Vector3(90, 0, 0)));
                    Destroy(soundFX, soundFX.GetComponent<AudioSource>().clip.length);
                    yield return new WaitForSeconds(Random.Range(5, 10));
                    specificLight.SetActive(true);
                }
                break;
            }
            case LIGHT_SELECTOR.NEAREST:
            {
                float minDist = Mathf.Infinity;
                GameObject nearestLight = null;
                foreach (var light in lights)
                {
                    float distance = (pos - light.transform.position).magnitude;
                    if (distance < minDist)
                    {
                        nearestLight = light;
                        minDist = distance;
                    }
                }
                nearestLight.SetActive(false);
                GameObject soundFX = Instantiate(bulbBurst, nearestLight.transform.position, Quaternion.identity);
                GameObject sparks = Instantiate(LightSparks, nearestLight.transform.position, Quaternion.Euler(new Vector3(90, 0, 0)));
                soundFX.GetComponent <AudioSource>().Play();
                Destroy(soundFX, soundFX .GetComponent<AudioSource>().clip.length);
                yield return new WaitForSeconds (Random.Range(7, 14));
                nearestLight.SetActive(true);
                break;
            }
            case LIGHT_SELECTOR.ALL:
            {
                foreach (var light in lights) 
                {
                    light.SetActive(false);
                    GameObject soundFX = Instantiate(bulbBurst, light.transform.position, Quaternion.identity);
                    soundFX.GetComponent <AudioSource>().Play();
                    GameObject sparks = Instantiate(LightSparks, light.transform.position, Quaternion.Euler(new Vector3(90, 0, 0)));
                    Destroy(soundFX, soundFX.GetComponent<AudioSource>().clip.length);
                    yield return null;
                }
                yield return new WaitForSeconds(Random.Range(10, 20));
                foreach (var light in lights)
                {
                    light.SetActive(true);
                    yield return null;
                }
                break;
            }

        }
    }
}
