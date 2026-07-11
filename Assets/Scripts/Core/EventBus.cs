using System;

namespace Ethereon.Core
{
    public static class EventBus
    {
        public static event Action<BattleCharacterRef> OnTurnStart;
        public static event Action<BattleCharacterRef, BattleCharacterRef, string> OnAttack;
        public static event Action<BattleCharacterRef, int> OnTakeDamage;
        public static event Action<BattleCharacterRef> OnDeath;
        public static event Action<BattleCharacterRef> OnHeal;
        public static event Action<bool> OnBattleEnd;

        public static void RaiseTurnStart(BattleCharacterRef character) => OnTurnStart?.Invoke(character);
        public static void RaiseAttack(BattleCharacterRef attacker, BattleCharacterRef target, string skillId) => OnAttack?.Invoke(attacker, target, skillId);
        public static void RaiseTakeDamage(BattleCharacterRef target, int amount) => OnTakeDamage?.Invoke(target, amount);
        public static void RaiseDeath(BattleCharacterRef character) => OnDeath?.Invoke(character);
        public static void RaiseHeal(BattleCharacterRef character) => OnHeal?.Invoke(character);
        public static void RaiseBattleEnd(bool playerWon) => OnBattleEnd?.Invoke(playerWon);

        public static void Clear()
        {
            OnTurnStart = null;
            OnAttack = null;
            OnTakeDamage = null;
            OnDeath = null;
            OnHeal = null;
            OnBattleEnd = null;
        }
    }

    public interface BattleCharacterRef
    {
        string DisplayName { get; }
        bool IsPlayerSide { get; }
        CharacterStats Stats { get; }
    }
}
