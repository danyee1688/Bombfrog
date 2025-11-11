using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.Collections.AllocatorManager;

public class Item 
{
    public int itemID;
    public string itemName;
    public string description;
    public ItemType itemType;

    public Item(int id, string name, string description, ItemType itemType)
    {
        this.itemID = id;
        this.itemName = name;
        this.description = description;
        this.itemType = itemType;
    }

    public Sprite GetSprite()
    {
        if (SpriteDB.Instance.itemSprites[itemID] != null)
        { 
            return SpriteDB.Instance.itemSprites[itemID];
        }
        else
        {
            return null;
        }
    }
}
