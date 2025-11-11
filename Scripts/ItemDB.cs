using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDB
{
    public static List<Item> itemList = new List<Item>()
    {
        new Item(0, "Bomb", "Your ordinary explosive companion.", ItemType.Explosive),
        new Item(1, "Dynamite", "Give em hell.", ItemType.Explosive),
        new Item(2, "Sapphire", "Blue like the ocean, may have some magical properties.", ItemType.Gem),
        new Item(3, "Ruby", "Red like anger, may have some magical properties.", ItemType.Gem),
        new Item(4, "Topaz", "Orange like warmth, may have some magical properties.", ItemType.Gem),
        new Item(5, "Torch", "Let there be light!", ItemType.Misc),
        new Item(6, "Diamond", "Shiny!", ItemType.Gem),
    };
}

[System.Serializable]
public enum ItemType
{
    Explosive,
    Gem,
    Misc
}