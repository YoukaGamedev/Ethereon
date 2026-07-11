using System.Collections.Generic;
using UnityEngine;
using Ethereon.Skills;

namespace Ethereon.Data
{
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "Ethereon/Character Definition")]
    public class CharacterDefinition : ScriptableObject
    {
        public string characterId;
        public string displayName;
        [TextArea] public string bio;

        [Header("Base Stats")]
        public int maxHP = 100;
        public int atk = 10;
        public int def = 5;
        public int spd = 10;

        [Header("Visual")]
        public Sprite portrait;
        public Sprite battleSprite;
        public Sprite vnIdleSprite;
        public Sprite vnTalkSprite;
        public RuntimeAnimatorController animatorController;

        [Header("Audio")]
        public AudioClip attackSfx;
        public AudioClip hitSfx;
        public AudioClip voiceBarkClip;

        [Header("Skills (swap freely in Inspector)")]
        public List<SkillDefinition> skills = new List<SkillDefinition>();
    }
}
