using UnityEngine;

namespace Core {
    public class PauseMenu : MonoBehaviour {
        public static bool Paused { get; private set; }

        private string _controllerSchema;
        private GameObject _pauseMenuCanvas;

        private void Start() {
            _pauseMenuCanvas = GameObject.Find("PauseMenu");
            if (_pauseMenuCanvas == null) 
                Debug.LogWarning("PauseMenu UI not found");
            
            _pauseMenuCanvas.SetActive(false);
        }

        #region Pausing
        public void TogglePause(string controllerSchema) {
            _controllerSchema = controllerSchema;
            if (Paused)
                Resume();
            else
                Pause();
        }
        private void Resume() {
            Paused = false;
            ClosePauseMenu();
            Time.timeScale = 1f;
        }
        private void Pause() {
            Paused = true;
            OpenPauseMenu();
            Time.timeScale = 0f;
        }
        #endregion

        
        // OBS: Don't use these yet. Still in production!
        public void OpenSettingsMenu() {
            ClosePauseMenu();
            // Open settings here
        }

        private void OpenPauseMenu() {
            _pauseMenuCanvas.SetActive(true);
            if (_controllerSchema.Equals(GameGlobals.KEYBOARD_CONTROL_SCHEMA_TAG))
                Cursor.visible = true;
        }

        private void ClosePauseMenu() {
            _pauseMenuCanvas.SetActive(false);
            Cursor.visible = false;
        }

        public void QuitGame() {
            Application.Quit();
        }
    }
}
