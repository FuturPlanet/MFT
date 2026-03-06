using System.IO;
using UnityEngine;

public class SaveManager : Singleton<SaveManager>
{
    public int currentGameSlot = 0;//0 = in no gameslot
    private string persistentSavePath;
    private string baseSlotPath;
    private void Awake()
    {
        persistentSavePath = Path.Combine(Application.persistentDataPath, "Saves");
        baseSlotPath = Path.Combine(Application.streamingAssetsPath, "SaveData", "BaseSlot");
        Directory.CreateDirectory(persistentSavePath);
    }
    private void Start()
    {
        //No Savefile frontend yet
        CreateNewGameSlot(1);
        LoadSaveSlot(1);
    }
    public void LoadSaveSlot(int slot)
    {
        string slotPath = GetSlotPath(slot);

        if (!Directory.Exists(slotPath))
        {
            Debug.LogError("[SaveManager] Tried loading non-existent save-file.");
        }

        currentGameSlot = slot;
        MFTManager.Instance.Instanciate();
        Debug.Log($"[SaveManager] Loaded save slot {slot} at path: {slotPath}.");
    }
    public void UnloadSaveSlot()
    {
        currentGameSlot = 0;
    }
    public void CreateNewGameSlot(int slot)
    {
        string targetSlotPath = GetSlotPath(slot);

        if (Directory.Exists(targetSlotPath))
        {
            Directory.Delete(targetSlotPath, true);
        }

        DirectoryUtilities.CopyDirectory(baseSlotPath, targetSlotPath);

        Directory.CreateDirectory(targetSlotPath);
        Debug.Log($"[SaveManager] Created new empty save slot {slot} at: {targetSlotPath}.");
    }
    public string GetSlotPath(int slot)
    {
        return Path.Combine(persistentSavePath, $"Slot{slot}");
    }
}