using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlockController : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    [SerializeField]
    private Destructable destructable;
    
    public Block parentBlock;
    private int blockID;
    private string blockName;

    public void Instantiate(Block block)
    {
        this.parentBlock = block;
        this.blockID = block.blockID;
        this.blockName = block.blockName;

        Sprite sprite = block.GetSprite();

        SetDestructable();

        if (sprite != null )
        {
            spriteRenderer.sprite = sprite;
        }
    }

    private void SetDestructable()
    {
        int hardness = BlockDB.blockHardness[blockID];

        destructable.SetDestructable(hardness, DestructableType.Block);
    }
}
