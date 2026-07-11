using UnityEngine;
using Ethereon.Battle;

namespace Ethereon.Skills
{
    [CreateAssetMenu(fileName = "Skill_Interrupt", menuName = "Ethereon/Skills/Interrupt")]
    public class InterruptSkill : SkillDefinition
    {
        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            if (target == null) return;
            target.IsStunned = true;
            user.PutSkillOnCooldown(this);
        }
    }
}
