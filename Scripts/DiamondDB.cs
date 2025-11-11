using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondDB
{
    public static Dictionary<DiamondShape, float> diamondShapeWeights = new Dictionary<DiamondShape, float>()
    {
        { DiamondShape.Round, 50 },
        { DiamondShape.Radiant, 25 },
        { DiamondShape.Princess, 14.5f },
        { DiamondShape.Marquise, 10 },
        { DiamondShape.Heart, 0.5f}
    };

    public static Dictionary<List<float>, float> diamondCaratWeights = new Dictionary<List<float>, float>()
    {
        {new List<float>(){0.1f, 0.9f}, 50},
        {new List<float>(){1, 1.9f}, 27 },
        {new List<float>(){2, 2.9f}, 12},
        {new List<float>(){3, 3.9f}, 6},
        {new List<float>(){4, 4.9f}, 3f},
        {new List<float>(){5, 5.9f}, 0.8f},
        {new List<float>(){6, 6.9f}, 0.4f},
        {new List<float>(){7, 7.9f}, 0.2f},
        {new List<float>(){8, 8.9f}, 0.2f},
        {new List<float>(){9, 9.9f}, 0.1f},
        {new List<float>(){10, 10.9f}, 0.1f},
        {new List<float>(){11, 11.9f}, 0.1f},
        {new List<float>(){12, 12.9f}, 0.1f},
    };

    public static Dictionary<string, float> diamondClarityWeights = new Dictionary<string, float>()
    {
        {"I1", 5 },
        {"I2", 5 },
        {"I3", 8 },
        {"SI1", 15 },
        {"SI2", 20 },
        {"VS1", 20 },
        {"VS2", 15 },
        {"VVS1", 8 },
        {"VVS2", 3 },
        {"IF", 0.8f },
        {"FL", 0.2f }
    };

    public static List<string> alphabet = new List<string>()
    {
        "D",
        "E",
        "F",
        "G",
        "H",
        "I",
        "J",
    };

    public static Dictionary<string, float> diamondColorWeights = new Dictionary<string, float>()
    {
        { "L", 5 },
        { "K", 5 },
        { "J", 8 },
        { "I", 15 },
        { "H", 20 },
        { "G", 20 },
        { "F", 15 },
        { "E", 8 },
        { "D", 3 },
        { "FNY", 1 },
    };

    // Returns choice for a weighted choice, supports up to 0.1 precision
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

    // Returns choice for a weighted choice, supports up to 0.1 precision
    public static List<float> WeightedChoice(Dictionary<List<float>, float> weights)
    {
        List<List<float>> choiceList = new List<List<float>>();

        foreach (KeyValuePair<List<float>, float> pair in weights)
        {
            for (int i = 0; i < pair.Value * 10; i++)
            {
                choiceList.Add(pair.Key);
            }
        }

        int randomIndex = Random.Range(0, choiceList.Count);

        return choiceList[randomIndex];
    }

    // Returns choice for a weighted choice, supports up to 0.1 precision
    public static string WeightedChoice(Dictionary<string, float> weights)
    {
        List<string> choiceList = new List<string>();

        foreach (KeyValuePair<string, float> pair in weights)
        {
            for (int i = 0; i < pair.Value * 10; i++)
            {
                choiceList.Add(pair.Key);
            }
        }

        int randomIndex = Random.Range(0, choiceList.Count);

        return choiceList[randomIndex];
    }

    // Returns choice for a weighted choice, supports up to 0.1 precision
    public static DiamondShape WeightedChoice(Dictionary<DiamondShape, float> weights)
    {
        List<DiamondShape> choiceList = new List<DiamondShape>();

        foreach (KeyValuePair<DiamondShape, float> pair in weights)
        {
            for (int i = 0; i < pair.Value * 10; i++)
            {
                choiceList.Add(pair.Key);
            }
        }

        int randomIndex = Random.Range(0, choiceList.Count);

        return choiceList[randomIndex];
    }

    // Returns index for a weighted choice, supports up to 0.1 precision
    public static int WeightedIndexChoice(List<float> weights)
    {
        List<int> choiceList = new List<int>();

        foreach (float val in weights)
        {
            for (int i = 0; i < val * 10; i++)
            {
                choiceList.Add(i);
            }
        }

        int randomIndex = Random.Range(0, choiceList.Count);

        return choiceList[randomIndex];
    }
}

[System.Serializable]
public enum DiamondShape
{
    Radiant,
    Round,
    Marquise,
    Heart,
    Princess
}
