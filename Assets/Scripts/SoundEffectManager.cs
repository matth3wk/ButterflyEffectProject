using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour
{
    private static SoundEffectManager Instance;

    private static AudioSource audioSource;
    private static AudioSource randomPitchAudioSource;
    private static AudioSource voiceAudioSource;
    private static SoundEffectLibrary soundEffectLibrary;
    [SerializeField] private Slider sfxSlider;
    private void Awake()
    {
        if (Instance == null)
        {//If the instance is null, this is the first instance
            Instance = this;
            AudioSource[] audioSources = GetComponents<AudioSource>();//grabs all audio sources off of game object
            audioSource = audioSources[0];//grabs the first audio source component off of game object
            randomPitchAudioSource = audioSources[1];//grabs the second audio source component off of game object
            voiceAudioSource = audioSources[2];
            soundEffectLibrary = GetComponent<SoundEffectLibrary>();//grabs script component off of game object
            DontDestroyOnLoad(gameObject);
        }
        else//existing instance, destroy this game objecct
        {
            Destroy(gameObject);
        }
    }
    public static void Play(string soundName, bool randomPitch = false)
    {
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            if (randomPitch)
            {
                randomPitchAudioSource.pitch = Random.Range(1f, 1.5f);//Random pitch
                randomPitchAudioSource.PlayOneShot(audioClip);//Plays sound effect once 
            }
            else
            {
                audioSource.PlayOneShot(audioClip);//Plays sound effect once

            }
        }
    }
    public static void PlayVoice(AudioClip audioClip, float pitch = 1f)
    {
        voiceAudioSource.pitch = pitch;
        voiceAudioSource.PlayOneShot(audioClip);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sfxSlider.onValueChanged.AddListener(delegate { OnValueChanged(); });
    }

    public static void SetVolume(float volume)
    {
        audioSource.volume = volume;
        randomPitchAudioSource.volume = volume;
        voiceAudioSource.volume = volume;
    }
    public void OnValueChanged()
    {
        SetVolume(sfxSlider.value);
    }
}
