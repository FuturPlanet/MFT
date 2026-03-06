using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class BodyFile
{
    public string id;
    public string author;
    public Bodypart core;
}

public static class BodyDataParser
{
    private class BodypartNode
    {
        public int indentLevel;
        public Bodypart bodypart;
    }

    public static BodyFile Parse(string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogError($"Body file not found: {path}");
            return null;
        }

        string[] lines = File.ReadAllLines(path);
        BodyFile body = new BodyFile();

        foreach (string line in lines)
        {
            if (!string.IsNullOrEmpty(body.id) && !string.IsNullOrEmpty(body.author)) { break; }
            if (line.StartsWith("# id:"))
            {
                body.id = line.Substring(5).Trim();
            }
            else if (line.StartsWith("# author:"))
            {
                body.author = line.Substring(9).Trim();
            }
        }

        int startIndex = -1;
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("Entity:"))
            {
                startIndex = i;
                break;
            }
        }

        List<BodypartNode> nodes = new List<BodypartNode>();

        for (int i = startIndex + 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line)) continue;

            int indentLevel = GetIndentLevel(line);

            string trimmed = line.TrimStart('│', '└', '├', '─', '└', ' ', '─');

            if (string.IsNullOrWhiteSpace(trimmed))
            {
                continue;
            }

            bool isEncased = trimmed.Contains("(encased)");
            string content = trimmed.Replace("(encased)", "").Trim();

            bool isCore = content.StartsWith("Core:");
            if (isCore)
            {
                content = content.Substring(5).Trim();
            }

            string bodypartType;
            string customName = null;

            int quoteStart = content.IndexOf('"');
            if (quoteStart != -1)
            {
                int quoteEnd = content.IndexOf('"', quoteStart + 1);
                if (quoteEnd != -1)
                {
                    customName = content.Substring(quoteStart + 1, quoteEnd - quoteStart - 1);
                    bodypartType = content.Substring(0, quoteStart).Trim();
                }
                else
                {
                    bodypartType = content;
                }
            }
            else
            {
                bodypartType = content;
            }

            BodypartNode node = new BodypartNode();
            node.indentLevel = indentLevel;

            string key = $"{body.author}.{body.id}.{bodypartType.ToLower()}";
            if (EntityManager.Instance.bodyparts.ContainsKey(key))
            {
                node.bodypart = EntityManager.Instance.bodyparts[key];
                node.bodypart.isCore = isCore;
                node.bodypart.encased = isEncased;

                if (!string.IsNullOrEmpty(customName))
                {
                    node.bodypart.displayName = customName;
                }
            }
            else
            {
                Debug.LogWarning($"[BodyDataParser] Bodypart {key} does not exist.");
            }

            nodes.Add(node);
        }

        if (nodes.Count > 0)
        {
            body.core = BuildHierarchy(nodes);
        }

        return body;
    }

    private static int GetIndentLevel(string line)
    {
        int level = 0;

        string cleaned = line.TrimStart();
        int leadingSpaces = line.Length - cleaned.Length;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '│' || c == '├' || c == '└')
            {
                level++;
            }
            else if (c != ' ' && c != '─')
            {
                break;
            }
        }

        return level;
    }

    private static Bodypart BuildHierarchy(List<BodypartNode> nodes)
    {
        if (nodes.Count == 0) return null;

        Stack<BodypartNode> stack = new Stack<BodypartNode>();
        Bodypart root = null;

        foreach (BodypartNode node in nodes)
        {
            while (stack.Count > 0 && stack.Peek().indentLevel >= node.indentLevel)
            {
                stack.Pop();
            }

            if (stack.Count > 0)
            {
                BodypartNode parent = stack.Peek();
                node.bodypart.parent = parent.bodypart;
                parent.bodypart.children.Add(node.bodypart);
            }
            else
            {
                root = node.bodypart;
            }

            stack.Push(node);
        }

        return root;
    }
}

public class BodyDataModel : MonoBehaviour { }