using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : Singleton<DialogueManager>
{
    public Dictionary<string, Dialog> dialogues = new Dictionary<string, Dialog>();
    private void Awake()
    {
        dialogues = DialogueLoader.LoadAllDialogs();
        
        string titles = "[DialogueManager] Titles loaded: \n";
        foreach (var dialogKey in dialogues.Keys)
        {
            titles += $"{dialogues[dialogKey].title} | {dialogKey}\n";
        }

        Debug.Log(titles);
    }
}