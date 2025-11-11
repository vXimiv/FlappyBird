using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddScore()
    {
        if (currentState != GameState.Playing) return;

        score++;
    
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(score);
        }
    }
    public enum GameState
    {
        Menu,
        Playing,
        GameOver
    }

    private GameState currentState = GameState.Menu;
    private float gameOverTime;
    private float restartCooldown = 0.5f;
    private int score;
    private bool isGameStarted;
    private bool isGameOver;
    [SerializeField] private BirdController bird;
    [SerializeField] private PipeSpawner pipeSpawner;

    void Update()
    {
        // Check for input using new Input System
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool mousePressed = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        bool anyInput = spacePressed || mousePressed;

        // Start game on first input
        if (currentState == GameState.Menu && anyInput)
        {
            StartGame();
        }

        // Restart game on input when game over (with cooldown to prevent accidental restarts)
        if (currentState == GameState.GameOver && anyInput)
        {
            // Check if enough time has passed since game over
            if (Time.time >= gameOverTime + restartCooldown)
            {
                RestartGame();
            }
        }
    }
    public void StartGame()
    {
        // Check if we can start (must be in Menu state)
        bool wasInMenu = (currentState == GameState.Menu);
        if (!wasInMenu && currentState != GameState.GameOver) return;

        SetGameState(GameState.Playing);
        score = 0;
        isGameStarted = true;
        isGameOver = false;

        if (bird != null)
        {
            bird.ResetBird();
        }

        if (pipeSpawner != null)
        {
            pipeSpawner.StartSpawning();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.HideGameOverScreen();
            UIManager.Instance.HideStartText(); // Explicitly hide start text when game starts
            UIManager.Instance.UpdateScore(score);
        }
    }

    private void SetGameState(GameState newState)
    {
       currentState = newState;
    }

    public void GameOver()
    {
        if (currentState != GameState.Playing) return;

        SetGameState(GameState.GameOver);
        isGameOver = true;
        gameOverTime = Time.time; // Record when game over occurred

        if (bird != null)
        {
            bird.Die();
        }

        if (pipeSpawner != null)
        {
            pipeSpawner.StopSpawning();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOverScreen(score);
        }
    }

    public void RestartGame()
    {
        if (currentState != GameState.GameOver) return;

        // Clear all pipes and score zones
        if (pipeSpawner != null) {
            pipeSpawner.ClearPipes();
            pipeSpawner.ClearScoreZones();
        }

        // Reset bird position and state
        if (bird != null) {
            bird.transform.position = new Vector3(-1.5f, 0);
            bird.ResetBird();
        }

        // Reset game state to Menu first, then start game
        SetGameState(GameState.Menu);
        score = 0;
        isGameStarted = false;
        isGameOver = false;
        gameOverTime = 0f; // Reset cooldown timer

        // Now start the game
        StartGame();
    }
}