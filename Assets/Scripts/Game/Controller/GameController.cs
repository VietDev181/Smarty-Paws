using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private UIGame uiGame;

    private IGameService gameService;
    private IAudioService audioService;

    public void Initialize(IGameService service, IAudioService audio)
    {
        gameService = service;
        audioService = audio;

        gameService.OnScoreChanged += uiGame.UpdateScore;
        gameService.OnLivesChanged += uiGame.UpdateLives;
        gameService.OnTimeChanged += uiGame.UpdateTime;
        gameService.OnGameOver += HandleGameOver;
    }

    private void Start()
    {
        audioService.PlayGameBGM();
    }

    private void Update()
    {
        if (gameService == null) return;
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing) return;
        gameService.TickTime(Time.deltaTime);
        gameService.StateMachine.Update();
    }

    private void HandleGameOver(int current, int high)
    {
        uiGame.ShowGameOver(current, high);
    }

    private void OnDestroy()
    {
        if (gameService != null)
        {
            gameService.OnScoreChanged -= uiGame.UpdateScore;
            gameService.OnLivesChanged -= uiGame.UpdateLives;
            gameService.OnTimeChanged -= uiGame.UpdateTime;
            gameService.OnGameOver -= HandleGameOver;
        }
    }
}
