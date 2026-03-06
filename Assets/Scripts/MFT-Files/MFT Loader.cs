using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MFTLoader
{
    public static Dictionary<string, MFTFile> LoadAllMFTs()
    {
        var allMFTs = new Dictionary<string, MFTFile>();

        List<string> paths = GameManager.GetGeneralDataPaths();
        paths.Add(GameManager.Instance.GetCurrentSlotPath());

        foreach (var path in paths)
        {
            LoadMFTsFromFolder(path, allMFTs);
        }

        return allMFTs;
    }
    public static MFTFile LoadMFT(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Debug.LogError($"[MFTLoader] File not found: {filePath}");
            return null;
        }
        try
        {
            MFTFile mft = MFTDataParser.Parse(filePath);
            if (mft == null || string.IsNullOrEmpty(mft.id))
            {
                Debug.LogWarning($"[MFTLoader] Malformed MFT file: {filePath}");
                return null;
            }

            string author = string.IsNullOrEmpty(mft.author) ? "UnknownAuthor" : mft.author;
            string key = $"{author}.{mft.id}".ToLowerInvariant();

            Debug.Log($"[MFTLoader] Loaded single MFT file: {mft.id} (key: {key}) from {filePath}");

            return mft;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[MFTLoader] Failed to load MFT {filePath}: {ex.Message}");
            return null;
        }
    }
    private static void LoadMFTsFromFolder(string folderPath, Dictionary<string, MFTFile> allMFTs)
    {
        if (!Directory.Exists(folderPath))
            return;

        var mftFiles = Directory.GetFiles(folderPath, "*.mft", SearchOption.AllDirectories);
        foreach (var file in mftFiles)
        {
            try
            {
                MFTFile mft = MFTDataParser.Parse(file);
                if (mft == null || string.IsNullOrEmpty(mft.id))
                {
                    Debug.LogWarning($"[MFTLoader] Skipping malformed MFT file: {file}");
                    continue;
                }

                string author = string.IsNullOrEmpty(mft.author) ? "UnknownAuthor" : mft.author;
                string key = $"{author}.{mft.id}".ToLowerInvariant();

                if (allMFTs.ContainsKey(key))
                {
                    Debug.LogWarning($"[MFTLoader] Duplicate MFT key detected ({key}) in file: {file}. Skipping.");
                    continue;
                }

                allMFTs[key] = mft;

                Debug.Log($"[MFTLoader] Loaded MFT file: {mft.id} (key: {key}) over {folderPath}.");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[MFTLoader] Failed to load MFT {file}: {ex.Message}");
            }
        }
    }
}