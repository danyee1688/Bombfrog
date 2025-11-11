using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveData _saveData = new SaveData();

    [System.Serializable]
    public struct SaveData
    {
        public DiamondSaveData diamondSaveData;
    }

    public static string SaveFileName()
    {
        string saveFileName = Application.persistentDataPath + "/SaveData" + ".json";

        return saveFileName;
    }

    public static void Save()
    {
        Debug.Log("Game Saved");

        HandleSaveData();

        File.WriteAllText(SaveFileName(), JsonUtility.ToJson(_saveData, true));
    }

    private static void HandleSaveData()
    {
        DiamondStorageManager.Instance.SaveData(ref _saveData.diamondSaveData);
    }


    public static void Load()
    {
        if (File.Exists(SaveFileName()))
        {
            string saveContent = File.ReadAllText(SaveFileName());

            _saveData = JsonUtility.FromJson<SaveData>(saveContent);

            HandleLoadData();
        }
        else
        {
            _saveData = new SaveData();

            //ResetData();
            Save();
            Load();
        }
    }

    public static void HandleLoadData()
    {
        DiamondStorageManager.Instance.LoadData(_saveData.diamondSaveData);
    }

    public static void ResetData()
    {
        Debug.Log("Save wiped");

        DiamondStorageManager.Instance.ResetData(ref _saveData.diamondSaveData);
    }
}
