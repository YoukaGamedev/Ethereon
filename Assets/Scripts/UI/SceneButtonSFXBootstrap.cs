using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ethereon.UI
{
    public class SceneButtonSFXBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
                ButtonSFXInjector.EnsureAllInChildren(root.transform);
        }
    }
}
