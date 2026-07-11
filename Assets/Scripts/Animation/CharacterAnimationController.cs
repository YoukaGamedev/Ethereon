using UnityEngine;
using Ethereon.Core;
using Ethereon.Battle;

namespace Ethereon.Animation
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationController : MonoBehaviour
    {
        private static readonly int AttackTrigger = Animator.StringToHash("Attack");
        private static readonly int HitTrigger = Animator.StringToHash("Hit");
        private static readonly int DeathTrigger = Animator.StringToHash("Death");
        private static readonly int IdleState = Animator.StringToHash("Idle");

        [SerializeField] private BattleUnit ownerUnit;
        private Animator animator;
        private bool isLockedAnimation;

        private void Awake()
        {
            animator = GetComponent<Animator>();
        }

        private void OnEnable()
        {
            EventBus.OnAttack += HandleAttack;
            EventBus.OnTakeDamage += HandleTakeDamage;
            EventBus.OnDeath += HandleDeath;
        }

        private void OnDisable()
        {
            EventBus.OnAttack -= HandleAttack;
            EventBus.OnTakeDamage -= HandleTakeDamage;
            EventBus.OnDeath -= HandleDeath;
        }

        private void HandleAttack(BattleCharacterRef attacker, BattleCharacterRef target, string skillId)
        {
            if (!ReferenceEquals(attacker, ownerUnit) || isLockedAnimation) return;
            PlayLocked(AttackTrigger);
        }

        private void HandleTakeDamage(BattleCharacterRef target, int amount)
        {
            if (!ReferenceEquals(target, ownerUnit) || isLockedAnimation) return;
            PlayLocked(HitTrigger);
        }

        private void HandleDeath(BattleCharacterRef character)
        {
            if (!ReferenceEquals(character, ownerUnit)) return;
            isLockedAnimation = true;
            animator.SetTrigger(DeathTrigger);
        }

        private void PlayLocked(int trigger)
        {
            isLockedAnimation = true;
            animator.SetTrigger(trigger);
        }

        public void OnAnimationEventComplete()
        {
            isLockedAnimation = false;
            animator.CrossFade(IdleState, 0.15f);
        }
    }
}
