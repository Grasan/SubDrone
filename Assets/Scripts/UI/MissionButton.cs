using UI;
using UnityEngine;
using UnityEngine.UI;

namespace SubDrone {
    public class MissionButton : MonoBehaviour {
        private Text titleText;
        private MissionSO _missionData;
        private MissionListManager _listManager;

        public void Setup(MissionSO missionData, MissionListManager listManager) {
            _missionData = missionData;
            _listManager = listManager;
            titleText = titleText.GetComponentInChildren<Text>();
            titleText.text = missionData.missionTitle;
        }

        public void OnClick() {
            _listManager.ShowMissionDetails(_missionData);
        }
    }
}
