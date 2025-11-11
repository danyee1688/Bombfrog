using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteDB : MonoBehaviour
{
    public static SpriteDB Instance;

    private void Awake()
    {
        Instance = this;
    }

    [SerializeField]
    public List<Sprite> itemSprites = new List<Sprite>();

    [SerializeField]
    public List<Sprite> blockSprites = new List<Sprite>();

    public Sprite explosivePickup;
    public Sprite diamondPickup;
    public Sprite rubyPickup;
    public Sprite sapphirePickup;
    public Sprite topazPickup;

    public Sprite roundDiamond;
    public Sprite radiantDiamond;
    public Sprite princessDiamond;
    public Sprite marquiseDiamond;
    public Sprite heartDiamond;
} 
