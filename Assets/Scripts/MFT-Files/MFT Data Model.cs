using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

[System.Serializable]
public class MFTFile
{
    public string id;
    public string author;
    public string filepath;
    public Dictionary<string, List<string>> entries = new();
}

public static class MFTDataParser
{
    private static readonly Regex keyValueRegex = new(@"^([^:]+):\s*(.*)");

    public static MFTFile Parse(string path)
    {
        var lines = File.ReadAllLines(path);
        var mftFile = new MFTFile();
        mftFile.filepath = path;

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.StartsWith("# id:"))
            {
                mftFile.id = line.Substring(5).Trim();
                continue;
            }
            else if (line.StartsWith("# author:"))
            {
                mftFile.author = line.Substring(9).Trim();
                continue;
            }

            var match = keyValueRegex.Match(line);
            if (!match.Success)
                continue;

            string key = match.Groups[1].Value.Trim();
            string valuePart = match.Groups[2].Value.Trim();

            while (valuePart.EndsWith(",") && i + 1 < lines.Length)
            {
                string nextLine = lines[++i].Trim();
                valuePart += " " + nextLine;
            }

            var values = new List<string>();
            foreach (var v in valuePart.Split(','))
            {
                var trimmed = v.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    values.Add(trimmed);
            }

            mftFile.entries[key] = values;
        }

        return mftFile;
    }
}

public class MFTDataModel : MonoBehaviour { }