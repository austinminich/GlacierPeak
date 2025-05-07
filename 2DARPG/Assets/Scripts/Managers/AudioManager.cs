using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Steamworks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

[RequireComponent(typeof(AudioMixer))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance {get; private set; }
    
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] public AudioMixerGroup _masterGrp, _sfxGrp, _musicGrp, _dialoueGrp, _ambientGrp;
    private Dictionary<string, AudioClip> _audioClips = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> _musicClips = new Dictionary<string, AudioClip>();
    private List<AudioSource> activeSources = new List<AudioSource>();

    private void Awake()
    {
        if (Instance != null) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this);
        LoadAudioClips();
    }

    public void Start()
    {
        // Load users' sound settings
        // TODO:
    }

    void LoadAudioClips()
    {
        List<AudioClip> musicClips = new List<AudioClip>();
        List<AudioClip> sfxClips = new List<AudioClip>();

        AudioClip[] clips = Resources.LoadAll<AudioClip>("Sounds/Music");
        musicClips.AddRange(clips);
        clips = Resources.LoadAll<AudioClip>("Sounds/Effects");
        sfxClips.AddRange(clips);
        Debug.Log($"Loaded {musicClips.Count + sfxClips.Count} clips");

        foreach (AudioClip clip in musicClips)
        {
            _musicClips[clip.name] = clip;
        }
        foreach (AudioClip clip in sfxClips)
        {
            _audioClips[clip.name] = clip;
        }
    }

    public void PlaySound(string clipName, bool isMusic, AudioMixerGroup mixerGrp, float volume = 1f, 
        float pitch = 1f, bool loop = false)
    {
        if (!isMusic){
            if (!_audioClips.ContainsKey(clipName))
            {
                Debug.LogWarning($"Audio clip {clipName} was not found!");
                return;
            }
        }
        else {
            if (!_musicClips.ContainsKey(clipName))
            {
                Debug.LogWarning($"Music clip {clipName} was not found!");
                return;
            }
        }

        GameObject audioObj = new GameObject($"AudioSource_{clipName}");
        AudioSource source = audioObj.AddComponent<AudioSource>();
        
        if(isMusic) { source.clip = _musicClips[clipName]; }
        else { source.clip = _audioClips[clipName]; }
        source.outputAudioMixerGroup = mixerGrp;
        source.volume = volume;
        source.pitch = pitch;
        source.loop = loop;
        source.Play();
        
        activeSources.Add(source);
        
        if (!loop) {
            Destroy(audioObj, source.clip.length);
        }
    }

    public void StopSound(string clipName) 
    {
        // get reference for current playing clip
        AudioSource source = activeSources.Find(s =>
            s.clip.name == clipName && s.isPlaying);

        // if exists, destroy attached gameobject
        if (source != null) {
            Destroy(source.gameObject);
        }
    }

    public void StopSoundsInGroup(AudioMixerGroup mixerGrp)
    {
        // Stop all sounds being produced by mixer grp from all coorresponding audio sources
        foreach (AudioSource source in activeSources.ToArray())
        {
            if (source.outputAudioMixerGroup == mixerGrp && source.isPlaying)
            {
                Destroy(source.gameObject);
            }
        }
    }

    public void SetGrpVolume(string grpParameter, float vol)
    {
        float db = vol > 0 ? Mathf.Log10(vol) * 20 : -80f;
        _mixer.SetFloat(grpParameter, db);
    }

    public float GetGroupVolume(string grpParam) 
    {
        _mixer.GetFloat(grpParam, out float vol);
        return Mathf.Pow(10, vol / 20);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public Dictionary<string, AudioClip> GetMusic() => _musicClips;
    public Dictionary<string, AudioClip> GetSfx() => _audioClips;

}
