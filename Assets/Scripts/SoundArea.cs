using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundArea : MonoBehaviour
{
    public float radius;
    float lerpRadius = 0;
    public int priority;

    public SoundArea(float rad, int prior)
    {
        radius = rad;
        priority = prior;
    }

    public void InitSound()
    {
        StartCoroutine(ExpandRange());
    }

    private void Update()
    {
        transform.localScale = Vector3.one * lerpRadius;
    }

    IEnumerator ExpandRange()
    {
        float elapsedTime = 0f;
        float lerpDuration = 0.5f;  // Duration for lerping to finish

        // Continue until the range reaches maxRange
        while (lerpRadius < radius)
        {
            elapsedTime += Time.deltaTime;

            // Calculate lerp value using a fixed duration
            lerpRadius = Mathf.Lerp(0f, radius, elapsedTime / lerpDuration);

            yield return null; // Wait for the next frame
        }

        // Ensure the radius is exactly the target value at the end
        lerpRadius = radius;

        yield return new WaitForSeconds(0.25f);
        Destroy(this.gameObject);
    }
}
