using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEditor;
using UnityEngine;

public class WorldManager : MonoBehaviour
{
    public static WorldManager Instance;

    [SerializeField]
    private GameObject block;
    [SerializeField]
    private Transform blockHolder;
    [SerializeField]
    private GameObject exitBlockGO;
    [SerializeField]
    private GameObject entranceBlockGO;

    // Constants
    private const int xMax = 41;
    private const int xMin = 0;
    private const int xMiddle = 20;
    private const int yMax = 31;
    private const int yMin = 0;
    private const int yMiddle = 15;

    public bool worldGenerated = false;

    private GameObject[,] gridArray = new GameObject[41,31];
    private Vector2 spawnPos;
    private Vector2 exitPos;
    private List<Vector2> spawnPositions = new List<Vector2>()
    {
        new Vector2(5, 5),
        new Vector2(36, 26),
        new Vector2(5, 26),
        new Vector2(36, 5),
        new Vector2(5, 15),
        new Vector2(36, 15),
        new Vector2(20, 5),
        new Vector2(20, 26),
    };

    public enum BlockAnchor
    {
        bottomLeft, bottomRight, topLeft, topRight,
    }

    public Vector2 ExitPos
    {
        get
        {
            return exitPos;
        }
        set
        {
            exitPos = value;
        }
    }

    public Vector2 SpawnPos
    {
        get
        {
            return spawnPos;
        }
        set
        {
            spawnPos = value;
        }
    }

    public GameObject[,] GridArray
    {
        get
        {
            return gridArray;
        }
        set
        {
            gridArray = value;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        StartCoroutine(GenerateWorld());
    }

    private IEnumerator GenerateWorld()
    {
        GenerateBlocks();

        yield return new WaitUntil(() => MinimapController.Instance.minimapInitialized);

        CreateSpawnArea();

        int numExits = Random.Range(4, 6);

        for (int i = 0; i < numExits; i++)
        {
            CreateExitArea();
        }

        DestroyClumps();

        worldGenerated = true;
    }

    private void GenerateBlocks()
    {
        for (int y = yMin; y < yMax; y++)
        {
            for (int x = xMin; x < xMax; x++)
            {
                GameObject block = InstantiateBlock(new Vector2(x, y));
                BlockController blockController = block.GetComponent<BlockController>();

                blockController.Instantiate(BlockDB.ReturnWeightedBlock());

                gridArray[x, y] = block;
                block.transform.SetParent(blockHolder, true);
            }
        }
    }

    private void CreateSpawnArea()
    {
        int randomIndex = Random.Range(0, spawnPositions.Count);
        spawnPos = spawnPositions[randomIndex];

        List<Vector2> spawnAreaPosList = new List<Vector2>();

        spawnAreaPosList.AddRange(DestroyInRadius(spawnPos, 1, 1, 100, false, 100, true, 0));
        spawnAreaPosList.AddRange(DestroyInRadius(spawnPos, 2, 2, 10, false, 100, true, 0));

        GameObject entranceBlock = Instantiate(entranceBlockGO, ConvertGridToWorldPos(spawnPos), Quaternion.identity);
        entranceBlock.transform.SetParent(blockHolder);
        GridArray[(int)spawnPos.x, (int)spawnPos.y] = entranceBlock;

        foreach (Vector2 pos in spawnAreaPosList)
        {
            MinimapController.Instance.SetMinimapTile(pos, MinimapTileType.Empty);
        }
    }

    private void CreateExitArea()
    {
        int rangeXMin = xMin;
        int rangeYMin = yMin;
        int rangeXMax = xMax;
        int rangeYMax = yMax;

        if (spawnPos.x == xMin + 5)
        {
            rangeXMin = (int)spawnPos.x + xMiddle;
        }
        else if (spawnPos.x == xMax - 5)
        {
            rangeXMax = (int)spawnPos.x - xMiddle; 
        }
        else
        {
            if (spawnPos.y == yMin + 5)
            {
                rangeYMin = (int)spawnPos.y + yMiddle;
            }
            else if (spawnPos.y == yMax - 5)
            {
                rangeYMax = (int)spawnPos.y - yMiddle;
            }
        }

        int randomXCoor = Mathf.Clamp(Random.Range(rangeXMin, rangeXMax), xMin + 5, xMax - 5);
        int randomYCoor = Mathf.Clamp(Random.Range(rangeYMin, rangeYMax), yMin + 5, yMax - 5);
        int randomWidth = Random.Range(1, 2);
        int randomHeight = Random.Range(1, 2);
        exitPos = new Vector2(randomXCoor, randomYCoor);
        GameObject exitBlock = Instantiate(exitBlockGO, ConvertGridToWorldPos(exitPos), Quaternion.identity);
        exitBlock.transform.SetParent(blockHolder);
        GridArray[(int)exitPos.x, (int)exitPos.y] = exitBlock;

        DestroyInRadius(exitPos, randomWidth, randomHeight, 100, false, 100, true, 0);
        DestroyInRadius(exitPos, randomWidth + 1, randomHeight + 1, 20, false, 100, true, 0);
        DestroyInRadius(exitPos, randomWidth + 2, randomHeight + 2, 5, false, 100, true, 0);
    }

    private void DestroyClumps()
    {
        int randomAmount = Random.Range(25, 30);

        int rangeXMin = xMin;
        int rangeYMin = yMin;
        int rangeXMax = xMax;
        int rangeYMax = yMax;
        int randomXCoor = 0;
        int randomYCoor = 0;
        int randomWidth = 0;
        int randomHeight = 0;

        BlockAnchor blockAnchor = BlockAnchor.bottomLeft;
        Vector2 randomPos = new Vector2();

        for (int i = 0; i < randomAmount; i++)
        {
            randomXCoor = Mathf.Clamp(Random.Range(rangeXMin, rangeXMax), xMin + 5, xMax - 5);
            randomYCoor = Mathf.Clamp(Random.Range(rangeYMin, rangeYMax), yMin + 5, yMax - 5);
            randomWidth = Random.Range(0, 2);
            randomHeight = Random.Range(0, 2);
            randomPos = new Vector2(randomXCoor, randomYCoor);

            if (randomPos.x < xMiddle && randomPos.y < yMiddle)
            {
                blockAnchor = BlockAnchor.bottomLeft;
            }
            if (randomPos.x >= xMiddle && randomPos.y < yMiddle)
            {
                blockAnchor = BlockAnchor.bottomRight;
            }
            if (randomPos.x < xMiddle && randomPos.y >= yMiddle)
            {
                blockAnchor = BlockAnchor.topLeft;
            }
            if (randomPos.x >= xMiddle && randomPos.y >= yMiddle)
            {
                blockAnchor = BlockAnchor.topRight;
            }

            DestroyInRadius(randomPos, randomWidth, randomHeight, 100, false, 100, true, 0);
            DestroyInRadius(randomPos, randomWidth + 1, randomHeight + 1, 5, false, 100, true, 0);
            DestroyInRadius(randomPos, randomWidth + 2, randomHeight + 2, 2, false, 100, true, 0);
        }

    }

    private GameObject InstantiateBlock(Vector2 gridPosition)
    {
        return Instantiate(block, ConvertGridToWorldPos(gridPosition), Quaternion.identity);
    }

    public Vector2 ConvertWorldToGridPos(Vector2 worldPos)
    {
        return new Vector2(worldPos.x / 0.32f, worldPos.y / 0.32f);
    }

    public Vector2 ConvertGridToWorldPos(Vector2 gridPos)
    {
        return new Vector2((gridPos.x - xMiddle) * 0.32f, (gridPos.y - yMiddle) * 0.32f);
    }

    public void DestroyAt(Vector2 gridPosition, bool dropItems, float damage, bool canDestroyRunic, float lootingChance)
    {
        if (gridPosition.x >= xMin && gridPosition.x < xMax && gridPosition.y >= yMin && gridPosition.y < yMax) 
        {
            GameObject gameObjectTemp = gridArray[(int)gridPosition.x, (int)gridPosition.y];

            if (gameObjectTemp != null)
            {
                Destructable destructable = gameObjectTemp.GetComponent<Destructable>();

                if (destructable != null)
                {
                    if (destructable.hardness <= damage)
                    {
                        Debug.Log("Destroying " + destructable.destructableType + " at " + gridPosition);

                        switch (destructable.destructableType)
                        { 
                            case DestructableType.Block:
                                if (dropItems)
                                {
                                    bool success = false;

                                    BlockController blockController = gameObjectTemp.GetComponent<BlockController>();

                                    if (blockController.parentBlock.blockName.Equals("Runic Granite"))
                                    {
                                        if (canDestroyRunic)
                                        {
                                            success = true;
                                        }
                                    }
                                    else
                                    {
                                        success = true;
                                    }

                                    if (success)
                                    {
                                        string blockType = blockController.parentBlock.blockName;

                                        DropManager.Instance.BlockDrop(blockType, ConvertGridToWorldPos(gridPosition), lootingChance);

                                        StatManager.Instance.blocksDestroyed++;

                                        Destroy(gameObjectTemp);
                                    }
                                }
                                else
                                {
                                    bool success = false;

                                    BlockController blockController = gameObjectTemp.GetComponent<BlockController>();

                                    if (blockController.parentBlock.blockName.Equals("Runic Granite"))
                                    {
                                        if (canDestroyRunic)
                                        {
                                            success = true;
                                        }
                                    }
                                    else
                                    {
                                        success = true;
                                    }

                                    if (success)
                                    {
                                        Destroy(gameObjectTemp);
                                    }
                                }

                                break;
                            case DestructableType.Misc:

                                Destroy(gameObjectTemp);

                                break;
                            default:
                                Destroy(gameObjectTemp);

                                break;
                        }
                    }
                }
            }
            
        }
    }

    public List<Vector2> DestroyInRadius(Vector2 centerPosition, int width, int height, float percentage, bool dropItems, float damage, bool canDestroyRunic, float lootingChance)
    {
        List<Vector2> list = new List<Vector2>();

        for (int i = -width; i <= width; i++)
        {
            for (int j = -height; j <= height; j++)
            {
                if (Chance(percentage))
                {
                    Vector2 targetPos = new Vector2(centerPosition.x + i, centerPosition.y + j);
                    list.Add(targetPos);

                    DestroyAt(targetPos, dropItems, damage, canDestroyRunic, lootingChance);
                }
            }
        }

        return list;
    }

    public void DestroyRectangle(Vector2 corner, BlockAnchor blockAnchor, int width, int height, bool dropItems, float damage, bool canDestroyRunic, float lootingChance)
    {
        switch (blockAnchor)
        {
            case BlockAnchor.bottomLeft:
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        DestroyAt(corner + new Vector2(i, j), dropItems, damage, canDestroyRunic, lootingChance);
                    }
                }

                break;
            case BlockAnchor.bottomRight:
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        DestroyAt(corner + new Vector2(-i, j), dropItems, damage, canDestroyRunic, lootingChance);
                    }
                }

                break;
            case BlockAnchor.topLeft:
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        DestroyAt(corner + new Vector2(i, -j), dropItems, damage, canDestroyRunic, lootingChance);
                    }
                }

                break;
            case BlockAnchor.topRight:
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        DestroyAt(corner + new Vector2(-i, -j), dropItems, damage, canDestroyRunic, lootingChance);
                    }
                }

                break;
            default:
                break;
        }
    }

    public List<Vector2> ReturnDestroyCoordinatesInRadius(Vector2 centerPosition, int width, int height, float percentage, bool dropItems, float damage, int addedRange, List<Vector2> coorBlacklist)
    {
        List<Vector2> listTemp = new List<Vector2>();

        width += addedRange;
        height += addedRange;

        for (int i = -width; i <= width; i++)
        {
            for (int j = -height; j <= height; j++)
            {
                if (Chance(percentage))
                {
                    Vector2 targetPos = new Vector2(centerPosition.x + i, centerPosition.y + j);

                    if (targetPos.x >= xMin && targetPos.x < xMax && targetPos.y >= yMin && targetPos.y < yMax)
                    {
                        if (!coorBlacklist.Contains(targetPos))
                        {
                            listTemp.Add(targetPos);
                        }
                    }
                }
            }
        }

        return listTemp;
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
