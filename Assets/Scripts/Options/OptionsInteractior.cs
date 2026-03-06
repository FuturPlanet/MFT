using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsInteractior : MonoBehaviour
{
    [SerializeField]
    private OptionsManager OM;

    [SerializeField]
    private Slider MasterSlider;
    [SerializeField]
    private Slider MusicSlider;
    [SerializeField]
    private Slider TextSlider;
    [SerializeField]
    private Slider SFXSlider;
    [SerializeField]
    private Slider AbienceSlider;
    [SerializeField]
    private TMP_Dropdown ScreenDropdown;
    [SerializeField]
    private Button ApplyButton;

    private float timer;
    private void OnEnable()
    {
        GetLastSettings();
        ApplyButton.onClick.AddListener(Apply);
    }
    private void OnDisable()
    {
        ApplyButton.onClick.RemoveListener(Apply);
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.25)
        {
            timer = 0;
            UpdateVolumes();
        }
    }
    public void UpdateScreen()
    {
        OM.SetScreen(ScreenInt(ScreenDropdown.value));
    }
    private void Apply()
    {
        UpdateVolumes();
        UpdateScreen();
        OM.ApplyResolution();
    }
    private void GetLastSettings()
    {
        MasterSlider.value = OM.GetVolume("Master Volume");
        MusicSlider.value = OM.GetVolume("Music Volume");
        TextSlider.value = OM.GetVolume("Text Volume");
        SFXSlider.value = OM.GetVolume("SFX Volume");
        AbienceSlider.value = OM.GetVolume("Abience Volume");

        ScreenDropdown.value = ScreenString(OM.GetFullscreenMode());
    }
    private void UpdateVolumes()
    {
        OM.SetVolume("Master Volume", MasterSlider.value);       
        OM.SetVolume("Music Volume", MusicSlider.value);       
        OM.SetVolume("Text Volume", TextSlider.value);       
        OM.SetVolume("SFX Volume", SFXSlider.value);       
        OM.SetVolume("Abience Volume", AbienceSlider.value);       
    }
    private int ScreenString(string s)
    {
        switch (s)
        {
            case "Fullscreen":
                return 0;
            case "Borderless":
                return 1;
            case "Windowed":
                return 2;
            default:
                Debug.LogError("[OptionsInteractior] Wtf is going on?");
                return 0;
        }
    }
    private string ScreenInt(int i)
    {
        switch (i)
        {
            case 0:
                return "Fullscreen";
            case 1:
                return "Borderless";
            case 2:
                return "Windowed";
            default:
                Debug.LogError("[OptionsInteractior] Wtf is going on?");
                return "Fullscreen";
        }
    }
}