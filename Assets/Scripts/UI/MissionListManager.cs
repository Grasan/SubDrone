using UnityEngine;

namespace UI {
    public class MissionListManager : MonoBehaviour {
        public Transform missionListContainer;
        public GameObject missionButtonPrefab;
        public MissionDetailPanel detailPanel;
        
        public MissionSO[] missions;

        private void Start() {
            PopulateMissionList();
        }

        private void PopulateMissionList() {
            foreach (var mission in missions) {
                var buttonObj = Instantiate(missionButtonPrefab, missionListContainer);
                var button = buttonObj.GetComponent<MissionButton>();
                button.Setup(mission, this);
            }
        }

        public void ShowMissionDetails(MissionSO mission) {
            detailPanel.UpdateDetails(mission);
        }
    }
}
