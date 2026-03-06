using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

[Serializable]
public class Dialog
{
    public string id;
    public string author;
    public string title;
    public List<DialogueNode> nodes = new();
}
[Serializable]
public class DialogueNode
{
    public string id;
    public List<DialogueLine> lines = new();
    public List<DialogueChoice> choices = new();
}
[Serializable]
public class DialogueChoice
{
    public string id;
    public string text;
    public string nextId;
    public List<DialogueAction> actions = new();
    public string condition;
}
[Serializable]
public class DialogueLine
{
    public string speaker = string.Empty;
    public string text = string.Empty;
    public List<DialogueAction> speakerActions = new();
    public string condition;
}
[Serializable]
public class DialogueAction
{
    public string command;
    public List<string> input = new();
}
[Serializable]
public class DialogueCondition
{
    public string type;
    public string condition;
}
public static class DialogueDataParser
{
    private static readonly Regex nodeStartRegex = new Regex(@"^\(([^)]+)\)");
    private static readonly Regex conditionalRegex = new Regex(@"^(if|elseif|else|end)\{\{(.*?)\}\}");
    private static readonly Regex speakerLineRegex = new Regex(@"^([^:]+?):\s*""(.+)""$");
    private static readonly Regex choiceRegex = new Regex(@"^\s*>\s*""([^""]*)""\s*->\s*(.+)");
    public static Dialog Parse(string path)
    {
        var lines = File.ReadAllLines(path);
        var dialog = new Dialog();
        DialogueNode currentNode = null;
        DialogueLine currentDialogueLine = null;

        Stack<DialogueCondition> unresolvedConditions = new Stack<DialogueCondition>();

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];

            if (line.StartsWith("# id:"))
            {
                dialog.id = line.Substring(5).Trim();
                currentNode = null;
                continue;
            }
            else if (line.StartsWith("# title:"))
            {
                dialog.title = line.Substring(8).Trim();
                currentNode = null;
                continue;
            }
            else if (line.StartsWith("# author:"))
            {
                dialog.author = line.Substring(9).Trim();
                currentNode = null;
                continue;
            }
            else if (nodeStartRegex.IsMatch(line))
            {
                var match = nodeStartRegex.Match(line);
                var nodeId = match.Groups[1].Value.Trim();

                currentNode = new DialogueNode
                {
                    id = nodeId
                };

                dialog.nodes.Add(currentNode);
                continue;
            }
            else if (conditionalRegex.IsMatch(line))
            {
                var match = conditionalRegex.Match(line);
                string type = match.Groups[1].Value;
                string condition = match.Groups[2].Value;
                DialogueCondition dialogueCondition = new DialogueCondition
                {
                    type = type,
                    condition = condition
                };
                currentDialogueLine = null;

                switch (type)
                {
                    case "if":
                        unresolvedConditions.Push(dialogueCondition);
                        continue;
                    case "elseif":
                    case "else":
                        if (unresolvedConditions.Count <= 0)
                        {
                            Debug.LogError($"Condition {condition} in {path} can't stand alone!");
                        }
                        else if (unresolvedConditions.Peek().type is "if" or "elseif")
                        {
                            unresolvedConditions.Push(dialogueCondition);
                        }
                        else
                        {
                            Debug.LogError($"Condition {condition} in {path} can't follow after {unresolvedConditions.Peek().type}!");
                        }
                        continue;
                    case "end":
                        while (unresolvedConditions.Count > 0)
                        {
                            string lastConType = unresolvedConditions.Pop().type;
                            if (lastConType == "if") { break; }
                        }
                        continue;
                    default:
                        Debug.LogError($"Condition {condition} in {path} unknown. Did you mistype it?");
                        continue;
                }
            }
            else if (choiceRegex.IsMatch(line) && currentNode != null)
            {
                currentDialogueLine = null;

                var match = choiceRegex.Match(line);
                var choice = new DialogueChoice
                {
                    id = $"{currentNode.id}.{currentNode.choices.Count}",
                    text = match.Groups[1].Value.Trim()
                };

                var chainParts = match.Groups[2].Value.Split(new[] { "->" }, StringSplitOptions.None);

                for (int partIndex = 0; partIndex < chainParts.Length; partIndex++)
                {
                    var part = chainParts[partIndex].Trim();

                    var actionMatch = Regex.Match(part, @"^(\w+)\((.+)\)$");
                    if (actionMatch.Success)
                    {
                        var commandName = actionMatch.Groups[1].Value;
                        var argsString = actionMatch.Groups[2].Value;

                        var args = argsString.Split(',');
                        var dialogAction = new DialogueAction
                        {
                            command = commandName,
                            input = new List<string>()
                        };

                        foreach (var arg in args)
                        {
                            dialogAction.input.Add(arg.Trim());
                        }

                        choice.actions.Add(dialogAction);
                    }
                    else if (part.StartsWith("(") && part.EndsWith(")"))
                    {
                        choice.nextId = part.Substring(1, part.Length - 2).Trim();
                    }
                    else if (conditionalRegex.IsMatch(part))
                    {
                        var conMatch = conditionalRegex.Match(part);
                        if (!string.IsNullOrEmpty(choice.condition))
                        {
                            choice.condition += " && " + conMatch.Groups[2].Value;
                        }
                        else
                        {
                            choice.condition = conMatch.Groups[2].Value;
                        }

                    }
                    else
                    {
                        Debug.LogError($"Choicelink {part} in {path} malformed.");
                    }
                }

                currentNode.choices.Add(choice);
            }
            else if (string.IsNullOrWhiteSpace(line))
            {
                if (currentNode != null)
                {
                    var emptyLine = new DialogueLine
                    {
                        text = ""
                    };
                    emptyLine.condition = GetConditionString(unresolvedConditions);
                    currentNode.lines.Add(emptyLine);
                }
                currentDialogueLine = null;
            }
            else if (currentNode != null)
            {
                var speakerMatch = speakerLineRegex.Match(line);
                if (speakerMatch.Success)
                {
                    currentDialogueLine = new DialogueLine
                    {
                        speaker = speakerMatch.Groups[1].Value.Trim(),
                        text = speakerMatch.Groups[2].Value.Trim()
                    };
                    ParseSpeakerActions(currentDialogueLine);
                    currentDialogueLine.condition = GetConditionString(unresolvedConditions);
                    currentNode.lines.Add(currentDialogueLine);
                    currentDialogueLine = null;
                }
                else
                {
                    currentDialogueLine = new DialogueLine
                    {
                        text = line.Trim()
                    };
                    currentDialogueLine.condition = GetConditionString(unresolvedConditions);
                    currentNode.lines.Add(currentDialogueLine);
                    currentDialogueLine = null;
                }
            }
        }

        return dialog;
    }
    private static string GetConditionString(Stack<DialogueCondition> conditions)
    {
        if (conditions.Count == 0) { return string.Empty; }

        var conditionList = new List<DialogueCondition>(conditions);
        conditionList.Reverse();

        return BuildConditionExpression(conditionList, 0, out _);
    }

    private static string BuildConditionExpression( List<DialogueCondition> conditions, int startIndex, out int nextIndex)
    {
        if (startIndex >= conditions.Count)
        {
            nextIndex = startIndex;
            return string.Empty;
        }

        var currentConditions = new List<string>();
        string result = string.Empty;
        int i = startIndex;

        while (i < conditions.Count)
        {
            var condition = conditions[i];

            switch (condition.type)
            {
                case "if":
                    if (i + 1 < conditions.Count && conditions[i + 1].type == "if")
                    {
                        string nestedExpr = BuildConditionExpression(conditions, i + 1, out i);
                        result = $"{condition.condition} && ({nestedExpr})";
                    }
                    else
                    {
                        result = condition.condition;
                    }
                    currentConditions.Add(condition.condition);
                    i++;
                    break;

                case "elseif":
                    var notPrevious = string.Join(" && ",
                        currentConditions.Select(c => $"!({c})"));
                    result = $"{condition.condition} && {notPrevious}";
                    currentConditions.Add(condition.condition);
                    i++;
                    break;

                case "else":
                    result = string.Join(" && ",
                        currentConditions.Select(c => $"!({c})"));
                    i++;
                    break;

                default:
                    nextIndex = i;
                    return result;
            }
        }

        nextIndex = i;
        return result;
    }
    private static void ParseSpeakerActions(DialogueLine line)
    {
        var actionRegex = new Regex(@"\{\{([^}]+)\}\}");
        var matches = actionRegex.Matches(line.speaker);

        foreach (Match match in matches)
        {
            var actionString = match.Groups[1].Value.Trim();

            var actionMatch = Regex.Match(actionString, @"^(\w+)\((.+)\)$");
            if (actionMatch.Success)
            {
                var commandName = actionMatch.Groups[1].Value;
                var argsString = actionMatch.Groups[2].Value;

                var args = argsString.Split(',');
                var dialogAction = new DialogueAction
                {
                    command = commandName,
                    input = new List<string>()
                };

                foreach (var arg in args)
                {
                    dialogAction.input.Add(arg.Trim());
                }

                line.speakerActions.Add(dialogAction);
            }
        }
    }
}
public class DialogueDataModel : MonoBehaviour { }