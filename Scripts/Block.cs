using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block 
{
    public int blockID;
    public string blockName;
    
    public Block(int blockID, string blockName)
    {
        this.blockID = blockID;
        this.blockName = blockName;
    }

    public Sprite GetSprite()
    {
        if (SpriteDB.Instance.blockSprites[blockID] != null)
        {
            return SpriteDB.Instance.blockSprites[blockID];
        }
        else
        {
            return null;
        }
    }
}
