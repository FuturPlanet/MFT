using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private DefaultActions inputActions;
    [SerializeField]
    private GameObject DefaultCanvas;
    [SerializeField]
    private GameObject OptionsCanvas;
    [SerializeField]
    private DialogWindowController DWC;
    private void Awake()
    {
        inputActions = new DefaultActions();
    }
    private void OnEnable()
    {
        ToggleMap("General");
    }
    private void OnDisable()
    {
        // Disable ALL action maps when InputManager is disabled
        inputActions.General.Disable();
        inputActions.DialogWindow.Disable();
    }
    public void ToggleMap(string toToggle)
    {
        string key = toToggle.ToLower();
        Debug.Log($"[InputManager] Map toggled: {key}");
        switch (key)
        {
            case "general":
                if (inputActions.General.enabled)
                {
                    inputActions.General.Disable();
                    inputActions.General.ToggleOptionCanvas.performed -= ctx => ToggleOptionCanvas();
                }
                else
                {
                    inputActions.General.Enable();
                    inputActions.General.ToggleOptionCanvas.performed += ctx => ToggleOptionCanvas();
                }
                break;
            case "dialogue":
            case "dialoguewindow":
                if (inputActions.DialogWindow.enabled)
                {
                    inputActions.DialogWindow.Disable();
                    inputActions.DialogWindow.Skip.performed -= ctx => SkipText();
                }
                else
                {
                    inputActions.DialogWindow.Enable();
                    inputActions.DialogWindow.Skip.performed += ctx => SkipText();
                }
                break;
        }
    }
    public void ToggleOptionCanvas()
    {
        bool currentState = OptionsCanvas.activeSelf;
        TurnOffAllCanvases();
        if (currentState == false)
        {
            OptionsCanvas.SetActive(true);
        }
        else
        {
            DefaultCanvas.SetActive(true);
        }
    }
    public void SkipText()
    {
        DWC.SkipTypewriter();
    }
    private void TurnOffAllCanvases()
    {
        foreach (var canvas in GameObject.FindGameObjectsWithTag("Canvas"))
        {
            canvas.SetActive(false);
        }
    }
}