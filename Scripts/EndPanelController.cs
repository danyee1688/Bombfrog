using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EndPanelController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField]
    private SlideTransition titleSlideTransition;
    [SerializeField]
    private SizeTransition titleSizeTransition;
    [SerializeField]
    private List<GameObject> statPanels = new List<GameObject>();
    [SerializeField]
    private List<TextMeshProUGUI> stats = new List<TextMeshProUGUI>();
    [SerializeField]
    private GameObject button;

    public void SetStats()
    {
        stats[0].text = StatManager.Instance.blocksDestroyed.ToString();
        stats[1].text = StatManager.Instance.bombsUsed.ToString();
        stats[2].text = StatManager.Instance.diamondsCollected.ToString();
        stats[3].text = StatManager.Instance.sapphireCollected.ToString();
        stats[4].text = StatManager.Instance.rubyCollected.ToString();
        stats[5].text = StatManager.Instance.topazCollected.ToString();
    }

    public IEnumerator StartAnimation(bool isDeath)
    {
        if (isDeath)
        {
            titleText.text = "game over";
        }
        else
        {
            titleText.text = "mine completed!";
        }

        yield return new WaitForSeconds(0.1f);

        titleText.gameObject.SetActive(true);

        titleSizeTransition.StartTransition(SizeTransition.TransitionDirection.startToEnd);

        yield return new WaitUntil(() => titleSizeTransition.transitionDone);

        titleSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < statPanels.Count; i++)
        {
            statPanels[i].SetActive(true);

            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(0.25f);

        for (int i = 0; i < stats.Count; i++)
        {
            stats[i].gameObject.SetActive(true);

            yield return new WaitForSeconds(0.25f);
        }

        yield return new WaitForSeconds(0.25f);

        button.SetActive(true);
    }
}
