using UnityEngine;
using UnityEngine.Audio;

namespace Ethereon.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;

        [SerializeField] private AudioClip defaultButtonHoverClip;
        [SerializeField] private AudioClip defaultButtonPressClip;

        private const string MasterParam = "MasterVol";
        private const string MusicParam = "MusicVol";
        private const string SfxParam = "SFXVol";
        private const string UiParam = "UIVol";

        public AudioClip DefaultHoverClip => defaultButtonHoverClip;
        public AudioClip DefaultPressClip => defaultButtonPressClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSavedVolumes();
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (clip == null || musicSource == null) return;
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.PlayOneShot(clip);
        }

        public void PlayUI(AudioClip clip)
        {
            if (uiSource == null) return;
            AudioClip toPlay = clip != null ? clip : defaultButtonPressClip;
            if (toPlay != null) uiSource.PlayOneShot(toPlay);
        }

        public void PlayUIHover(AudioClip clip)
        {
            if (uiSource == null) return;
            AudioClip toPlay = clip != null ? clip : defaultButtonHoverClip;
            if (toPlay != null) uiSource.PlayOneShot(toPlay);
        }

        public void SetMasterVolume(float linear01) => SetMixerVolume(MasterParam, linear01);
        public void SetMusicVolume(float linear01) => SetMixerVolume(MusicParam, linear01);
        public void SetSFXVolume(float linear01) => SetMixerVolume(SfxParam, linear01);
        public void SetUIVolume(float linear01) => SetMixerVolume(UiParam, linear01);

        private void SetMixerVolume(string param, float linear01)
        {
            if (mixer == null) return;
            float dB = linear01 <= 0.0001f ? -80f : Mathf.Log10(linear01) * 20f;
            mixer.SetFloat(param, dB);
            PlayerPrefs.SetFloat(param, linear01);
        }

        public float GetVolume(string param)
        {
            return PlayerPrefs.GetFloat(param, 0.8f);
        }

        private void LoadSavedVolumes()
        {
            SetMasterVolume(PlayerPrefs.GetFloat(MasterParam, 0.8f));
            SetMusicVolume(PlayerPrefs.GetFloat(MusicParam, 0.8f));
            SetSFXVolume(PlayerPrefs.GetFloat(SfxParam, 0.8f));
            SetUIVolume(PlayerPrefs.GetFloat(UiParam, 0.8f));
        }
    }
}
