using UnityEngine;
using UnityEngine.Video;
using Ethereon.Core;

namespace Ethereon.UI
{
    public class SplashScreenController : MonoBehaviour
    {
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private float fallbackDuration = 3f;
        private bool hasTransitioned;

        private void Start()
        {
            if (videoPlayer != null)
            {
                videoPlayer.loopPointReached += _ => GoToMainMenu();
                videoPlayer.Play();
            }
            else
            {
                Invoke(nameof(GoToMainMenu), fallbackDuration);
            }
        }

        private void Update()
        {
            if (!hasTransitioned && Input.anyKeyDown)
                GoToMainMenu();
        }

        private void GoToMainMenu()
        {
            if (hasTransitioned) return;
            hasTransitioned = true;
            GameManager.Instance.LoadScene(SceneNames.MainMenu);
        }
    }
}
