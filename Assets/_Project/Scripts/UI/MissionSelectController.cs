using UnityEngine;

namespace SciFiDungeon.Core
{
    public class MissionSelectController : MonoBehaviour
    {
        [SerializeField] private string _levelOneSceneName = "Level_01_CrystalCaves";
        [SerializeField] private string _levelTwoSceneName = "Level_02_CaveBridge";
        [SerializeField] private string _mainMenuSceneName = "MainMenu";

        public void LoadLevelOne()
        {
            AudioManager.Instance?.PlayButtonClick();
            ScoreManager.ResetScore();
            LevelManager.Instance?.LoadLevelBySceneName(_levelOneSceneName);
        }

        public void LoadLevelTwo()
        {
            AudioManager.Instance?.PlayButtonClick();
            ScoreManager.ResetScore();
            LevelManager.Instance?.LoadLevelBySceneName(_levelTwoSceneName);
        }

        public void BackToMainMenu()
        {
            AudioManager.Instance?.PlayButtonBack();
            LevelManager.Instance?.LoadLevelBySceneName(_mainMenuSceneName);
        }
    }
}
