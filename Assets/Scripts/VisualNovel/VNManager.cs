using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Ethereon.Core;

namespace Ethereon.VisualNovel
{
    public class VNManager : MonoBehaviour
    {
        [SerializeField] private VNScript script;
        [SerializeField] private Text speakerLabel;
        [SerializeField] private Text dialogueLabel;
        [SerializeField] private Image leftCharacterImage;
        [SerializeField] private Image rightCharacterImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button fastForwardButton;
        [SerializeField] private Button autoButton;
        [SerializeField] private Button historyButton;
        [SerializeField] private GameObject historyPanel;
        [SerializeField] private VNHistoryUI historyUI;

        [SerializeField] private float typeSpeed = 0.02f;
        [SerializeField] private float fastForwardSpeed = 0.002f;
        [SerializeField] private float autoAdvanceDelay = 1.5f;

        private int currentIndex = -1;
        private bool isTyping;
        private bool isFastForward;
        private bool isAuto;
        private Coroutine typeRoutine;
        private Coroutine autoRoutine;
        private readonly List<VNLine> historyLines = new List<VNLine>();

        private void Start()
        {
            nextButton.onClick.AddListener(OnNextClicked);
            fastForwardButton.onClick.AddListener(ToggleFastForward);
            autoButton.onClick.AddListener(ToggleAuto);
            historyButton.onClick.AddListener(ToggleHistory);
            historyPanel.SetActive(false);
            ShowNextLine();
        }

        private void OnNextClicked()
        {
            if (isTyping)
            {
                CompleteTypingInstantly();
                return;
            }
            ShowNextLine();
        }

        private void ShowNextLine()
        {
            currentIndex++;
            if (currentIndex >= script.lines.Count)
            {
                FinishVN();
                return;
            }

            VNLine line = script.lines[currentIndex];
            historyLines.Add(line);
            historyUI?.Append(line);

            speakerLabel.text = line.speakerName;

            if (line.leftCharacterSprite != null)
            {
                leftCharacterImage.sprite = line.leftCharacterSprite;
                leftCharacterImage.gameObject.SetActive(true);
            }
            if (line.rightCharacterSprite != null)
            {
                rightCharacterImage.sprite = line.rightCharacterSprite;
                rightCharacterImage.gameObject.SetActive(true);
            }
            if (line.backgroundOverride != null)
            {
                backgroundImage.sprite = line.backgroundOverride;
            }

            if (line.voiceClip != null)
                AudioManager.Instance?.PlaySFX(line.voiceClip);
            if (line.sfxClip != null)
                AudioManager.Instance?.PlaySFX(line.sfxClip);

            if (typeRoutine != null) StopCoroutine(typeRoutine);
            typeRoutine = StartCoroutine(TypeText(line.text));
        }

        private IEnumerator TypeText(string fullText)
        {
            isTyping = true;
            dialogueLabel.text = string.Empty;
            float speed = isFastForward ? fastForwardSpeed : typeSpeed;

            foreach (char c in fullText)
            {
                dialogueLabel.text += c;
                yield return new WaitForSeconds(speed);
            }
            isTyping = false;

            if (isAuto)
            {
                if (autoRoutine != null) StopCoroutine(autoRoutine);
                autoRoutine = StartCoroutine(AutoAdvanceRoutine());
            }
        }

        private IEnumerator AutoAdvanceRoutine()
        {
            yield return new WaitForSeconds(autoAdvanceDelay);
            if (isAuto) ShowNextLine();
        }

        private void CompleteTypingInstantly()
        {
            if (typeRoutine != null) StopCoroutine(typeRoutine);
            dialogueLabel.text = script.lines[currentIndex].text;
            isTyping = false;

            if (isAuto)
            {
                if (autoRoutine != null) StopCoroutine(autoRoutine);
                autoRoutine = StartCoroutine(AutoAdvanceRoutine());
            }
        }

        private void ToggleFastForward()
        {
            isFastForward = !isFastForward;
        }

        private void ToggleAuto()
        {
            isAuto = !isAuto;
            if (!isAuto && autoRoutine != null)
                StopCoroutine(autoRoutine);
            else if (isAuto && !isTyping)
                autoRoutine = StartCoroutine(AutoAdvanceRoutine());
        }

        private void ToggleHistory()
        {
            historyPanel.SetActive(!historyPanel.activeSelf);
        }

        private void FinishVN()
        {
            GameManager.Instance.LoadScene(string.IsNullOrEmpty(script.nextSceneName) ? SceneNames.Battle : script.nextSceneName);
        }
    }
}
