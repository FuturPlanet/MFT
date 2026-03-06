using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField]
    private SaveManager SM;
    private void Awake()
    {
        GetGeneralDataPaths();
        MFTManager.Instance.Instanciate();
        ResourceManager.Instance.Instanciate();
        EntityManager.Instance.Instanciate();
    }
    public static List<string> GetGeneralDataPaths()
    {
        List<string> result = new List<string>();
        result.Add(Path.Combine(Application.streamingAssetsPath, "Dialogues"));
        result.Add(Path.Combine(Application.streamingAssetsPath, "Templates"));

        string modsPath = Path.Combine(Application.persistentDataPath, "Mods");
        if (!Directory.Exists(modsPath))
        {
            Directory.CreateDirectory(modsPath);
            Debug.Log("[GameManager] Creating Mods folder.");
        }
        result.Add(modsPath);

        string optionsPath = Path.Combine(Application.persistentDataPath, "Options");
        if (!Directory.Exists(optionsPath))
        {
            DirectoryUtilities.CopyDirectory(Path.Combine(Application.streamingAssetsPath, "OptionsBase"), optionsPath);
            Debug.Log("[GameManager] Creating Options folder.");
        }
        result.Add(optionsPath);
        return result;
    }
    public string GetCurrentSlotPath()
    {
        if (SM.currentGameSlot == 0)
        {
            Debug.LogWarning("[GameManager] Architecture does not allow getting slotpaths outside slot.");
            return "-1";
        }
        return SM.GetSlotPath(SM.currentGameSlot);
    }
}