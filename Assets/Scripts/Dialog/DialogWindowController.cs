using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogWindowController : MonoBehaviour
{
    [SerializeField] 
    private GameObject window;
    [SerializeField]
    private GameObject choicePrefab;
    [SerializeField] 
    private float textSpeed = 30f;
    private float useSpeed;

    private TMP_Text titleText;
    private TMP_Text bodyText;
    private Transform choiceBox;
    private Dialog currentDialog;
    private DialogueNode currentNode;

    public string pass;
    private DialogueNode lastNode = new DialogueNode();
    private Dictionary<string, int> visitedNodes = new Dictionary<string, int>();
    public Dictionary<string, string> tempVariables = new Dictionary<string, string>();

    private void Start()
    {
        //TEST
        ShowDialog(DialogueManager.Instance.dialogues["mftdev.awakening"]);
    }
    public void SkipTypewriter()
    {
        useSpeed = 10000000f;
    }
    public void ShowDialog(Dialog dialog)
    {
        if (dialog == null) return;

        Debug.Log($"[DialogWindowController] Starting Dialogue: {dialog.title}");

        InputManager.Instance.ToggleMap("Dialogue");
        titleText = window.transform.Find("Title").GetComponent<TMP_Text>();
        bodyText = window.transform.Find("TextBox/Scroll View/Viewport/Text").GetComponent<TMP_Text>();
        choiceBox = window.transform.Find("Choices");

        currentDialog = dialog;
        currentNode = dialog.nodes.FirstOrDefault();

        titleText.text = dialog.title;
        window.SetActive(true);

        DisplayNode(currentNode);
    }
    private void DisplayNode(DialogueNode node)
    {
        if (!visitedNodes.ContainsKey(node.id))
        {
            visitedNodes.Add(node.id,0);
        }
        visitedNodes[node.id]++;
        useSpeed = textSpeed;
        StartCoroutine(TypewriterEffect(node));
    }
    private void ShowChoices(DialogueNode node)
    {
        int choiceActiveCount = 0;
        for (int i = 0; i < node.choices.Count; i++)
        {
            var choice = node.choices[i];
            if (!DialogueConditionEvaluator.Evaluate(choice.condition)) { continue; }
            choiceActiveCount++;
            var choiceObj = Instantiate(choicePrefab, choiceBox);
            choiceObj.name = $"Choice {choiceActiveCount}";
            var button = choiceObj.GetComponent<Button>();
            button.onClick.AddListener(() => SelectChoice(choice));

            var textComponent = choiceObj.GetComponent<TextMeshProUGUI>();
            textComponent.text = $"{choiceActiveCount}) {choice.text}";
        }
    }
    private void ResetChoices()
    {
        foreach (Transform child in choiceBox.transform)
        {
            Destroy(child.gameObject);
        }
    }
    private void SelectChoice(DialogueChoice choice)
    {
        lastNode = currentNode;
        pass = string.Empty;
        currentNode = currentDialog.nodes.FirstOrDefault(n => n.id == choice.nextId);

        ExecuteChoiceActions(choice, () => {
            ResetChoices();
            DisplayNode(currentNode);
        });
    }

    private void ExecuteChoiceActions(DialogueChoice choice, Action onComplete)
    {
        int pending = choice.actions.Count(a => a.command == "input");
        foreach (var action in choice.actions)
        {
            switch (action.command)
            {
                case "input":
                    DialogueActions.Instance.ExecuteAsyncAction(action, (result) => { if (--pending == 0) onComplete?.Invoke(); });
                    break;
                default:
                    DialogueActions.Instance.ExecuteAction(action);
                    break;
            }
        }
        if (pending == 0) onComplete?.Invoke();
    }
    private IEnumerator TypewriterEffect(DialogueNode node)
    {
        string fullText = "";
        string lastSpeaker = null;
        var getVarRegex = new Regex(@"\{\{getVar\(([^,]+),([^)]+)\)\}\}");

        foreach (var line in node.lines)
        {
            if (!DialogueConditionEvaluator.Evaluate(line.condition)) { continue; }

            string displayText = line.text;

            if (string.IsNullOrEmpty(displayText))
            {
                fullText += "\n";
                lastSpeaker = null; // Reset speaker for new paragraph
                continue;
            }

            if (displayText.Contains("{{") && displayText.Contains("}}"))
            {
                var matches = getVarRegex.Matches(displayText);

                foreach (Match match in matches)
                {
                    string key = match.Groups[1].Value.Trim();
                    string value = match.Groups[2].Value.Trim();

                    DialogueAction action = new DialogueAction
                    {
                        command = "getVar",
                        input = { key, value }
                    };
                    string replace = DialogueActions.Instance.ExecuteAction(action);

                    displayText = displayText.Replace(match.Value, replace);
                }
            }

            if (!string.IsNullOrEmpty(line.speaker))
            {
                string speaker = line.speaker;
                if (getVarRegex.IsMatch(speaker))
                {
                    var match = getVarRegex.Match(speaker);
                    string key = match.Groups[1].Value.Trim();
                    string value = match.Groups[2].Value.Trim();

                    DialogueAction action = new DialogueAction
                    {
                        command = "getVar",
                        input = { key, value }
                    };

                    speaker = DialogueActions.Instance.ExecuteAction(action);
                }
                if (speaker == lastSpeaker)
                {
                    fullText += displayText + "\n";
                }
                else
                {
                    fullText += $"{speaker}: \"{displayText}\"\n";
                    lastSpeaker = speaker;
                }
            }
            else
            {
                fullText += displayText + "\n";
                lastSpeaker = null;
            }
        }

        bodyText.text = "";

        for (int i = 0; i < fullText.Length; i++)
        {
            string visibleText = fullText.Substring(0, i + 1);

            int previewLength = Mathf.Min(50, fullText.Length - (i + 1));
            string previewText = fullText.Substring(i + 1, previewLength);

            bodyText.text = visibleText + $"<color=#00000000>{previewText}</color>";

            yield return new WaitForSeconds(1f / useSpeed);
        }

        bodyText.text = fullText;

        ShowChoices(node);
    }
    public string GetPreviousNodeId()
    {
        return lastNode.id;
    }
    public string GetNodeCount(string id)
    {
        return visitedNodes[id].ToString();
    }
    private void EndDialog()
    {
        InputManager.Instance.ToggleMap("Dialogue");
        window.SetActive(false);
        currentDialog = null;
        currentNode = null;
        tempVariables.Clear();
        lastNode = new DialogueNode();
    }
}