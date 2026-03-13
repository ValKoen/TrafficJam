using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Kreuzungsspiel/LevelData")]
public class LevelData : ScriptableObject
{
    [Header("Allgemein")]
    public string levelName;
    public string sceneName;        // Name der Unity-Scene
    public int levelIndex;

    [Header("Ziele")]
    public int targetVehicleCount;  // Fahrzeuge die durchkommen müssen
    public float timeLimitSeconds;  // 0 = kein Limit
    public int maxAccidents;        // Erlaubte Unfälle (meist 0)

    [Header("Sterne-Schwellwerte")]
    public float threeStarMinFlow;  // Mindest-Durchsatz für 3 Sterne
    public float twoStarMinFlow;    // Mindest-Durchsatz für 2 Sterne

    [Header("Freischaltungen")]
    public bool hasTrafficLights;
    public bool hasLaneEditor;
    public bool hasAutomation;
}