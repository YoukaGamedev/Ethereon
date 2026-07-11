using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;

namespace Ethereon.UI
{
    public class SettingsController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Slider uiSlider;
        [SerializeField] private Dropdown qualityDropdown;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button closeButton;
        [SerializeField] private Animator panelAnimator;

        private void OnEnable()
        {
            LoadCurrentValues();
        }

        private void Start()
        {
            masterSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetMasterVolume(v));
            musicSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetMusicVolume(v));
            sfxSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetSFXVolume(v));
            uiSlider.onValueChanged.AddListener(v => AudioManager.Instance?.SetUIVolume(v));
            qualityDropdown.onValueChanged.AddListener(SetQuality);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
            closeButton.onClick.AddListener(ClosePanel);
        }

        private void LoadCurrentValues()
        {
            if (AudioManager.Instance == null) return;
            masterSlider.SetValueWithoutNotify(AudioManager.Instance.GetVolume("MasterVol"));
            musicSlider.SetValueWithoutNotify(AudioManager.Instance.GetVolume("MusicVol"));
            sfxSlider.SetValueWithoutNotify(AudioManager.Instance.GetVolume("SFXVol"));
            uiSlider.SetValueWithoutNotify(AudioManager.Instance.GetVolume("UIVol"));
            qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
            fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        }

        private void SetQuality(int index)
        {
            QualitySettings.SetQualityLevel(index, true);
            PlayerPrefs.SetInt("QualityLevel", index);
        }

        private void SetFullscreen(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        }

        private void ClosePanel()
        {
            if (panelAnimator != null)
            {
                panelAnimator.ResetTrigger("Open");
                panelAnimator.SetTrigger("Close");
            }
        }

        public void DisablePanel()
        {
            panelRoot.SetActive(false);
        }
    }
}
