using UnityEngine;
using Ethereon.Battle;
using Ethereon.Core;

namespace Ethereon.Skills
{
    [CreateAssetMenu(fileName = "Skill_BasicAttack", menuName = "Ethereon/Skills/Basic Attack")]
    public class BasicAttackSkill : SkillDefinition
    {
        public int power = 10;
        public GameObject impactVfxPrefab;

        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            if (target == null || target.Stats.IsDead) return;

            EventBus.RaiseAttack(user, target, skillId);

            if (target.GuardCounterNextHit)
            {
                target.GuardCounterNextHit = false;
                ApplyDamage(target, user, manager);
                return;
            }

            ApplyDamage(user, target, manager);
        }

        private void ApplyDamage(BattleUnit source, BattleUnit receiver, TurnManager manager)
        {
            int rawDamage = source.Stats.ATK + power;
            int dealt = receiver.Stats.ApplyDamage(rawDamage);
            EventBus.RaiseTakeDamage(receiver, dealt);

            if (receiver.Stats.IsDead)
            {
                EventBus.RaiseDeath(receiver);
                manager.HandleUnitDefeated(receiver);
            }
        }
    }
}
