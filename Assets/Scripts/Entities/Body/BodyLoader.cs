using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BodyLoader
{
    public static Dictionary<string, BodyFile> LoadAllBodies()
    {
        var allBodies = new Dictionary<string, BodyFile>();

        foreach (var path in GameManager.GetGeneralDataPaths())
        {
            LoadBodiesFromFolder(path, allBodies);
        }

        return allBodies;
    }

    private static void LoadBodiesFromFolder(string folderPath, Dictionary<string, BodyFile> allBodies)
    {
        if (!Directory.Exists(folderPath))
            return;

        var bodyFiles = Directory.GetFiles(folderPath, "*.body", SearchOption.AllDirectories);
        foreach (var file in bodyFiles)
        {
            try
            {
                var body = BodyDataParser.Parse(file);
                if (body == null || string.IsNullOrEmpty(body.id))
                {
                    Debug.LogWarning($"[BodyLoader] Skipping malformed body file: {file}");
                    continue;
                }

                string author = string.IsNullOrEmpty(body.author) ? "UnknownAuthor" : body.author;
                string key = $"{author}.{body.id}".ToLowerInvariant();

                if (allBodies.ContainsKey(key))
                {
                    Debug.LogWarning($"[BodyLoader] Duplicate body key detected ({key}) in file: {file}. Skipping.");
                    continue;
                }

                allBodies[key] = body;

                Debug.Log($"[BodyLoader] Loaded body: {body.id}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[BodyLoader] Failed to load body {file}: {ex.Message}");
            }
        }
    }
}