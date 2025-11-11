using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructable : MonoBehaviour
{
    public float hardness;
    public DestructableType destructableType;

    public void SetDestructable(float hardness, DestructableType type)
    {
        this.hardness = hardness;
        this.destructableType = type;
    }
}

[System.Serializable]
public enum DestructableType
{
    Block,
    Explosive,
    Gem,
    Misc
}