using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupDB 
{
    // Item ID, float weight (weighted list)
    // -1 for nothing
    public static Dictionary<int, float> stoneWeights = new Dictionary<int, float>()
    {
        {-1,  90 },
        {0, 7 },
        {1, 3 },
    };

    public static Dictionary<int, float> diamondWeights = new Dictionary<int, float>()
    {
        {6, 100},
    };

    public static Dictionary<int, float> sapphireWeights = new Dictionary<int, float>()
    {
        {2, 100 },
    };

    public static Dictionary<int, float> rubyWeights = new Dictionary<int, float>()
    {
        {3, 100 },
    };

    public static Dictionary<int, float> topazWeights = new Dictionary<int, float>()
    {
        {4, 100 },
    };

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
