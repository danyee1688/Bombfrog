using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIHelper : MonoBehaviour
{
    public static UIHelper Instance;

    [SerializeField]
    private TextMeshProUGUI pickupText;
    [SerializeField]
    private Slider healthBar;
    [SerializeField]
    private TextMeshProUGUI healthBarText;
    [SerializeField]
    private GameObject infoTextGO;
    [SerializeField]
    private Transform infoTextLayout;
    [SerializeField]
    private GameObject infoPanelGO;
    [SerializeField]
    private Transform overlayPanel;
    [SerializeField]
    private SlideTransition optionsPanelSlideTransition;
    [SerializeField]
    private GameObject confirmationPanel;
    [SerializeField]
    private SlideTransition leaveMinesSlideTransition;
    [SerializeField]
    private SlideTransition endingPanelSlideTransition;
    [SerializeField]
    private EndPanelController endPanelController;

    private bool valueLerping = false;
    private Coroutine healthBarSliderCoroutine;
    private Coroutine healthBarTextCoroutine;
    private Coroutine confirmationCoroutine;
    private IObjectPool<GameObject> textPool;
    private int textPoolMax = 10;
    private int textPoolDefault = 5;
    private bool textPoolCheck;
    private bool optionsPanelActive = false;
    private bool confirmed = false;
    private int confirmAction = -1;
    private bool leaveMinesPanelActive = false;
    private bool panelActive = false;

    private GameObject infoPanelTemp = null;

    public bool Confirmed
    {
        get
        {
            return confirmed;
        }
        set
        {
            confirmed = value;
        }
    }

    public bool PanelActive
    {
        get
        {
            return panelActive;
        }
        set
        {
            panelActive = value;
        }
    }

    private void Awake()
    {
        Instance = this;

        textPool = new ObjectPool<GameObject>(CreateInfoText, OnGetText, OnReleaseText, OnDestroyText, textPoolCheck, textPoolDefault, textPoolMax);
    }

    public void SetPickupText(bool active)
    {
        pickupText.gameObject.SetActive(active);
    }

    public void SetHealthBar(int startingValue, int targetValue)
    {
        if (healthBarSliderCoroutine != null)
        {
            StopCoroutine(healthBarSliderCoroutine);
        }

        healthBarSliderCoroutine = StartCoroutine(LerpHealthbarValue(healthBar.value, targetValue / 100f, 2));

        if (healthBarTextCoroutine != null)
        {
            StopCoroutine(healthBarTextCoroutine);
        }

        healthBarTextCoroutine = StartCoroutine(LerpDisplayValue(healthBarText, startingValue, targetValue, 2));
    }

    private IEnumerator LerpHealthbarValue(float startingValue, float targetValue, float timeFactor)
    {
        valueLerping = true;

        for (float counter = 0; counter < 1; counter += Time.deltaTime * timeFactor)
        {
            healthBar.value = Mathf.Lerp(startingValue, targetValue, counter);

            yield return new WaitForSeconds(Time.deltaTime);
        }

        healthBar.value = targetValue;

        valueLerping = false;
    }

    private IEnumerator LerpDisplayValue(TextMeshProUGUI textObject, int startingValue, int targetValue, float timeFactor)
    {
        valueLerping = true;

        for (float counter = 0; counter < 1; counter += Time.deltaTime * timeFactor)
        {
            textObject.text = Mathf.RoundToInt(Mathf.Lerp(startingValue, targetValue, counter)).ToString() + "/100";

            yield return new WaitForSeconds(Time.deltaTime);
        }

        textObject.text = targetValue.ToString() + "/100";

        valueLerping = false;
    }

    private GameObject CreateInfoText()
    {
        GameObject gameObject = Instantiate(infoTextGO, infoTextLayout);
        return gameObject;
    }

    public void OnGetText(GameObject gameObject)
    {
        gameObject.transform.SetParent(null);
        gameObject.transform.SetParent(infoTextLayout);
        gameObject.transform.localScale = Vector3.one;
        gameObject.SetActive(true);
    }

    public void OnReleaseText(GameObject gameObject)
    {
        gameObject.SetActive(false);
    }

    public void OnDestroyText(GameObject gameObject)
    {
        Destroy(gameObject);
    }

    public void InstantiateInfoText(string text)
    {
        GameObject infoText = textPool.Get();
        InfoTextController infoTextController = infoText.GetComponent<InfoTextController>();

        infoTextController.Instantiate(textPool, text);
    }

    public void ClearInfoPanels()
    {
        if (infoPanelTemp != null)
        {
            Destroy(infoPanelTemp);
        }
    }

    public void InstantiateInfoText(Vector2 pos, string title, string body)
    {
        ClearInfoPanels();

        GameObject infoPanel = Instantiate(infoPanelGO, pos, Quaternion.identity);

        infoPanel.transform.SetParent(overlayPanel, true);
        infoPanel.transform.localScale = Vector3.one;

        InfoPanelController infoPanelController = infoPanel.GetComponent<InfoPanelController>();
        infoPanelController.Instantiate(title, body);

        infoPanelTemp = infoPanel;
    }

    public void SetOptionsPanel(bool active)
    {
        optionsPanelActive = active;
        panelActive = active;

        if (active)
        {
            optionsPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);
        }
        else
        {
            optionsPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.endToStart);
        }
    }

    public void ToggleOptionsPanel()
    {
        if (optionsPanelActive)
        {
            SetOptionsPanel(false);
        }
        else
        {
            SetOptionsPanel(true);
        }
    }

    public void SetConfirmationPanel(bool active)
    {
        confirmationPanel.SetActive(active);
    }

    public void SetConfirmAction(bool confirm)
    {
        confirmAction = -1;

        if (confirm)
        {
            confirmAction = 1;
        }
        else
        {
            confirmAction = 0;
        }
    }

    private void StartConfirmationRoutine()
    {
        if (confirmationCoroutine != null)
        {
            StopCoroutine(confirmationCoroutine);
        }

        confirmationCoroutine = StartCoroutine(AskForConfirmation());
    }

    private IEnumerator AskForConfirmation()
    {
        confirmed = false;
        confirmAction = -1;

        SetConfirmationPanel(true);

        yield return new WaitUntil(() => confirmAction != -1);
        
        if (confirmAction == 1)
        {
            confirmed = true;
        }
        else
        {
            SetConfirmationPanel(false);
        }
    }

    public void SetLeaveMinesPanel(bool active)
    {
        leaveMinesPanelActive = active;
        panelActive = active;

        if (active)
        {
            leaveMinesSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);
        }
        else
        {
            leaveMinesSlideTransition.StartTransition(SlideTransition.TransitionDirection.endToStart);
        }
    }

    public void ToggleLeaveMinesPanel()
    {
        if (leaveMinesPanelActive)
        {
            SetLeaveMinesPanel(false);
        }
        else
        {
            SetLeaveMinesPanel(true);
        }
    }

    public IEnumerator SetEndingPanel(bool active, bool isDeath)
    {
        panelActive = active;

        if (active)
        {
            endPanelController.SetStats();

            endingPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);

            yield return new WaitUntil(() => endingPanelSlideTransition.transitionDone);

            StartCoroutine(endPanelController.StartAnimation(isDeath));
        }
        else
        {
            Time.timeScale = 1;

            endingPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.endToStart);
        }
    }

    public void QuitToMainMenu(bool confirmationRequired)
    {
        if (confirmationRequired)
        {
            StartConfirmationRoutine();
            StartCoroutine(GameManager.Instance.QuitToMainMenu());
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void QuitToDesktop(bool confirmationRequired)
    {
        if (confirmationRequired)
        {
            StartConfirmationRoutine();
            StartCoroutine(GameManager.Instance.QuitToDesktop());
        }
    }
}
