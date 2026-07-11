using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Ethereon.Data;

namespace Ethereon.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public List<CharacterDefinition> SelectedPlayerTeam { get; private set; } = new List<CharacterDefinition>();
        public List<CharacterDefinition> SelectedEnemyTeam { get; private set; } = new List<CharacterDefinition>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetTeams(List<CharacterDefinition> playerTeam, List<CharacterDefinition> enemyTeam)
        {
            SelectedPlayerTeam = playerTeam;
            SelectedEnemyTeam = enemyTeam;
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
