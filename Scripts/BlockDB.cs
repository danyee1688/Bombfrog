using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockDB
{
    public static List<Block> blockList = new List<Block>()
    {
        new Block(0, "Cracked Stone"),
        new Block(1, "Diamond"),
        new Block(2, "Ruby"),
        new Block(3, "Topaz"),
        new Block(4, "Sapphire"),
        new Block(5, "Calcite"),
        new Block(6, "Stone"),
        new Block(7, "Runic Granite"),
    };

    public static Dictionary<int, int> blockHardness = new Dictionary<int, int>()
    {
        {0, 3 },
        {1, 5 },
        {2, 4 },
        {3, 4 },
        {4, 4 },
        {5, 1 },
        {6, 7 },
        {7, 2 },
    };

    public static Dictionary<int, float> blockWeights = new Dictionary<int, float>()
    {
        {0, 40},
        {1, 7 },
        {2, 3 },
        {3, 3 },
        {4, 3 },
        {5, 14 },
        {6, 23 },
        {7, 7 },
    };

    public static Block ReturnWeightedBlock()
    {
        int randomIndex = WeightedChoice(blockWeights);

        return blockList[randomIndex];
    }

    // Returns index for a weighted choice, supports up to 0.1 precision
    public static int WeightedChoice(Dictionary<int, float> weights)
    {
        List<int> choiceList = new List<int>();

        foreach (KeyValuePair<int, float> pair in weights)
        {
            for (int i = 0; i < pair.Value * 10; i++)
            {
                choiceList.Add(pair.Key);
            }
        }

        int randomIndex = Random.Range(0, choiceList.Count);

        return choiceList[randomIndex];
    }
}
