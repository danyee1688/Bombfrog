using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatManager : MonoBehaviour
{
    public static StatManager Instance;

    public int bombsUsed = 0;
    public int diamondsCollected = 0;
    public int blocksDestroyed = 0;
    public int sapphireCollected = 0;
    public int rubyCollected = 0;
    public int topazCollected = 0;

    private void Awake()
    {
        Instance = this;
    }
}
