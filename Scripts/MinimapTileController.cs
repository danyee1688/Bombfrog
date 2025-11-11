using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinimapTileController : MonoBehaviour
{
    [SerializeField]
    private Image image;

    private Dictionary<MinimapTileType, Color32> colorDict = new Dictionary<MinimapTileType, Color32>()
    {
        {MinimapTileType.Unknown, new Color32(0, 0, 0, 255) },
        {MinimapTileType.Block, new Color32(55, 55, 55, 255) },
        {MinimapTileType.Empty, new Color32(200, 200, 200, 255) },
        {MinimapTileType.Item, new Color32(0, 0, 255, 255) },
        {MinimapTileType.Exit, Color.green},
        {MinimapTileType.Entrance, Color.red},
        {MinimapTileType.Torch, new Color32(255, 0, 255, 255) },
    };

    public void SetTileType(MinimapTileType tileType)
    {
        image.color = colorDict[tileType];
    }
}

[System.Serializable]
public enum MinimapTileType
{
    Unknown,
    Block,
    Empty,
    Item,
    Exit,
    Entrance,
    Torch
}