using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Ethereon.Core;
using Ethereon.Battle;

namespace Ethereon.PostProcessing
{
    [RequireComponent(typeof(Volume))]
    public class PostProcessController : MonoBehaviour
    {
        public static PostProcessController Instance { get; private set; }

        [Header("Thresholds")]
        [SerializeField] private float lowHPThreshold = 0.3f;
        [SerializeField] private float transitionSpeed = 4f;

        [Header("Bloom Pulse")]
        [SerializeField] private float bloomPulseAmount = 2.5f;
        [SerializeField] private float bloomPulseDuration = 0.25f;

        [Header("Damage Flash")]
        [SerializeField] private Color damageFlashColor = new Color(0.6f, 0f, 0f, 1f);
        [SerializeField] private float damageFlashDuration = 0.2f;

        [SerializeField] private BattleUnit trackedPlayerUnit;

        private Volume volume;
        private Bloom bloom;
        private ColorAdjustments colorAdjustments;
        private Vignette vignette;

        private float baseBloomIntensity;
        private float baseSaturation;
        private float baseVignetteIntensity;

        private Coroutine bloomRoutine;
        private Coroutine flashRoutine;
        private Coroutine lowHpRoutine;

        private void Awake()
        {
            Instance = this;
            volume = GetComponent<Volume>();
            volume.profile.TryGet(out bloom);
            volume.profile.TryGet(out colorAdjustments);
            volume.profile.TryGet(out vignette);

            if (bloom != null) baseBloomIntensity = bloom.intensity.value;
            if (colorAdjustments != null) baseSaturation = colorAdjustments.saturation.value;
            if (vignette != null) baseVignetteIntensity = vignette.intensity.value;
        }

        private void OnEnable()
        {
            EventBus.OnAttack += HandleAttack;
            EventBus.OnTakeDamage += HandleTakeDamage;
        }

        private void OnDisable()
        {
            EventBus.OnAttack -= HandleAttack;
            EventBus.OnTakeDamage -= HandleTakeDamage;
        }

        private void Update()
        {
            if (trackedPlayerUnit == null || trackedPlayerUnit.Stats == null) return;
            UpdateLowHPState(trackedPlayerUnit.Stats.HPPercent);
        }

        public void SetTrackedPlayerUnit(BattleUnit unit)
        {
            trackedPlayerUnit = unit;
        }

        private void HandleAttack(BattleCharacterRef attacker, BattleCharacterRef target, string skillId)
        {
            PulseBloom();
        }

        private void HandleTakeDamage(BattleCharacterRef target, int amount)
        {
            if (trackedPlayerUnit != null && ReferenceEquals(target, trackedPlayerUnit))
                ScreenFlash();
        }

        private void UpdateLowHPState(float hpPercent)
        {
            bool isLow = hpPercent <= lowHPThreshold;
            float targetSaturation = isLow ? -60f : baseSaturation;
            float targetVignette = isLow ? baseVignetteIntensity + 0.25f : baseVignetteIntensity;

            if (colorAdjustments != null)
                colorAdjustments.saturation.value = Mathf.Lerp(colorAdjustments.saturation.value, targetSaturation, Time.deltaTime * transitionSpeed);

            if (vignette != null)
                vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, targetVignette, Time.deltaTime * transitionSpeed);
        }

        public void PulseBloom()
        {
            if (bloom == null) return;
            if (bloomRoutine != null) StopCoroutine(bloomRoutine);
            bloomRoutine = StartCoroutine(BloomPulseRoutine());
        }

        private IEnumerator BloomPulseRoutine()
        {
            float t = 0f;
            float peak = baseBloomIntensity + bloomPulseAmount;
            while (t < bloomPulseDuration)
            {
                t += Time.deltaTime;
                float normalized = t / bloomPulseDuration;
                bloom.intensity.value = Mathf.Lerp(peak, baseBloomIntensity, normalized);
                yield return null;
            }
            bloom.intensity.value = baseBloomIntensity;
        }

        public void ScreenFlash()
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(FlashRoutine());
        }

        private IEnumerator FlashRoutine()
        {
            if (colorAdjustments == null) yield break;
            Color baseFilter = colorAdjustments.colorFilter.value;
            colorAdjustments.colorFilter.value = damageFlashColor;

            float t = 0f;
            while (t < damageFlashDuration)
            {
                t += Time.deltaTime;
                colorAdjustments.colorFilter.value = Color.Lerp(damageFlashColor, baseFilter, t / damageFlashDuration);
                yield return null;
            }
            colorAdjustments.colorFilter.value = baseFilter;
        }
    }
}
