using UnityEngine;
using Ethereon.Battle;

namespace Ethereon.Skills
{
    [CreateAssetMenu(fileName = "Skill_CounterStance", menuName = "Ethereon/Skills/Counter Stance")]
    public class CounterStanceSkill : SkillDefinition
    {
        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            user.GuardCounterNextHit = true;
            user.PutSkillOnCooldown(this);
        }
    }
}
