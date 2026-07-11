using UnityEngine;
using Ethereon.Battle;

namespace Ethereon.Skills
{
    public enum StatType { ATK, DEF, SPD }

    [CreateAssetMenu(fileName = "Skill_StatModify", menuName = "Ethereon/Skills/Stat Modify")]
    public class StatModifySkill : SkillDefinition
    {
        public StatType statType = StatType.ATK;
        public int delta = 5;

        public override void Execute(BattleUnit user, BattleUnit target, TurnManager manager)
        {
            BattleUnit receiver = target != null ? target : user;
            switch (statType)
            {
                case StatType.ATK: receiver.Stats.ModifyATK(delta); break;
                case StatType.DEF: receiver.Stats.ModifyDEF(delta); break;
                case StatType.SPD: receiver.Stats.ModifySPD(delta); break;
            }
            user.PutSkillOnCooldown(this);
        }
    }
}
