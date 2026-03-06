using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class MFTManager : Singleton<MFTManager>
{
    public Dictionary<string, MFTFile> mfts = new Dictionary<string, MFTFile>();
    public void Instanciate()
    {
        mfts = MFTLoader.LoadAllMFTs();
    }
    public bool ContainsKey(string id, string key)
    {
        return mfts[id].entries.ContainsKey(key);
    }
    public List<string> GetValue(string id, string key)
    {
        return mfts[id].entries[key];
    }
    public void ChangeValue(string id, string key, string newValue) //Writing is a lot more expensive than reading
    {
        string filePath = mfts[id].filepath;
        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith(key + ":"))
            {
                lines[i] = $"{key}: {newValue}";
                break;
            }
        }

        File.WriteAllLines(filePath, lines);

        Debug.Log($"[MFTManager] Changed '{key}' to '{newValue}' in {filePath}.");

        mfts[id] = MFTLoader.LoadMFT(filePath);
    }
    public void AddValue(string id, string key, string value, bool forceDoubleKeys = false)
    {
        string filePath = mfts[id].filepath;
        List<string> lines = File.ReadAllLines(filePath).ToList();

        bool keyAlreadyExists = false;
        if (!forceDoubleKeys)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith(key + ":"))
                {
                    lines[i] = $"{key}: {value}";
                    keyAlreadyExists = true;
                    Debug.LogWarning($"[MFTManager] Key already exists, instead changed '{key}' to '{value}' in {filePath}.");
                    break;
                }
            }
        }
        if (!keyAlreadyExists)
        {
            lines.Add($"{key}: {value}");
            Debug.Log($"[MFTManager] Added '{key}' with '{value}' in {filePath}.");
        }

        File.WriteAllLines(filePath, lines);

        mfts[id] = MFTLoader.LoadMFT(filePath);
    }
    public void MathValue(string id, string key, string operation)
    {
        float currentValue = float.Parse(mfts[id].entries[key][0]);
        operation = operation.Trim();
        float result = currentValue;

        if (operation == "++" || operation == "--")
        {
            result = operation == "++" ? currentValue + 1 : currentValue - 1;
        }
        else
        {
            char op = operation[0];
            float operand = float.Parse(operation.Substring(1).Trim());

            switch (op)
            {
                case '+':
                    result = currentValue + operand;
                    break;
                case '-':
                    result = currentValue - operand;
                    break;
                case '*':
                    result = currentValue * operand;
                    break;
                case '/':
                    result = currentValue / operand;
                    break;
                case '%':
                    result = currentValue % operand;
                    break;
            }
        }

        ChangeValue(id, key, result.ToString());
    }
}