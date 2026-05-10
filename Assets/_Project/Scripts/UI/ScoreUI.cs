using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private string _format = "Score: {0}";

    private void OnEnable()
    {
        ScoreManager.ScoreChanged += HandleScoreChanged;
        Refresh();
    }

    private void OnDisable()
    {
        ScoreManager.ScoreChanged -= HandleScoreChanged;
    }

    public void Bind(TMP_Text scoreText)
    {
        _scoreText = scoreText;
        Refresh();
    }

    private void HandleScoreChanged(int score)
    {
        SetScore(score);
    }

    private void Refresh()
    {
        SetScore(ScoreManager.Score);
    }

    private void SetScore(int score)
    {
        if (_scoreText != null)
            _scoreText.text = string.Format(_format, score);
    }
}
