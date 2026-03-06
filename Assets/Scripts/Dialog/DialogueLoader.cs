using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DialogueLoader
{
    public static Dictionary<string, Dialog> LoadAllDialogs()
    {
        var allDialogs = new Dictionary<string, Dialog>();

        foreach (var path in GameManager.GetGeneralDataPaths())
        {
            LoadDialogsFromFolder(path, allDialogs);
        }

        return allDialogs;
    }

    private static void LoadDialogsFromFolder(string folderPath, Dictionary<string, Dialog> allDialogs)
    {
        if (!Directory.Exists(folderPath))
            return;

        var dialogFiles = Directory.GetFiles(folderPath, "*.dialogue", SearchOption.AllDirectories);
        foreach (var file in dialogFiles)
        {
            try
            {
                var dialog = DialogueDataParser.Parse(file);
                if (dialog == null || string.IsNullOrEmpty(dialog.id))
                {
                    Debug.LogWarning($"[DialogueLoader] Skipping malformed dialogue file: {file}");
                    continue;
                }

                string author = string.IsNullOrEmpty(dialog.author) ? "UnknownAuthor" : dialog.author;
                string key = $"{author}.{dialog.id}".ToLowerInvariant();

                if (allDialogs.ContainsKey(key))
                {
                    Debug.LogWarning($"[DialogueLoader] Duplicate dialogue key detected ({key}) in file: {file}. Skipping.");
                    continue;
                }

                allDialogs[key] = dialog;

                Debug.Log($"[DialogueLoader] Loaded dialogue: {dialog.title} (key: {key})");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[DialogueLoader] Failed to load dialogue {file}: {ex.Message}");
            }
        }
    }
}