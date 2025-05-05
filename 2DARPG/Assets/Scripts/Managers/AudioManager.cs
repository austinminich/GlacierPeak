using System;
using System.Collections.Generic;
using System.Linq;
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
    private List<AudioSource> activeSources = new List<AudioSource>();

    public void Start()
    {
        if (Instance != null) { // Singleton
            Destroy(this);
        }
        else 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Persists forever
        }

        // Load audio files
        LoadAudioClips();

        // Load users' sound settings
        // TODO:
    }

    void LoadAudioClips()
    {
        List<AudioClip> allClips = new List<AudioClip>(); // I hate how i have to do this
        
        AudioClip[] clips = Resources.LoadAll<AudioClip>("Sounds/Music");
        allClips.AddRange(clips);
        clips = Resources.LoadAll<AudioClip>("Sounds/Effects");
        allClips.AddRange(clips);
        Debug.Log($"Loaded {allClips.Count} clips");

        foreach (AudioClip clip in allClips)
        {
            _audioClips[clip.name] = clip;
        }
    }

    public void PlaySound(string clipName, AudioMixerGroup mixerGrp, float volume = 1f, 
        float pitch = 1f, bool loop = false)
    {
        if (!_audioClips.ContainsKey(clipName))
        {
            Debug.LogWarning($"Audio clip {clipName} was not found!");
            return;
        }

        GameObject audioObj = new GameObject($"AudioSource_{clipName}");
        AudioSource source = audioObj.AddComponent<AudioSource>();
        source.clip = _audioClips[clipName];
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
}
