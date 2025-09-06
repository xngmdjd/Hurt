using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadManager : SingletonMonobehaviour<SaveLoadManager>
{
    public GameSave gameSave;
    public List<ISaveable> iSaveableObjectList;

    private string saveFolderPath;

    protected override void Awake()
    {
        base.Awake();
        iSaveableObjectList = new List<ISaveable>();

        saveFolderPath = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "GameSaves");

        if (!Directory.Exists(saveFolderPath))
        {
            Directory.CreateDirectory(saveFolderPath);
        }
    }

    public void LoadDataFromFileOriginal()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "Original.dat");

        if (File.Exists(filePath))
        {
            BinaryFormatter bf = new BinaryFormatter();
            using (FileStream file = File.Open(filePath, FileMode.Open))
            {
                gameSave = (GameSave)bf.Deserialize(file);
                ApplySaveDataToGameObjects();
            }
        }

        UIManager.Instance.DisablePauseMenu();
    }

    public void LoadDataFromFile()
    {
        string filePath = Path.Combine(saveFolderPath, "GameSave.dat");

        if (File.Exists(filePath))
        {
            BinaryFormatter bf = new BinaryFormatter();
            using (FileStream file = File.Open(filePath, FileMode.Open))
            {
                gameSave = (GameSave)bf.Deserialize(file);
                ApplySaveDataToGameObjects();
            }
        }

        UIManager.Instance.DisablePauseMenu();
    }

    public void SaveDataToFile()
    {
        gameSave = new GameSave();

        foreach (ISaveable iSaveableObject in iSaveableObjectList)
        {
            gameSave.gameObjectData.Add(iSaveableObject.ISaveableUniqueID, iSaveableObject.ISaveableSave());
        }

        string filePath = Path.Combine(saveFolderPath, "GameSave.dat");

        BinaryFormatter bf = new BinaryFormatter();
        using (FileStream file = File.Create(filePath))
        {
            bf.Serialize(file, gameSave);
        }

        UIManager.Instance.DisablePauseMenu();
    }

    private void ApplySaveDataToGameObjects()
    {
        for (int i = iSaveableObjectList.Count - 1; i > -1; i--)
        {
            if (gameSave.gameObjectData.ContainsKey(iSaveableObjectList[i].ISaveableUniqueID))
            {
                iSaveableObjectList[i].ISaveableLoad(gameSave);
            }
            else
            {
                Component component = (Component)iSaveableObjectList[i];
                Destroy(component.gameObject);
            }
        }
    }

    public void StoreCurrentSceneData()
    {
        foreach (ISaveable iSaveableObject in iSaveableObjectList)
        {
            iSaveableObject.ISaveableStoreScene(SceneManager.GetActiveScene().name);
        }
    }

    public void RestoreCurrentSceneData()
    {
        foreach (ISaveable iSaveableObject in iSaveableObjectList)
        {
            iSaveableObject.ISaveableRestoreScene(SceneManager.GetActiveScene().name);
        }
    }
}