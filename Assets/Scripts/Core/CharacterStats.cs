using System;
using UnityEngine;

namespace Ethereon.Core
{
    [Serializable]
    public class CharacterStats
    {
        [SerializeField] private int maxHP = 100;
        [SerializeField] private int atk = 10;
        [SerializeField] private int def = 5;
        [SerializeField] private int spd = 10;

        public int MaxHP => maxHP;
        public int CurrentHP { get; private set; }
        public int ATK => atk;
        public int DEF => def;
        public int SPD => spd;

        public bool IsDead => CurrentHP <= 0;
        public float HPPercent => Mathf.Clamp01((float)CurrentHP / Mathf.Max(1, maxHP));

        public CharacterStats(int maxHP, int atk, int def, int spd)
        {
            this.maxHP = maxHP;
            this.atk = atk;
            this.def = def;
            this.spd = spd;
            CurrentHP = maxHP;
        }

        public CharacterStats Clone()
        {
            return new CharacterStats(maxHP, atk, def, spd);
        }

        public int ApplyDamage(int rawDamage)
        {
            int mitigated = Mathf.Max(1, rawDamage - def);
            CurrentHP = Mathf.Max(0, CurrentHP - mitigated);
            return mitigated;
        }

        public void ApplyHeal(int amount)
        {
            CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        }

        public void ResetToFull()
        {
            CurrentHP = maxHP;
        }

        public void ModifyATK(int delta) => atk = Mathf.Max(0, atk + delta);
        public void ModifyDEF(int delta) => def = Mathf.Max(0, def + delta);
        public void ModifySPD(int delta) => spd = Mathf.Max(1, spd + delta);
    }
}
