using UnityEngine;
using UnityEngine.UI;
using Ethereon.Battle;

namespace Ethereon.UI
{
    public class HPBarWidget : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private Text nameLabel;
        [SerializeField] private Text hpLabel;

        private BattleUnit unit;

        public void Bind(BattleUnit target)
        {
            unit = target;
            if (nameLabel != null)
                nameLabel.text = unit.DisplayName;
            Refresh();
        }

        public void Refresh()
        {
            if (unit == null || slider == null) return;
            slider.value = unit.Stats.HPPercent;
            if (hpLabel != null)
                hpLabel.text = $"{unit.Stats.CurrentHP}/{unit.Stats.MaxHP}";
        }

        public bool IsBoundTo(BattleUnit target) => unit == target;
    }
}
