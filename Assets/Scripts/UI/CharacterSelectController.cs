using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;
using Ethereon.Data;

namespace Ethereon.UI
{
    public class CharacterSelectController : MonoBehaviour
    {
        [SerializeField] private List<CharacterDefinition> availableCharacters = new List<CharacterDefinition>();
        [SerializeField] private Transform cardContainer;
        [SerializeField] private CharacterSelectCard cardPrefab;
        [SerializeField] private Text playerTeamLabel;
        [SerializeField] private Text enemyTeamLabel;
        [SerializeField] private Button confirmButton;
        [SerializeField] private int requiredPerSide = 2;

        private readonly List<CharacterDefinition> playerTeam = new List<CharacterDefinition>();
        private readonly List<CharacterDefinition> enemyTeam = new List<CharacterDefinition>();

        private void Start()
        {
            BuildCards();
            confirmButton.onClick.AddListener(OnConfirm);
            RefreshLabels();
        }

        private void BuildCards()
        {
            foreach (var character in availableCharacters)
            {
                CharacterSelectCard card = Instantiate(cardPrefab, cardContainer);
                card.Setup(character, OnAssignPlayer, OnAssignEnemy);
                ButtonSFXInjector.EnsureAllInChildren(card.transform);
            }
        }

        private void OnAssignPlayer(CharacterDefinition character)
        {
            ToggleAssignment(playerTeam, enemyTeam, character);
        }

        private void OnAssignEnemy(CharacterDefinition character)
        {
            ToggleAssignment(enemyTeam, playerTeam, character);
        }

        private void ToggleAssignment(List<CharacterDefinition> target, List<CharacterDefinition> other, CharacterDefinition character)
        {
            other.Remove(character);
            if (target.Contains(character))
                target.Remove(character);
            else
                target.Add(character);

            RefreshLabels();
        }

        private void RefreshLabels()
        {
            playerTeamLabel.text = "Player: " + string.Join(", ", playerTeam.ConvertAll(c => c.displayName));
            enemyTeamLabel.text = "Enemy: " + string.Join(", ", enemyTeam.ConvertAll(c => c.displayName));
            confirmButton.interactable = playerTeam.Count >= requiredPerSide && enemyTeam.Count >= requiredPerSide;
        }

        private void OnConfirm()
        {
            GameManager.Instance.SetTeams(new List<CharacterDefinition>(playerTeam), new List<CharacterDefinition>(enemyTeam));
            GameManager.Instance.LoadScene(SceneNames.Story);
        }
    }
}
