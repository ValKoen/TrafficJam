using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Spielzustände
    public enum GameState
    {
        Loading,
        Playing,
        Paused,
        GameOver
    }

    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Doppelte Instanz zerstören
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // Überlebt Szenenwechsel
    }

    private void Start()
    {
        SetState(GameState.Loading);
    }

    // Zustandswechsel zentral steuern
    public void SetState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"GameState: {newState}");

        switch (newState)
        {
            case GameState.Loading:
                // später: Ladescreen anzeigen
                break;
            case GameState.Playing:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                // später: GameOver-Screen anzeigen
                break;
        }
    }

    // Helpers
    public void StartGame() => SetState(GameState.Playing);
    public void PauseGame() => SetState(GameState.Paused);
    public void ResumeGame() => SetState(GameState.Playing);
    public void EndGame() => SetState(GameState.GameOver);
}
