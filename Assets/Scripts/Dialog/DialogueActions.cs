using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/*
{{}} Commands: 
- getTempVar(id) | Returns the tempoairy value at id.
- setTempVar(id, value) | Saves tempoary value for the current dialogue.
- getVar(id,var) | Gets a variable in the current saveSlot from the file with the corresponding id.
    - getVar(id,var,key) | Gets a value at a specific key. Must be int.
- setVar(id,var,values) | Changes a variable in the current saveSlot in the file with the corresponding id.
- lastNode() | Returns the ID of the previously visited node.
- nodeCount(id) | Returns how often a node was visited in the current dialogue.

- input(id,var) | Changes a variable in the current saveSlot in the file with the string given by the inputfield.
- mathVar(id,var,operation) | Calculates a variable and sets it in the current saveSlot in the file with the corresponding id.
- pass(value) | Passes a vaule down to only the next node.
    - pass() | Gets passed value.
*/
public class DialogueActions : Singleton<DialogueActions>
{
    [SerializeField]
    private ShaderController SC;
    [SerializeField]
    private GameObject Inputfield;
    [SerializeField]
    private DialogWindowController DWC;

    public string ExecuteAction(DialogueAction action)
    {
        string result = "";

        switch (action.command)
        {
            case "setTempVar":
                DWC.tempVariables[action.input[0]] = action.input[1];
                break;
            case "getTempVar":
                if (DWC.tempVariables.ContainsKey(action.input[0]))
                {
                    result = DWC.tempVariables[action.input[0]];
                }
                else
                {
                    result = "";
                }
                break;
            case "getVar":
                if (action.input.Count == 3)
                    result = MFTManager.Instance.GetValue(action.input[0], action.input[1])[int.Parse(action.input[2])];
                else
                    result = MFTManager.Instance.GetValue(action.input[0], action.input[1])[0];
                break;
            case "setVar":
                string newValue = "";
                for (int i = 2; i < action.input.Count; i++)
                {
                    newValue += $"{action.input[i]},";
                }
                MFTManager.Instance.ChangeValue(action.input[0], action.input[1], newValue);
                break;
            case "mathVar":
                MFTManager.Instance.MathValue(action.input[0], action.input[1], action.input[2]);
                break;
            case "lastNode":
                result = DWC.GetPreviousNodeId();
                break;
            case "nodeCount":
                result = DWC.GetNodeCount(action.input[0]);
                break;
            case "pass":
                if(action.input.Count == 0)
                {
                    result = DWC.pass;
                }
                else
                {
                    DWC.pass = action.input[0];
                }
                break;
            default:
                Debug.LogWarning($"Sync action {action.command} does not exist!");
                break;
        }

        return result;
    }

    public void ExecuteAsyncAction(DialogueAction action, Action<string> onComplete)
    {
        switch (action.command)
        {
            case "input":
                HandleTMPInputCommand(action, onComplete);
                break;
            default:
                Debug.LogWarning($"Async action {action.command} does not exist!");
                onComplete?.Invoke("");
                break;
        }
    }

    private void HandleTMPInputCommand(DialogueAction action, Action<string> onComplete)
    {
        TMP_InputField field = Inputfield.transform.Find("Field").GetComponent<TMP_InputField>();
        Button confirm = Inputfield.transform.Find("OK").GetComponent<Button>();

        Inputfield.SetActive(true);

        field.text = "";
        field.Select();
        field.ActivateInputField();

        void Confirm()
        {
            string inputText = field.text.Trim();

            confirm.onClick.RemoveAllListeners();
            Inputfield.SetActive(false);

            MFTManager.Instance.ChangeValue(action.input[0], action.input[1], inputText);

            onComplete?.Invoke(inputText);
        }

        confirm.onClick.RemoveAllListeners();
        confirm.onClick.AddListener(Confirm);
    }
}