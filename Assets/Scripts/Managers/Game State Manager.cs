using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    [SerializeField] private GameStateEvent gameStateEvent;
    [SerializeField] private GameState mainMenuState;
    [SerializeField] private GameState gameplayState;
    [SerializeField] private GameState pauseState;
    [SerializeField] private GameState optionsState;
    [SerializeField] private GameState gameOverState;
    [SerializeField] private GameState winnerState;

    [SerializeField] private GameState currentState;
    [SerializeField] private GameState lastState;
    public static GameStateManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    #region Game State logic
    public void ChangeGameState(GameState newState)
    {
        if (currentState != null)
        {
            currentState.ExitState();
            lastState = currentState;
        }

        currentState = newState;
        currentState.EnterState();
    }

    public void SwitchToGameplay()
    {
        ChangeGameState(gameplayState);
    }

    public void SwitchToMenu()
    {
        ChangeGameState(mainMenuState);
    }

    public void SwitchToPause()
    {
        ChangeGameState(pauseState);
    }

    public void SwitchToOptions()
    {
        ChangeGameState(optionsState);
    }

    public void SwitchToGameOver()
    {
        ChangeGameState(gameOverState);
    }
    public void SwitchToWinner()
    {
        ChangeGameState(winnerState);
    }

    public void SwitchToLastState()
    {
        ChangeGameState(lastState);
    }

    public void RecallState()
    {
        if (currentState != null)
        {
            currentState.EnterState();
        }
    }

    public void HandlePause()
    {
        if (currentState == gameplayState)
        {
            SwitchToPause();
            return;
        }
        else if (currentState == pauseState)
        {
            SwitchToGameplay();
            return;
        }
    }

    #endregion

    private void OnEnable()
    {
        gameStateEvent.onSwitchToMenu += SwitchToMenu;
        gameStateEvent.onSwitchToGameplay += SwitchToGameplay;
        gameStateEvent.onSwitchToPause += SwitchToPause;
        gameStateEvent.onSwitchToOptions += SwitchToOptions;
        gameStateEvent.onSwitchToGameOver += SwitchToGameOver;
        gameStateEvent.onSwitchToWinner += SwitchToWinner;
        gameStateEvent.onSwitchToLastState += SwitchToLastState;
        gameStateEvent.onRecallState += RecallState;
    }

    private void OnDisable()
    {
        gameStateEvent.onSwitchToMenu -= SwitchToMenu;
        gameStateEvent.onSwitchToGameplay -= SwitchToGameplay;
        gameStateEvent.onSwitchToPause -= SwitchToPause;
        gameStateEvent.onSwitchToOptions -= SwitchToOptions;
        gameStateEvent.onSwitchToGameOver -= SwitchToGameOver;
        gameStateEvent.onSwitchToWinner -= SwitchToWinner;
        gameStateEvent.onSwitchToLastState -= SwitchToLastState;
        gameStateEvent.onRecallState -= RecallState;
    }
}
