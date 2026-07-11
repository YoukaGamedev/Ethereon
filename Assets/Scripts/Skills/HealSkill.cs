using UnityEngine;
using Ethereon.Battle;
using Ethereon.Core;

namespace Ethereon.Skills
{
    [CreateAssetMenu(fileName = "Skill_Heal", menuName = "Ethereon/Skills/Heal")]
    public class HealSkill : SkillDefinition
    {
        public int healAmount = 20;

        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            BattleUnit receiver = target != null ? target : user;
            receiver.Stats.ApplyHeal(healAmount);
            EventBus.RaiseHeal(receiver);
            user.PutSkillOnCooldown(this);
        }
    }
}
