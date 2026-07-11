using System.Collections.Generic;
using UnityEngine;

namespace Ethereon.VisualNovel
{
    [CreateAssetMenu(fileName = "NewVNScript", menuName = "Ethereon/VN Script")]
    public class VNScript : ScriptableObject
    {
        public string sceneTitle;
        public List<VNLine> lines = new List<VNLine>();
        public string nextSceneName = Core.SceneNames.Battle;
    }
}
