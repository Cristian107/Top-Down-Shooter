using System;

public static class ScoreManager
{
    public const int PointsPerEnemyKill = 5;

    public static event Action<int> ScoreChanged;

    public static int Score { get; private set; }

    public static void ResetScore()
    {
        Score = 0;
        ScoreChanged?.Invoke(Score);
    }

    public static void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        Score += amount;
        SciFiDungeon.Core.GameplayStatsManager.Instance?.RecordScore(Score);
        ScoreChanged?.Invoke(Score);
    }
}
