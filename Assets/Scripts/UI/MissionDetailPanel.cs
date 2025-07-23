using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class MissionDetailPanel : MonoBehaviour {
        public Text titleText;
        public Text descriptionText;
        
        private MissionSO _selectedMission;

        public void UpdateDetails(MissionSO mission) {
            _selectedMission = mission;
            titleText.text = _selectedMission.missionTitle;
            descriptionText.text = _selectedMission.missionDescription;
        }
    }
}
