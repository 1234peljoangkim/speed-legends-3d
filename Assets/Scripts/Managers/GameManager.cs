using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Names (Add to Build Profiles)")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private string garageScene = "Garage";
    [SerializeField] private string raceTrackScene = "RaceTrack";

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

    public void LoadMainMenu() => LoadSceneSafe(mainMenuScene);
    public void LoadGarage() => LoadSceneSafe(garageScene);
    public void LoadRaceTrack() => LoadSceneSafe(raceTrackScene);

    public void QuitGame()
    {
        Application.Quit();
    }

    private static void LoadSceneSafe(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName)) return;
        SceneManager.LoadScene(sceneName);
    }
}
