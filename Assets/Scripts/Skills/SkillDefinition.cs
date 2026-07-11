using UnityEngine;
using Ethereon.Battle;

namespace Ethereon.Skills
{
    public enum SkillTrigger
    {
        Active,
        PassiveOnTurnStart,
        PassiveOnTakeDamage,
        PassiveOnAttack,
        Counter,
        Interrupt
    }

    public abstract class SkillDefinition : ScriptableObject
    {
        public string skillId;
        public string skillName;
        [TextArea] public string description;
        public SkillTrigger trigger = SkillTrigger.Active;
        public int cooldown = 0;
        public bool targetsEnemy = true;
        public bool targetsAll = false;

        public abstract void Execute(BattleUnit user, BattleUnit target, TurnManager manager);

        public virtual bool CanTrigger(BattleUnit owner, BattleUnit context)
        {
            return true;
        }
    }
}
