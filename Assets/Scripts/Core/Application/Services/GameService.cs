using System;

public class GameService : IGameService
{
    public GameStateMachine StateMachine { get; private set; }
    private readonly ScoreUseCase scoreUseCase;
    private readonly ISaveSystem saveSystem;

    public int Lives { get; private set; }
    public float TimeRemaining { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<float> OnTimeChanged;
    public event Action<int, int> OnGameOver;

    public GameService(ScoreUseCase scoreUseCase, ISaveSystem saveSystem)
    {
        this.scoreUseCase = scoreUseCase;
        this.saveSystem = saveSystem;
        this.scoreUseCase.OnScoreChanged += (score) => OnScoreChanged?.Invoke(score);
    }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    public void StartSession(int startLives, float duration)
    {
        Lives = startLives;
        TimeRemaining = duration;
        scoreUseCase.Reset();
        OnLivesChanged?.Invoke(Lives);
        OnTimeChanged?.Invoke(TimeRemaining);
    }

    public void AddScore(int value)
    {
        scoreUseCase.AddScore(value);
    }

    public void LoseLife()
    {
        if (Lives <= 0) return;
        Lives--;
        OnLivesChanged?.Invoke(Lives);
        if (Lives <= 0)
        {
            GameOver();
        }
    }

    public void TickTime(float deltaTime)
    {
        if (StateMachine == null || StateMachine.CurrentStateType != GameStateType.Playing) return;
        if (TimeRemaining <= 0f) return;

        TimeRemaining -= deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            OnTimeChanged?.Invoke(TimeRemaining);
            GameOver();
            return;
        }
        OnTimeChanged?.Invoke(TimeRemaining);
    }

    public void ResetGame()
    {
        scoreUseCase.Reset();
    }

    public void GameOver()
    {
        if (StateMachine != null && StateMachine.CurrentStateType == GameStateType.GameOver) return;

        int current = scoreUseCase.GetCurrentScore();
        int high = scoreUseCase.GetHighScore();
        saveSystem.SaveHighScore(high);
        OnGameOver?.Invoke(current, high);
        StateMachine?.ChangeState(GameStateType.GameOver);
    }
}
