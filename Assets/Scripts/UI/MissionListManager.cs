using System;
using UI;
using UnityEngine;

namespace SubDrone {
    public class MissionListManager : MonoBehaviour {
        public Transform MissionListContainer;
        public GameObject MissionButtonPrefab;
        public MissionDetailPanel DetailPanel;
        
        public MissionSO[] missions;

        private void Start() {
            PopulateMissionList();
        }

        private void PopulateMissionList() {
            foreach (MissionSO mission in missions) {
                GameObject buttonObj = Instantiate(MissionButtonPrefab, MissionListContainer);
                MissionButton button = buttonObj.GetComponent<MissionButton>();
                button.Setup(mission, this);
            }
        }

        public void ShowMissionDetails(MissionSO mission) {
            DetailPanel.UpdateDetails(mission);
        }
    }
}
