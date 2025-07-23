using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class MissionButton : MonoBehaviour {
        private Text _titleText;
        private MissionSO _missionData;
        private MissionListManager _listManager;

        public void Setup(MissionSO missionData, MissionListManager listManager) {
            _missionData = missionData;
            _listManager = listManager;
            _titleText = GetComponentInChildren<Text>();
            _titleText.text = missionData.missionTitle;
        }

        public void OnClick() {
            _listManager.ShowMissionDetails(_missionData);
        }
    }
}
