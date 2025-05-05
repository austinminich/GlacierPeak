using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GraphicSettings : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _resDropdown;
    [SerializeField] private TMP_Dropdown _qualityDropdown;
    [SerializeField] private TMP_Dropdown _windowTypeDropdown;

    private Resolution[] _resolutions;
    private List<string> _resOptions;

    void Start()
    {
        // Resolutions
        _resolutions = Screen.resolutions; // Load into data all possible resolutions
        _resOptions = new List<string>();
        
        _resDropdown.ClearOptions(); // By default, Unity has some example options in the dropdowns
        foreach (var res in _resolutions)
        {
            _resOptions.Add($"{res.width}x{res.height} @ {res.refreshRateRatio}hz");
        }
        _resDropdown.AddOptions(_resOptions);

        // Window type
        _windowTypeDropdown.onValueChanged.AddListener(OnDisplayModeDropdownChanged);
        _windowTypeDropdown.ClearOptions();
        List<string> windowOptions = new List<string> { "Fullscreen", "Borderless Window", "Windowed" };
        _windowTypeDropdown.AddOptions(windowOptions);

        // Graphic Quality
        _qualityDropdown.ClearOptions();
        _qualityDropdown.AddOptions(QualitySettings.names.ToList());

        SettingsManager.Instance.LoadGraphicSettings();
    }

    public void SetResolution(int resOption)
    {
        Resolution resolution = _resolutions[resOption];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    public void SetQuality(int qualityOption)
    {
        QualitySettings.SetQualityLevel(qualityOption);
    }

    public void SetFullScreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    void OnDisplayModeDropdownChanged(int index)
    {
        switch(index)
        {
            case 0: // Fullscreen
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1: // Borderless Window
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case 2: // Windowed
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    void OnDisable()
    {
        SettingsManager.Instance.SaveGraphicSettings(_resDropdown.value, _qualityDropdown.value, 
            _windowTypeDropdown.value);
    }
}
