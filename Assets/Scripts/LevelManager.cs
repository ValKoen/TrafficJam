using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Alle Levels in Reihenfolge")]
    [SerializeField] private LevelData[] allLevels;

    // Laufzeit-Daten
    public LevelData CurrentLevel { get; private set; }
    public int VehiclesCompleted { get; private set; }
    public int AccidentCount { get; private set; }
    public float ElapsedTime { get; private set; }

    private bool levelRunning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!levelRunning) return;

        ElapsedTime += Time.deltaTime;

        // Zeitlimit prüfen
        if (CurrentLevel.timeLimitSeconds > 0 &&
            ElapsedTime >= CurrentLevel.timeLimitSeconds)
        {
            EndLevel();
        }
    }


    // ─── Level starten ───────────────────────────────────

    public void LoadLevel(int index)
    {
        if (index < 0 || index >= allLevels.Length)
        {
            Debug.LogWarning("Ungültiger Level-Index");
            return;
        }

        CurrentLevel = allLevels[index];
        StartCoroutine(LoadLevelAsync(CurrentLevel.sceneName));
    }

    private IEnumerator LoadLevelAsync(string sceneName)
    {
        GameManager.Instance.SetState(GameManager.GameState.Loading);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone)
        {
            yield return null;
        }

        ResetLevelData();
        GameManager.Instance.SetState(GameManager.GameState.Playing);
        levelRunning = true;
    }

    private void ResetLevelData()
    {
        VehiclesCompleted = 0;
        AccidentCount = 0;
        ElapsedTime = 0f;
    }


    // ─── Laufzeit-Events ─────────────────────────────────

    public void OnVehicleCompleted()
    {
        VehiclesCompleted++;

        // Fahrzeugziel erreicht?
        if (VehiclesCompleted >= CurrentLevel.targetVehicleCount)
        {
            EndLevel();
        }
    }

    public void OnAccident()
    {
        AccidentCount++;
        Debug.Log($"Unfall! Gesamt: {AccidentCount}");

        if (AccidentCount > CurrentLevel.maxAccidents)
        {
            GameManager.Instance.EndGame();
        }
    }


    // ─── Level beenden & bewerten ─────────────────────────

    public void EndLevel()
    {
        levelRunning = false;
        int stars = CalculateStars();
        Debug.Log($"Level beendet! Sterne: {stars}");

        // später: UIManager.Instance.ShowEndScreen(stars);
        GameManager.Instance.SetState(GameManager.GameState.GameOver);
    }

    private int CalculateStars()
    {
        if (AccidentCount > CurrentLevel.maxAccidents)
            return 0;

        float flowRate = VehiclesCompleted / Mathf.Max(ElapsedTime, 1f);

        if (flowRate >= CurrentLevel.threeStarMinFlow) return 3;
        if (flowRate >= CurrentLevel.twoStarMinFlow) return 2;
        return 1;
    }


    // ─── Hilfsmethoden ───────────────────────────────────

    public void RestartLevel()
    {
        LoadLevel(CurrentLevel.levelIndex);
    }

    public void LoadNextLevel()
    {
        LoadLevel(CurrentLevel.levelIndex + 1);
    }
}
