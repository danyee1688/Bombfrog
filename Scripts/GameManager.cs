using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool debugEnabled = false;

    [Header("Camera")]
    [SerializeField]
    private Camera mainCam;
    [SerializeField]
    private CinemachineVirtualCamera virtualCam;

    [Header("Prefabs")]
    [SerializeField]
    private GameObject playerGO;

    [Header("Controllers")]
    [SerializeField]
    private WorldManager worldManager;
    [SerializeField]
    private InventoryController inventoryController;

    [Header("Misc")]
    [SerializeField]
    private Light2D debugLight;

    private GameObject player = null;
    private PlayerController playerController = null;
    private Vector2 previousPlayerPosition = Vector2.zero; 

    public static UnityEvent onPlayerPosChanged;

    // Start is called before the first frame update
    public void Awake()
    {
        Random.InitState((int)System.DateTime.Now.Ticks);

        Instance = this;
    }

    private void Update()
    {
        if (debugEnabled)
        {
            DebugUpdate();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIHelper.Instance.ToggleOptionsPanel();
        }
    }

    private void FixedUpdate()
    {
        OnPlayerPositionChanged();
    }

    public IEnumerator Start()
    {
        Time.timeScale = 1;

        yield return new WaitUntil(() => worldManager.worldGenerated);

        Setup();
        SpawnPlayer();

        if (debugEnabled)
        {
            debugLight.gameObject.SetActive(true);
        }

        virtualCam.Follow = player.transform;
    }

    public void SpawnPlayer()
    {
        player = Instantiate(playerGO, worldManager.ConvertGridToWorldPos(worldManager.SpawnPos) , Quaternion.identity);
        playerController = player.GetComponent<PlayerController>();
    }

    public void Setup()
    {
        for (int i = 0; i < 15; i++)
        {
            inventoryController.AddItem(ItemDB.itemList[0]);
        }

        for (int i = 0; i < 5; i++)
        {
            inventoryController.AddItem(ItemDB.itemList[1]);
        }

        for (int i = 0; i < 5; i++)
        {
            inventoryController.AddItem(ItemDB.itemList[5]);
        }

        DiamondStorageManager.Instance.DiamondsOnHold.Clear();
    }

    public Vector2 GetPlayerPosition()
    {
        return player.transform.position;
    }

    public Vector2 GetPlayerGridPosition()
    {
        return FindNearestGridPos(player.transform.position);
    }

    private void OnPlayerPositionChanged()
    {
        if (player != null)
        {
            Vector2 playerPos = GetPlayerGridPosition();

            if (playerPos != previousPlayerPosition)
            {
                if (onPlayerPosChanged != null)
                {
                    onPlayerPosChanged.Invoke();
                }

                previousPlayerPosition = playerPos;
            }
        }
    }

    private Vector2 ConvertWorldToGridPos(Vector2 worldPos)
    {
        return new Vector2(worldPos.x / 0.32f, worldPos.y / 0.32f);
    }

    private Vector2 ConvertGridToWorldPos(Vector2 gridPos)
    {
        return new Vector2((gridPos.x - 20) * 0.32f, (gridPos.y - 15) * 0.32f);
    }

    private Vector2 FindNearestGridPos(Vector2 worldPos)
    {
        return new Vector2(Mathf.RoundToInt(worldPos.x / 0.32f + 20), Mathf.RoundToInt(worldPos.y / 0.32f + 15));
    }

    public void PlayerTakeDamage(int damage)
    {
        playerController.Health -= damage;
    }

    private void DebugUpdate()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            InventoryController.Instance.AddItem(ItemDB.itemList[0]);
            InventoryController.Instance.AddItem(ItemDB.itemList[2]);
            InventoryController.Instance.AddItem(ItemDB.itemList[3]);
            InventoryController.Instance.AddItem(ItemDB.itemList[4]);
        }
    }

    public void LeaveMines(bool isDeath)
    {
        if (!isDeath)
        {
            StartCoroutine(UIHelper.Instance.SetEndingPanel(true, isDeath));

            DiamondStorageManager.Instance.MergeToCollection();
        }
    }

    public void QuitMines()
    {
        SaveManager.Save();

        SceneManager.LoadScene(0);
    }

    public IEnumerator QuitToMainMenu()
    {
        yield return new WaitUntil(() => UIHelper.Instance.Confirmed);

        SaveManager.Save();

        SceneManager.LoadScene(0);
    }

    public IEnumerator QuitToDesktop()
    {
        yield return new WaitUntil(() => UIHelper.Instance.Confirmed);

        SaveManager.Save();

        Application.Quit();
    }
}
