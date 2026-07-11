using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;
using Ethereon.Skills;
using Ethereon.UI;

namespace Ethereon.Battle
{
    public class BattleUIController : MonoBehaviour
    {
        [SerializeField] private TurnManager turnManager;
        [SerializeField] private Transform skillButtonContainer;
        [SerializeField] private Button skillButtonPrefab;
        [SerializeField] private Transform targetButtonContainer;
        [SerializeField] private Button targetButtonPrefab;
        [SerializeField] private Text currentUnitLabel;
        [SerializeField] private Transform playerHPBarContainer;
        [SerializeField] private Transform enemyHPBarContainer;
        [SerializeField] private HPBarWidget hpBarPrefab;

        private readonly Dictionary<BattleUnit, HPBarWidget> hpBars = new Dictionary<BattleUnit, HPBarWidget>();
        private SkillDefinition pendingSkill;
        private bool pendingIsCopy;

        private void OnEnable()
        {
            EventBus.OnTurnStart += HandleTurnStart;
            EventBus.OnTakeDamage += HandleStatChanged;
            EventBus.OnHeal += HandleStatChangedSingle;
        }

        private void OnDisable()
        {
            EventBus.OnTurnStart -= HandleTurnStart;
            EventBus.OnTakeDamage -= HandleStatChanged;
            EventBus.OnHeal -= HandleStatChangedSingle;
        }

        public void BindUnits(IEnumerable<BattleUnit> players, IEnumerable<BattleUnit> enemies)
        {
            foreach (var unit in players)
                CreateBar(unit, playerHPBarContainer);
            foreach (var unit in enemies)
                CreateBar(unit, enemyHPBarContainer);
        }

        private void CreateBar(BattleUnit unit, Transform container)
        {
            if (unit == null || hpBarPrefab == null || container == null) return;
            HPBarWidget bar = Instantiate(hpBarPrefab, container);
            bar.Bind(unit);
            hpBars[unit] = bar;
        }

        private void HandleStatChanged(BattleCharacterRef target, int amount)
        {
            RefreshUnit(target);
        }

        private void HandleStatChangedSingle(BattleCharacterRef target)
        {
            RefreshUnit(target);
        }

        private void RefreshUnit(BattleCharacterRef target)
        {
            foreach (var kvp in hpBars)
            {
                if (ReferenceEquals(kvp.Key, target))
                {
                    kvp.Value.Refresh();
                    return;
                }
            }
        }

        private void HandleTurnStart(BattleCharacterRef unit)
        {
            if (currentUnitLabel != null)
                currentUnitLabel.text = unit.DisplayName + "'s Turn";

            ClearContainer(skillButtonContainer);
            ClearContainer(targetButtonContainer);

            if (turnManager.WaitingForPlayerInput && unit is BattleUnit battleUnit)
            {
                BuildSkillButtons(battleUnit);
            }
        }

        private void BuildSkillButtons(BattleUnit unit)
        {
            foreach (var skill in unit.ActiveSkills)
            {
                bool ready = unit.IsSkillReady(skill);
                Button btn = Instantiate(skillButtonPrefab, skillButtonContainer);
                btn.GetComponentInChildren<Text>().text = ready ? skill.skillName : $"{skill.skillName} (CD)";
                btn.interactable = ready;
                btn.onClick.AddListener(() => SelectSkill(skill, false));
                ButtonSFXInjector.Ensure(btn);
            }

            if (unit.CopiedSkill != null)
            {
                Button copyBtn = Instantiate(skillButtonPrefab, skillButtonContainer);
                copyBtn.GetComponentInChildren<Text>().text = "Copied: " + unit.CopiedSkill.skillName;
                copyBtn.onClick.AddListener(() => SelectSkill(unit.CopiedSkill, true));
                ButtonSFXInjector.Ensure(copyBtn);
            }
        }

        private void SelectSkill(SkillDefinition skill, bool isCopy)
        {
            pendingSkill = skill;
            pendingIsCopy = isCopy;

            ClearContainer(targetButtonContainer);

            var pool = skill.targetsEnemy ? turnManager.EnemyUnits : turnManager.PlayerUnits;
            foreach (var unit in pool)
            {
                if (unit.Stats.IsDead) continue;
                Button btn = Instantiate(targetButtonPrefab, targetButtonContainer);
                btn.GetComponentInChildren<Text>().text = unit.DisplayName;
                btn.onClick.AddListener(() => ConfirmTarget(unit));
                ButtonSFXInjector.Ensure(btn);
            }
        }

        private void ConfirmTarget(BattleUnit target)
        {
            if (pendingSkill == null) return;

            if (pendingIsCopy)
                turnManager.PlayerUseCopiedSkill(target);
            else
                turnManager.PlayerUseSkill(pendingSkill, target);

            pendingSkill = null;
            ClearContainer(skillButtonContainer);
            ClearContainer(targetButtonContainer);
        }

        private void ClearContainer(Transform container)
        {
            if (container == null) return;
            for (int i = container.childCount - 1; i >= 0; i--)
                Destroy(container.GetChild(i).gameObject);
        }
    }
}
