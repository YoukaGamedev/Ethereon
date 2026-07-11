using UnityEngine;

namespace Ethereon.VisualNovel
{
    [System.Serializable]
    public class VNLine
    {
        public string speakerName;
        [TextArea(2, 5)] public string text;
        public Sprite leftCharacterSprite;
        public Sprite rightCharacterSprite;
        public AudioClip voiceClip;
        public AudioClip sfxClip;
        public Sprite backgroundOverride;
    }
}
