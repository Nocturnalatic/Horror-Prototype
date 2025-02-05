using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlickerLight : MonoBehaviour
{
    [SerializeField]
    Light lightSource;
    [SerializeField]
    bool doFlickerLight = false; 
    [SerializeField]
    float min, max = 1;
    float flickerDelay = 30; //How long before the light toggles between flicker and not flicker
    float flickerInterval = 0.5f; //The delay beween flickers

    // Update is called once per frame
    void Update()
    {
        if (flickerDelay > 0)
        {
            flickerDelay -= Time.deltaTime;
        }
        else
        {
            lightSource.enabled = true;
            doFlickerLight = !doFlickerLight;
            flickerDelay = Random.Range(30, 90);
        }
        if (doFlickerLight)
        {
            if (flickerInterval > 0)
            {
                flickerInterval -= Time.deltaTime;
            }
            else
            {
                lightSource.enabled = !lightSource.enabled;
                flickerInterval = Random.Range(min, max);
            }
        }
    }
}
