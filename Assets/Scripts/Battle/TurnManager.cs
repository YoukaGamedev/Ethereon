using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Ethereon.Core;
using Ethereon.Skills;

namespace Ethereon.Battle
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance { get; private set; }

        [SerializeField] private List<BattleUnit> playerUnits = new List<BattleUnit>();
        [SerializeField] private List<BattleUnit> enemyUnits = new List<BattleUnit>();

        private List<BattleUnit> turnQueue = new List<BattleUnit>();
        private int queueIndex;
        private bool battleOver;

        public IReadOnlyList<BattleUnit> PlayerUnits => playerUnits;
        public IReadOnlyList<BattleUnit> EnemyUnits => enemyUnits;
        public BattleUnit CurrentUnit { get; private set; }
        public bool WaitingForPlayerInput { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void RegisterUnits(List<BattleUnit> players, List<BattleUnit> enemies)
        {
            playerUnits = players;
            enemyUnits = enemies;
            battleOver = false;
        }

        public void StartBattle()
        {
            BuildTurnQueue();
            queueIndex = 0;
            AdvanceTurn();
        }

        private void BuildTurnQueue()
        {
            turnQueue = playerUnits.Concat(enemyUnits)
                .Where(u => u != null && !u.Stats.IsDead)
                .OrderByDescending(u => u.Stats.SPD)
                .ToList();
        }

        public void AdvanceTurn()
        {
            if (battleOver) return;

            if (queueIndex >= turnQueue.Count)
            {
                BuildTurnQueue();
                queueIndex = 0;
            }

            if (turnQueue.Count == 0) return;

            CurrentUnit = turnQueue[queueIndex];
            queueIndex++;

            if (CurrentUnit.Stats.IsDead)
            {
                AdvanceTurn();
                return;
            }

            CurrentUnit.TickCooldowns();

            if (CurrentUnit.IsStunned)
            {
                CurrentUnit.IsStunned = false;
                AdvanceTurn();
                return;
            }

            EventBus.RaiseTurnStart(CurrentUnit);
            RunPassives(CurrentUnit, SkillTrigger.PassiveOnTurnStart, null);

            WaitingForPlayerInput = CurrentUnit.IsPlayerSide;

            if (!CurrentUnit.IsPlayerSide)
            {
                RunEnemyAI(CurrentUnit);
            }
        }

        public void PlayerUseSkill(SkillDefinition skill, BattleUnit target)
        {
            if (!WaitingForPlayerInput || CurrentUnit == null) return;
            if (!CurrentUnit.IsSkillReady(skill)) return;

            ExecuteSkill(CurrentUnit, skill, target);
            WaitingForPlayerInput = false;
        }

        public void PlayerUseCopiedSkill(BattleUnit target)
        {
            if (!WaitingForPlayerInput || CurrentUnit == null || CurrentUnit.CopiedSkill == null) return;
            ExecuteSkill(CurrentUnit, CurrentUnit.CopiedSkill, target);
            CurrentUnit.CopiedSkill = null;
            WaitingForPlayerInput = false;
        }

        private void ExecuteSkill(BattleUnit user, SkillDefinition skill, BattleUnit target)
        {
            skill.Execute(user, target, this);
            user.LastUsedSkill = skill;

            if (skill.cooldown > 0)
                user.PutSkillOnCooldown(skill);

            RunPassives(user, SkillTrigger.PassiveOnAttack, target);
            if (target != null)
                RunPassives(target, SkillTrigger.PassiveOnTakeDamage, user);

            CheckBattleEnd();
        }

        private void RunPassives(BattleUnit owner, SkillTrigger trigger, BattleUnit context)
        {
            foreach (var passive in owner.PassiveSkills)
            {
                if (passive.trigger == trigger && passive.CanTrigger(owner, context))
                {
                    passive.Execute(owner, context, this);
                }
            }
        }

        private void RunEnemyAI(BattleUnit enemy)
        {
            var possibleTargets = playerUnits.Where(u => !u.Stats.IsDead).ToList();
            if (possibleTargets.Count == 0)
            {
                CheckBattleEnd();
                return;
            }

            BattleUnit target = possibleTargets[Random.Range(0, possibleTargets.Count)];
            SkillDefinition skill = enemy.ActiveSkills.FirstOrDefault(s => enemy.IsSkillReady(s)) ?? enemy.ActiveSkills.FirstOrDefault();

            if (skill == null)
            {
                AdvanceTurn();
                return;
            }

            ExecuteSkill(enemy, skill, target);
        }

        public void HandleUnitDefeated(BattleUnit unit)
        {
            CheckBattleEnd();
        }

        private void CheckBattleEnd()
        {
            if (battleOver) return;

            bool allPlayersDead = playerUnits.All(u => u.Stats.IsDead);
            bool allEnemiesDead = enemyUnits.All(u => u.Stats.IsDead);

            if (allPlayersDead || allEnemiesDead)
            {
                battleOver = true;
                EventBus.RaiseBattleEnd(allEnemiesDead && !allPlayersDead);
            }
        }
    }
}
