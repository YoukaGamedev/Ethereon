using UnityEngine;
using UnityEngine.UI;

namespace Ethereon.UI
{
    public static class ButtonSFXInjector
    {
        public static void Ensure(Button button)
        {
            if (button == null) return;
            if (button.GetComponent<ButtonSFX>() == null)
                button.gameObject.AddComponent<ButtonSFX>();
        }

        public static void EnsureAllInChildren(Transform root)
        {
            if (root == null) return;
            var buttons = root.GetComponentsInChildren<Button>(true);
            foreach (var button in buttons)
                Ensure(button);
        }
    }
}
