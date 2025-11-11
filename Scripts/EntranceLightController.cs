using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EntranceLightController : MonoBehaviour
{
    [SerializeField]
    private Light2D light;

    private bool lerping;
    private Coroutine lerpCoroutine;

    private void Start()
    {
        StartCoroutine(Pulse());  
    }

    private IEnumerator Pulse()
    {
        if (lerpCoroutine != null)
        {
            StopCoroutine(lerpCoroutine);
        }

        lerpCoroutine = StartCoroutine(LerpLightValue(0, 1, 1));

        yield return new WaitUntil(() => !lerping);

        lerpCoroutine = StartCoroutine(LerpLightValue(1, 0, 1));

        yield return new WaitUntil(() => !lerping);

        if (Chance(10))
        {
            light.intensity = 1;

            float randomDelay = Random.Range(0.05f, 0.2f);

            yield return new WaitForSeconds(randomDelay);

            light.intensity = 0;

            randomDelay = Random.Range(0.05f, 0.2f);
            float randomIntensityRange = Random.Range(-0.5f, 0.5f);

            yield return new WaitForSeconds(randomDelay);

            light.intensity = 1 + randomIntensityRange;

            randomDelay = Random.Range(0.01f, 0.04f);

            yield return new WaitForSeconds(randomDelay);

            light.intensity = 0;
        }

        StartCoroutine(Pulse());
    }

    private IEnumerator LerpLightValue(float startingValue, float targetValue, float timeFactor)
    {
        lerping = true;

        for (float counter = 0; counter < 1; counter += Time.deltaTime * timeFactor)
        {
            light.intensity = Mathf.Lerp(startingValue, targetValue, counter);

            yield return new WaitForSeconds(Time.deltaTime);
        }

        light.intensity = targetValue;

        lerping = false;
    }

    // Returns true with a specified chance, lowest percentage 0.01%
    public bool Chance(float percentage)
    {
        if (Random.Range(0, 10000) <= percentage * 100f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
