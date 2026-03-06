using UnityEngine;

public class OptionsManager : MonoBehaviour
{
    [SerializeField]
    private MFTManager MFTM;

    // --- AUDIO ---
    public void SetVolume(string type, float volume)
    {
        MFTM.ChangeValue("mftdev.options", type, volume.ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    public float GetVolume(string type)
    {
        return float.Parse(MFTM.GetValue("mftdev.options", type)[0], System.Globalization.CultureInfo.InvariantCulture);
    }

    // --- DISPLAY ---
    public void SetResolution(int width, int height)
    {
        string resolutionString = $"{width}x{height}";
        MFTM.ChangeValue("mftdev.options", "Resolution", resolutionString);
    }

    public Vector2Int GetResolution()
    {
        string[] resParts = MFTM.GetValue("mftdev.options", "Resolution")[0].Split('x');
        if (resParts.Length == 2 && int.TryParse(resParts[0], out int w) && int.TryParse(resParts[1], out int h))
        {
            return new Vector2Int(w, h);
        }

        return new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
    }

    public void SetScreen(string mode)
    {
        MFTM.ChangeValue("mftdev.options", "Screen", mode);
    }

    public string GetFullscreenMode()
    {
        return MFTM.GetValue("mftdev.options", "Screen")[0];
    }

    public void ApplyResolution()
    {
        Vector2Int res = GetResolution();
        string mode = GetFullscreenMode();

        FullScreenMode screenMode = FullScreenMode.Windowed;

        switch (mode)
        {
            case "Fullscreen":
                screenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case "Borderless":
                screenMode = FullScreenMode.FullScreenWindow;
                break;
            case "Windowed":
                screenMode = FullScreenMode.Windowed;
                break;
        }

        Screen.SetResolution(res.x, res.y, screenMode);
    }
}
