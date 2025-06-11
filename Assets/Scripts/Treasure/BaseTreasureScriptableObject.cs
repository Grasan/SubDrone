using UnityEngine;

namespace Treasure { 
    public class BaseTreasureScriptableObject : ScriptableObject {
        public string treasureName;
        public int points;
        public AudioClip obtainSound;
        public GameObject prefab;
    }
}
