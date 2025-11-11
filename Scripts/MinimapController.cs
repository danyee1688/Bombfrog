using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MinimapController : MonoBehaviour
{
    public static MinimapController Instance;

    [SerializeField]
    private RectTransform mapRect;
    [SerializeField]
    private GameObject minimapTileGO;
    [SerializeField]
    private Transform minimapTileLayout;

    // Constants
    private const int xMax = 41;
    private const int xMin = 0;
    private const int xMiddle = 20;
    private const int yMax = 31;
    private const int yMin = 0;
    private const int yMiddle = 15;
    private Vector2 origin = new Vector2(120, 90);

    private MinimapTileController[,] minimapTileControllers = new MinimapTileController[xMax, yMax];

    public bool minimapInitialized = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        InitializeMinimap();

        if (GameManager.onPlayerPosChanged == null)
        {
            GameManager.onPlayerPosChanged = new UnityEvent();
        }

        GameManager.onPlayerPosChanged.AddListener(SnapToPlayer);
    }

    private void InitializeMinimap()
    {
        minimapInitialized = false;

        MinimapTileController minimapTileController = null;

        for (int y = yMin; y < yMax; y++)
        {
            for (int x = xMin; x < xMax; x++)
            {
                minimapTileController = Instantiate(minimapTileGO, minimapTileLayout).GetComponent<MinimapTileController>();
                minimapTileController.SetTileType(MinimapTileType.Unknown);

                minimapTileControllers[x, y] = minimapTileController;
            }
        }

        minimapInitialized = true;
    }

    private void SnapToPlayer()
    {
        Vector2 playerGridPos = GameManager.Instance.GetPlayerGridPosition();

        MoveMinimapTo(playerGridPos);
        RevealInRadius(playerGridPos, 1, 1);
    }

    private List<Vector2> RevealInRadius(Vector2 centerPosition, int width, int height)
    {
        List<Vector2> list = new List<Vector2>();

        for (int i = -width; i <= width; i++)
        {
            for (int j = -height; j <= height; j++)
            {
                Vector2 targetPos = new Vector2(centerPosition.x + i, centerPosition.y + j);
                list.Add(targetPos);

                GameObject gameObjectTemp = WorldManager.Instance.GridArray[(int)targetPos.x, (int)targetPos.y];

                if (gameObjectTemp != null)
                {
                    Destructable destructable = gameObjectTemp.GetComponent<Destructable>();

                    if (destructable != null)
                    {   
                        MinimapTileController tileController = minimapTileControllers[(int)targetPos.x, (int)targetPos.y];

                        switch (destructable.destructableType)
                        {
                            case DestructableType.Block:
                                tileController.SetTileType(MinimapTileType.Block);

                                break;
                            case DestructableType.Gem:
                                tileController.SetTileType(MinimapTileType.Item);

                                break;
                            case DestructableType.Misc:
                                tileController.SetTileType(MinimapTileType.Torch);

                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        MinimapTileController tileController = minimapTileControllers[(int)targetPos.x, (int)targetPos.y];

                        tileController.SetTileType(MinimapTileType.Exit);
                    }
                }
                else
                {
                    MinimapTileController tileController = minimapTileControllers[(int)targetPos.x, (int)targetPos.y];

                    tileController.SetTileType(MinimapTileType.Empty);
                }

            }
        }

        return list;
    }

    public void SetMinimapTile(Vector2 gridPos, MinimapTileType tileType)
    {
        minimapTileControllers[(int)gridPos.x, (int)gridPos.y].SetTileType(tileType);
    }

    public void MoveMinimapTo(Vector2 gridPos)
    {
        mapRect.anchoredPosition = ConvertGridToMinimapPos(gridPos);
    }

    private Vector2 ConvertGridToMinimapPos(Vector2 gridPos)
    {
        return origin - (gridPos * 6);
    }
}
