using System.Collections.Generic;
using UnityEngine;
using Ethereon.Core;
using Ethereon.Data;
using Ethereon.PostProcessing;

namespace Ethereon.Battle
{
    public class BattleSceneInitializer : MonoBehaviour
    {
        [SerializeField] private TurnManager turnManager;
        [SerializeField] private BattleUIController battleUIController;
        [SerializeField] private BattleUnit unitPrefab;
        [SerializeField] private List<Transform> playerSpawnPoints = new List<Transform>();
        [SerializeField] private List<Transform> enemySpawnPoints = new List<Transform>();
        [SerializeField] private List<CharacterDefinition> fallbackPlayerTeam = new List<CharacterDefinition>();
        [SerializeField] private List<CharacterDefinition> fallbackEnemyTeam = new List<CharacterDefinition>();

        private void Start()
        {
            var playerDefs = GameManager.Instance != null && GameManager.Instance.SelectedPlayerTeam.Count > 0
                ? GameManager.Instance.SelectedPlayerTeam
                : fallbackPlayerTeam;

            var enemyDefs = GameManager.Instance != null && GameManager.Instance.SelectedEnemyTeam.Count > 0
                ? GameManager.Instance.SelectedEnemyTeam
                : fallbackEnemyTeam;

            List<BattleUnit> players = SpawnTeam(playerDefs, playerSpawnPoints, true);
            List<BattleUnit> enemies = SpawnTeam(enemyDefs, enemySpawnPoints, false);

            turnManager.RegisterUnits(players, enemies);

            if (battleUIController != null)
                battleUIController.BindUnits(players, enemies);

            if (players.Count > 0 && PostProcessController.Instance != null)
                PostProcessController.Instance.SetTrackedPlayerUnit(players[0]);

            turnManager.StartBattle();
        }

        private List<BattleUnit> SpawnTeam(List<CharacterDefinition> definitions, List<Transform> spawnPoints, bool isPlayerSide)
        {
            List<BattleUnit> units = new List<BattleUnit>();
            for (int i = 0; i < definitions.Count && i < spawnPoints.Count; i++)
            {
                BattleUnit unit = Instantiate(unitPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
                unit.Initialize(definitions[i], isPlayerSide);
                units.Add(unit);
            }
            return units;
        }
    }
}
