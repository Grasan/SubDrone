using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI {
    public class MissionSelect : MonoBehaviour {
        [SerializeField] private VisualTreeAsset missionSelectUXML;
        [SerializeField] private VisualTreeAsset missionButtonTemplate;
        [SerializeField] private List<MissionSO> missions;

        private ScrollView _missionList;
        private Label _missionTitle;
        private Label _missionDescription;

        private void Awake() {
            var root = missionSelectUXML.CloneTree();
            var uiDoc = GetComponent<UIDocument>();
            uiDoc.rootVisualElement.Add(root);
            
            _missionList = root.Q<ScrollView>("MissionListView");
            if (_missionList == null) 
                Debug.LogWarning("MissionList is null");
            _missionTitle = root.Q<Label>("MissionTitleLabel");
            if (_missionTitle == null) 
                Debug.LogWarning("MissionTitle is null");
            _missionDescription = root.Q<Label>("MissionDetailsLabel");
            if (_missionDescription == null) 
                Debug.LogWarning("MissionDescription is null");

            foreach (var mission in missions) {
                var buttomElement = missionButtonTemplate.CloneTree();
                var button = buttomElement.Q<Button>("MissionButton");

                button.text = mission.missionTitle;
                button.clicked += () => ShowMissionDetails(mission);
                
                _missionList.Add(buttomElement);
            }
        }

        private void ShowMissionDetails(MissionSO mission) {
            _missionTitle.text = mission.missionTitle;
            _missionDescription.text = mission.missionDescription;
        }
    }
}
