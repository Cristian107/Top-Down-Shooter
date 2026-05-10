using UnityEngine;

namespace SciFiDungeon.Core
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string _missionSelectSceneName = "MissionSelect";
        [SerializeField] private string _testArenaSceneName = "TestArena";

        public void StartNewGame()
        {
            AudioManager.Instance?.PlayButtonClick();
            LevelManager.Instance?.LoadLevelBySceneName(_missionSelectSceneName);
        }

        public void OpenTestArena()
        {
            AudioManager.Instance?.PlayButtonClick();
            LevelManager.Instance?.LoadLevelBySceneName(_testArenaSceneName);
        }

        public void ResumeGame()
        {
            AudioManager.Instance?.PlayButtonClick();
            GameManager.Instance?.ResumeGame();
        }

        public void ReturnToMainMenu()
        {
            AudioManager.Instance?.PlayButtonBack();
            GameManager.Instance?.ReturnToMainMenu();
        }

        public void QuitGame()
        {
            AudioManager.Instance?.PlayButtonBack();
            GameManager.Instance?.QuitGame();
        }
    }
}
