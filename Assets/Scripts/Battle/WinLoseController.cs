using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;
using Ethereon.UI;

namespace Ethereon.Battle
{
    public class WinLoseController : MonoBehaviour
    {
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;
        [SerializeField] private Button winRestartButton;
        [SerializeField] private Button winMainMenuButton;
        [SerializeField] private Button loseRestartButton;
        [SerializeField] private Button loseMainMenuButton;

        private void OnEnable()
        {
            EventBus.OnBattleEnd += HandleBattleEnd;
        }

        private void OnDisable()
        {
            EventBus.OnBattleEnd -= HandleBattleEnd;
        }

        private void Start()
        {
            winPanel.SetActive(false);
            losePanel.SetActive(false);
            winRestartButton.onClick.AddListener(OnRestartClicked);
            winMainMenuButton.onClick.AddListener(OnMainMenuClicked);
            loseRestartButton.onClick.AddListener(OnRestartClicked);
            loseMainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void HandleBattleEnd(bool playerWon)
        {
            Time.timeScale = 0f;
            winPanel.SetActive(playerWon);
            losePanel.SetActive(!playerWon);
        }

        private void OnRestartClicked()
        {
            Time.timeScale = 1f;
            EventBus.Clear();
            GameManager.Instance.LoadScene(SceneNames.Battle);
        }

        private void OnMainMenuClicked()
        {
            Time.timeScale = 1f;
            EventBus.Clear();
            GameManager.Instance.LoadScene(SceneNames.MainMenu);
        }
    }
}
