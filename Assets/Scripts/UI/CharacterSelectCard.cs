using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ethereon.Data;

namespace Ethereon.UI
{
    public class CharacterSelectCard : MonoBehaviour
    {
        [SerializeField] private Image portraitImage;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private Button playerSideButton;
        [SerializeField] private Button enemySideButton;

        public void Setup(CharacterDefinition character, Action<CharacterDefinition> onPlayer, Action<CharacterDefinition> onEnemy)
        {
            if (portraitImage != null) portraitImage.sprite = character.portrait;
            if (nameLabel != null) nameLabel.text = character.displayName;

            playerSideButton.onClick.AddListener(() => onPlayer(character));
            enemySideButton.onClick.AddListener(() => onEnemy(character));
        }
    }
}
