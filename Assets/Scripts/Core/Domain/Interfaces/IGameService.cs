using System;

public interface IGameService
{
    GameStateMachine StateMachine { get; }

    event Action<int> OnScoreChanged;
    event Action<int> OnLivesChanged;
    event Action<float> OnTimeChanged;
    event Action<int, int> OnGameOver;

    int Lives { get; }
    float TimeRemaining { get; }

    void StartSession(int startLives, float duration);
    void AddScore(int value);
    void LoseLife();
    void TickTime(float deltaTime);
    void ResetGame();
    void GameOver();
}
