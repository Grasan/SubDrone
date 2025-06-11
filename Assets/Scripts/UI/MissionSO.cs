using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI {
    [CreateAssetMenu(fileName = "newMission", menuName = "Missions/New Mission")]
    public class MissionSO : ScriptableObject {
        public string missionTitle;
        [TextArea] public string missionDescription;
        //public Sprite missionImage;   Might be handy
        public string sceneName;
    }
}