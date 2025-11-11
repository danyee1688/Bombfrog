using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondStorageManager : MonoBehaviour
{
    public static DiamondStorageManager Instance;

    private List<Diamond> diamondList = new List<Diamond>();
    private List<Diamond> diamondsOnHold = new List<Diamond>();

    public List<Diamond> DiamondList
    {
        get
        {
            return diamondList;
        }
        set
        {
            diamondList = value;
        }
    }

    public List<Diamond> DiamondsOnHold
    {
        get
        {
            return diamondsOnHold;
        }
        set
        {
            diamondsOnHold = value;
        }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);

            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            foreach (Diamond diamond in diamondList)
            {
                DisplayDiamondDetails(diamond);
            }
        }
    }

    public void AddDiamond()
    {
        diamondsOnHold.Add(new Diamond());
    }

    public void MergeToCollection()
    {
        diamondList.AddRange(diamondsOnHold);
    }

    public void DisplayDiamondDetails(Diamond diamond)
    {
        Debug.Log("Cert: " + diamond.certNumber + "\nCarat Weight: " + diamond.caratWeight + "\nShape: " + diamond.ConvertShapeToString());  
    }

    public List<DiamondStruct> ConvertListToStruct()
    {
        List<DiamondStruct> retVal = new List<DiamondStruct>();

        foreach (Diamond diamond in diamondList)
        {
            DiamondStruct diamondStruct = new DiamondStruct()
            {
                shape = diamond.ConvertShapeToString(),
                carat = diamond.caratWeight,
                color = diamond.color,
                clarity = diamond.clarity,
                cert = diamond.certNumber,
                dateAcquired = diamond.dateAcquired,
            };

            retVal.Add(diamondStruct);
        }

        return retVal;
    }

    public List<Diamond> ConvertStructToList(List<DiamondStruct> diamondStructs)
    {
        List<Diamond> retVal = new List<Diamond>();

        foreach (DiamondStruct diamondStruct in diamondStructs)
        {
            retVal.Add(new Diamond(diamondStruct));
        }

        return retVal;
    }

    public void SaveData(ref DiamondSaveData saveData)
    {
        saveData.diamondStructs = ConvertListToStruct();
    }

    public void LoadData(DiamondSaveData saveData)
    {
        diamondList.AddRange(ConvertStructToList(saveData.diamondStructs));
    }

    public void ResetData(ref DiamondSaveData saveData)
    {
        saveData.diamondStructs.Clear();
    }
}

[System.Serializable]
public struct DiamondSaveData
{
    public List<DiamondStruct> diamondStructs;
}
