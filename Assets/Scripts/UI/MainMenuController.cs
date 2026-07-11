using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;

namespace Ethereon.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Animator settingsAnimator;
        [SerializeField] private Animator mainMenuAnimator;

        [SerializeField] private AudioClip menuMusic;

        private void Start()
        {
            if (menuMusic != null)
                AudioManager.Instance?.PlayMusic(menuMusic);

            startButton.onClick.AddListener(OnStartClicked);
            settingsButton.onClick.AddListener(OnSettingsClicked);
            quitButton.onClick.AddListener(OnQuitClicked);
        }

        private void OnStartClicked()
        {
            GameManager.Instance.LoadScene(SceneNames.CharacterSelect);
        }

        private void OnSettingsClicked()
        {
            if (settingsPanel != null)
            {
                settingsPanel.transform.localScale = Vector3.zero;
                settingsPanel.SetActive(true);
            }

            if (settingsAnimator != null)
            {
                settingsAnimator.ResetTrigger("Close");
                settingsAnimator.SetTrigger("Open");
            }
        }

        private void OnQuitClicked()
        {
            GameManager.Instance.QuitGame();
        }
    }
}