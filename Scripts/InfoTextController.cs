using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;

public class InfoTextController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI infoText;
    [SerializeField]
    private ColorTransition colorTransition;

    private IObjectPool<GameObject> textPool;

    public void Instantiate(IObjectPool<GameObject> pool, string text)
    {
        textPool = pool;
        infoText.text = text;
    }

    private void OnEnable()
    {
        StartCoroutine(FadeToRelease());
    }

    private IEnumerator FadeToRelease()
    {
        infoText.color = Color.white;

        yield return new WaitForSeconds(0.5f);

        colorTransition.StartTransition(ColorTransition.TransitionDirection.startToEnd);

        yield return new WaitUntil(() => colorTransition.transitionDone);
        yield return null;

        textPool.Release(gameObject);
    }
}
