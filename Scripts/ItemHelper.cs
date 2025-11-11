using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemHelper : MonoBehaviour
{
    public static ItemHelper Instance;

    [Header("Prefabs")]
    [SerializeField]
    private GameObject explosiveGO;
    [SerializeField]
    private GameObject torchGO;
    [SerializeField]
    private GameObject gemGO;

    private void Awake()
    {
        Instance = this;
    }

    public void UseItem(Item item, Vector2 position)
    {
        switch (item.itemID)
        {
            case 0:
                DeployExplosive(item, "Bomb", position, 1.5f);

                break;
            case 1:
                DeployExplosive(item, "Dynamite", position, 2.2f);

                break;
            case 2:
                PlaceGem(item, "Sapphire", position);

                break;
            case 3:
                PlaceGem(item, "Ruby", position);

                break;
            case 4:
                PlaceGem(item,"Topaz", position);

                break;
            case 5:
                PlaceTorch(position);

                break;
            default:
                break;
        }
    }

    private void DeployExplosive(Item item, string type, Vector2 position, float timer)
    {
        StatManager.Instance.bombsUsed++;

        Vector2 pos = FindNearestGridPos(position);

        GameObject bombTemp = Instantiate(explosiveGO, ConvertGridToWorldPos(pos), Quaternion.identity);
        ExplosiveController bombController = bombTemp.GetComponent<ExplosiveController>();

        WorldManager.Instance.GridArray[(int)pos.x, (int)pos.y] = bombTemp;

        bombController.Instantiate(item, pos, timer, type);
    }

    private void PlaceTorch(Vector2 position)
    {
        Vector2 pos = FindNearestGridPos(position);

        GameObject torchTemp = Instantiate(torchGO, ConvertGridToWorldPos(pos), Quaternion.identity);

        WorldManager.Instance.GridArray[(int)pos.x, (int)pos.y] = torchTemp;
    }
    
    private void PlaceGem(Item item, string gemType, Vector2 position)
    {
        Vector2 pos = FindNearestGridPos(position);
        
        GameObject gemTemp = Instantiate(gemGO, ConvertGridToWorldPos(pos), Quaternion.identity);
        GemController gemController = gemTemp.GetComponent<GemController>();

        WorldManager.Instance.GridArray[(int)pos.x, (int)pos.y] = gemTemp;

        gemController.Instantiate(item, gemType);
    }
    private Vector2 FindNearestGridPos(Vector2 worldPos)
    {
        return new Vector2(Mathf.RoundToInt(worldPos.x / 0.32f + 20), Mathf.RoundToInt(worldPos.y / 0.32f + 15));
    }

    private Vector2 ConvertWorldToGridPos(Vector2 worldPos)
    {
        return new Vector2(worldPos.x / 0.32f + 20, worldPos.y / 0.32f + 15);
    }

    private Vector2 ConvertGridToWorldPos(Vector2 gridPos)
    {
        return new Vector2((gridPos.x - 20) * 0.32f, (gridPos.y - 15) * 0.32f);
    }

}
