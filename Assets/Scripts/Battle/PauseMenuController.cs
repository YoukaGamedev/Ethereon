using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;

namespace Ethereon.Battle
{
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitToMenuButton;

        private bool isPaused;

        private void Start()
        {
            if (pauseButton != null)
                pauseButton.onClick.AddListener(TogglePause);
            resumeButton.onClick.AddListener(OnResumeClicked);
            settingsButton.onClick.AddListener(OnSettingsClicked);
            quitToMenuButton.onClick.AddListener(OnQuitToMenuClicked);
            SetPaused(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                TogglePause();
        }

        public void TogglePause() => SetPaused(!isPaused);

        private void SetPaused(bool paused)
        {
            isPaused = paused;
            pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;

            if (!paused && settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        private void OnResumeClicked() => SetPaused(false);

        private void OnSettingsClicked()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(true);
        }

        private void OnQuitToMenuClicked()
        {
            Time.timeScale = 1f;
            EventBus.Clear();
            GameManager.Instance.LoadScene(SceneNames.MainMenu);
        }
    }
}
