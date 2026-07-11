using UnityEngine;
using Ethereon.Battle;

namespace Ethereon.Skills
{
    [CreateAssetMenu(fileName = "Skill_Copy", menuName = "Ethereon/Skills/Copy")]
    public class CopySkill : SkillDefinition
    {
        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            if (target != null && target.LastUsedSkill != null && target.LastUsedSkill != this)
            {
                user.CopiedSkill = target.LastUsedSkill;
            }
            user.PutSkillOnCooldown(this);
        }
    }
}
