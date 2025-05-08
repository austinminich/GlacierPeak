using System;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] private Slider _masterVolumeSlider;
    [SerializeField] private Slider _sfxVolumeSlider;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Slider _dialogueVolumeSlider;
    [SerializeField] private Slider _ambientVolumeSlider;

    [SerializeField] AudioMixer _mixer;

    private void Awake()
    {
        //SettingsManager.Instance.LoadAudioSettings();
        //SettingsManager.Instance.LoadGraphicSettings();
    }

    public void SetGrpVolume(Slider slider)
    {
        // This makes an assumption that the slider gameobject is named the same as mixer name (should be)
        AudioManager.Instance.SetGrpVolume(slider.name, slider.value);
    }

    public void UpdateVolumeText(Slider slider)
    {
        TMP_Text txt = slider.GetComponentInChildren<TMP_Text>();

        if(txt == null){
            Debug.LogError($"Object does not exist!");
            return;
        }
        
        // Just organize it so it's easier to read to the player in % volume
        txt.text = ((int)(AudioManager.Instance.GetGroupVolume($"{slider.name}") * 100)).ToString() + "%";
    }

    void OnDisable()
    {
        SettingsManager.Instance.SaveAudioSettings(_masterVolumeSlider.value,
            _sfxVolumeSlider.value, _musicVolumeSlider.value, _dialogueVolumeSlider.value,
            _ambientVolumeSlider.value);
    }
}
