using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;

    public void Awake()
    {
        Instance = this;
    }

    [SerializeField]
    private GameObject pickupGO;

    public void BlockDrop(string blockType, Vector2 position, float lootingChance)
    {
        int result = -1;
        int lootRolls = 1 + RollLootingAmount(lootingChance);
        
        for (int i = 0; i < lootRolls; i++)
        {
            switch (blockType)
            {
                case "Stone":
                    result = PickupDB.WeightedChoice(PickupDB.stoneWeights);

                    if (result != -1)
                    {
                        DropPickup(result, position);
                    }

                    break;
                case "Diamond":
                    result = PickupDB.WeightedChoice(PickupDB.diamondWeights);

                    if (result != -1)
                    {
                        DropPickup(result, position);
                    }

                    break;
                case "Ruby":
                    result = PickupDB.WeightedChoice(PickupDB.rubyWeights);

                    if (result != -1)
                    {
                        DropPickup(result, position);
                    }

                    break;
                case "Topaz":
                    result = PickupDB.WeightedChoice(PickupDB.topazWeights);

                    if (result != -1)
                    {
                        DropPickup(result, position);
                    }

                    break;
                case "Sapphire":
                    result = PickupDB.WeightedChoice(PickupDB.sapphireWeights);

                    if (result != -1)
                    {
                        DropPickup(result, position);
                    }

                    break;
                default:
                    break;
            }
        }
    }

    private void DropPickup(int itemID, Vector2 position)
    {
        Vector2 randomDisplacement = new Vector2(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));

        GameObject pickup = Instantiate(pickupGO, position + randomDisplacement, Quaternion.identity);
        PickupController pickupController = pickup.GetComponent<PickupController>();

        Item parentItem = ItemDB.itemList[itemID];

        pickupController.Instantiate(parentItem);
    }

    private int RollLootingAmount(float lootingChance)
    {
        int amount = Mathf.FloorToInt(lootingChance / 100);

        if (Chance(lootingChance % 100))
        {
            amount++;
        }

        return amount;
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
