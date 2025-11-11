using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField]
    private SlideTransition creditsPanelSlideTransition;
    [SerializeField]
    private SlideTransition collectionPanelSlideTransition;
    [SerializeField]
    private GameObject diamondPanelGO;
    [SerializeField]
    private Transform diamondPanelLayout;

    List<GameObject> diamondPanels = new List<GameObject>();

    private bool creditsPanelActive = false;
    private bool collectionPanelActive = false;

    private void Start()
    {
        Time.timeScale = 1;

        if (!GameStateManager.Instance.saveLoaded)
        {
            GameStateManager.Instance.saveLoaded = true;

            SaveManager.Load();
        }
    }

    public void SetCreditsPanel(bool active)
    {
        creditsPanelActive = active;

        if (active)
        {
            creditsPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);
        }
        else
        {
            creditsPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.endToStart);
        }
    }

    public void ToggleCreditsPanel()
    {
        if (creditsPanelActive)
        {
            SetCollectionPanel(false);
            SetCreditsPanel(false);
        }
        else
        {
            SetCreditsPanel(true);
        }
    }

    public void SetCollectionPanel(bool active)
    {
        collectionPanelActive = active;

        if (active)
        {
            LoadCollectionPanel();

            collectionPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.startToEnd);
        }
        else
        {
            collectionPanelSlideTransition.StartTransition(SlideTransition.TransitionDirection.endToStart);
        }
    }

    public void ToggleCollectionPanel()
    {
        if (collectionPanelActive)
        {
            SetCreditsPanel(false);
            SetCollectionPanel(false);
        }
        else
        {
            SetCollectionPanel(true);
        }
    }

    public void ClearCollectionPanel()
    {
        for (int i = diamondPanels.Count - 1; i >= 0; i--)
        {
            Destroy(diamondPanels[i]);
        }
    }

    public void LoadCollectionPanel()
    {
        ClearCollectionPanel();

        foreach (Diamond diamond in DiamondStorageManager.Instance.DiamondList)
        {
            GameObject panel = Instantiate(diamondPanelGO, diamondPanelLayout);
            DiamondPanelController diamondPanelController = panel.GetComponent<DiamondPanelController>();

            diamondPanelController.Instantiate(diamond);

            diamondPanels.Add(panel);
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitToDesktop()
    {
        Application.Quit();
    }
}
