using System.Collections.Generic;
using UnityEngine;
using Ethereon.Core;
using Ethereon.Data;
using Ethereon.Skills;

namespace Ethereon.Battle
{
    public class BattleUnit : MonoBehaviour, BattleCharacterRef
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Animator animator;

        public CharacterDefinition Definition { get; private set; }
        public CharacterStats Stats { get; private set; }
        public bool IsPlayerSide { get; private set; }
        public string DisplayName => Definition != null ? Definition.displayName : name;
        public List<SkillDefinition> ActiveSkills { get; private set; } = new List<SkillDefinition>();
        public List<SkillDefinition> PassiveSkills { get; private set; } = new List<SkillDefinition>();
        public Dictionary<string, int> SkillCooldowns { get; private set; } = new Dictionary<string, int>();
        public bool GuardCounterNextHit { get; set; }
        public SkillDefinition CopiedSkill { get; set; }
        public SkillDefinition LastUsedSkill { get; set; }
        public bool IsStunned { get; set; }

        public void Initialize(CharacterDefinition definition, bool isPlayerSide)
        {
            Definition = definition;
            IsPlayerSide = isPlayerSide;
            Stats = new CharacterStats(definition.maxHP, definition.atk, definition.def, definition.spd);

            if (spriteRenderer != null && definition.battleSprite != null)
                spriteRenderer.sprite = definition.battleSprite;

            if (animator != null && definition.animatorController != null)
                animator.runtimeAnimatorController = definition.animatorController;

            ActiveSkills.Clear();
            PassiveSkills.Clear();
            foreach (var skill in definition.skills)
            {
                if (skill == null) continue;
                if (skill.trigger == SkillTrigger.Active)
                    ActiveSkills.Add(skill);
                else
                    PassiveSkills.Add(skill);
                SkillCooldowns[skill.skillId] = 0;
            }
        }

        public Animator Animator => animator;

        public bool IsSkillReady(SkillDefinition skill)
        {
            return !SkillCooldowns.TryGetValue(skill.skillId, out int cd) || cd <= 0;
        }

        public void PutSkillOnCooldown(SkillDefinition skill)
        {
            SkillCooldowns[skill.skillId] = skill.cooldown;
        }

        public void TickCooldowns()
        {
            var keys = new List<string>(SkillCooldowns.Keys);
            foreach (var key in keys)
            {
                if (SkillCooldowns[key] > 0)
                    SkillCooldowns[key]--;
            }
        }
    }
}
