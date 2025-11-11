using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Diamond 
{
    public int certNumber;
    public DiamondShape diamondShape;
    public float caratWeight;
    public string clarity;
    public string color;
    public string dateAcquired;

    public Diamond(int certNumber, DiamondShape diamondShape, float caratWeight, string clarity, string color)
    {
        this.certNumber = certNumber;
        this.diamondShape = diamondShape;
        this.caratWeight = caratWeight;
        this.clarity = clarity;
        this.color = color;
    }

    public Diamond()
    {
        certNumber = UnityEngine.Random.Range(100000000, 999999999);
        diamondShape = DiamondDB.WeightedChoice(DiamondDB.diamondShapeWeights);
        clarity = DiamondDB.WeightedChoice(DiamondDB.diamondClarityWeights);
        color = DiamondDB.WeightedChoice(DiamondDB.diamondColorWeights);

        List<float> range = DiamondDB.WeightedChoice(DiamondDB.diamondCaratWeights);

        caratWeight = Mathf.RoundToInt(UnityEngine.Random.Range(range[0], range[1]) * 10) / 10f;

        dateAcquired = DateTime.Now.ToString();
    }

    public Diamond(DiamondStruct diamondStruct)
    {
        this.certNumber = diamondStruct.cert;
        this.diamondShape = ConvertStringToShape(diamondStruct.shape);
        this.caratWeight = diamondStruct.carat;
        this.color = diamondStruct.color;
        this.clarity = diamondStruct.clarity;
        this.dateAcquired = diamondStruct.dateAcquired;
    }

    public string ConvertShapeToString()
    {
        switch (diamondShape)
        {
            case DiamondShape.Round:
                return "Round";
            case DiamondShape.Radiant:
                return "Radiant";
            case DiamondShape.Princess:
                return "Princess";
            case DiamondShape.Marquise:
                return "Marquise";
            case DiamondShape.Heart:
                return "Heart";
            default:
                return "";
        }
    }

    public DiamondShape ConvertStringToShape(string shape)
    {
        switch (shape)
        {
            case "Round":
                return DiamondShape.Round;
            case "Radiant":
                return DiamondShape.Radiant;
            case "Princess":
                return DiamondShape.Princess;
            case "Marquise":
                return DiamondShape.Marquise;
            case "Heart":
                return DiamondShape.Heart;
            default:
                return DiamondShape.Round;
        }
    }

    public Sprite GetSprite()
    {
        switch (diamondShape)
        {
            case DiamondShape.Round:
                return SpriteDB.Instance.roundDiamond;
            case DiamondShape.Radiant:
                return SpriteDB.Instance.radiantDiamond;
            case DiamondShape.Princess:
                return SpriteDB.Instance.princessDiamond;
            case DiamondShape.Marquise:
                return SpriteDB.Instance.marquiseDiamond;
            case DiamondShape.Heart:
                return SpriteDB.Instance.heartDiamond;
            default:
                return null; 
        }
    }
}

[System.Serializable]
public struct DiamondStruct
{
    public string shape;
    public float carat;
    public string color;
    public string clarity;
    public int cert;
    public string dateAcquired;
}

