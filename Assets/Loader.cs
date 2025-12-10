using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loader : MonoBehaviour
{
    public static Loader Instance;
    public CurrentRunState CurrentRunState;
    public GameState GameState;
    public ScriptableObjects.UISprites UISprites;
    public ScriptableObjects.Balance Balance;
    public const string GAME_FILENAME = "game.json";
    public const string CURRENT_RUN_FILENAME = "slot1.json";
    public const string SAVE_FOLDER_NAME = "SavesDir";
    public int TraitCount = 3;
    public int MaxTraitValue = 4;
    public int TotalIslandCount = 10;
    public bool DemoFinished = false;
    public const bool IS_DEMO = false;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Language.Load();

        LoadState();
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("language") && SteamManager.Initialized)
            Language.Load(Steamworks.SteamApps.GetCurrentGameLanguage());
    }

    private void LoadState()
    {
        GameState = null;
        CurrentRunState = null;

        string path = GetCurrentRunStatePath();
        if (File.Exists(path))
            CurrentRunState = JsonUtility.FromJson<CurrentRunState>(File.ReadAllText(path));
        CurrentRunState ??= new();

        path = GetGameStatePath();
        if (File.Exists(path))
            GameState = JsonUtility.FromJson<GameState>(File.ReadAllText(path));
        GameState ??= new();
    }

    public void LoadGame()
    {
        if (CurrentRunState.LighthouseVisited)
            SceneManager.LoadSceneAsync("Island " + (CurrentRunState.IslandsCompleted + 1));
        else
            SceneManager.LoadSceneAsync("Lighthouse");
    }

    public void NewGame()
    {
        DemoFinished = false;
        GameState ??= new();
        CurrentRunState = new() { InfectionLevel = GameState.LastInfectionLevelSelected };
        SaveGame();
        SceneManager.LoadSceneAsync("Island 1");
    }

    public System.Threading.Tasks.Task SaveGame()
    {
        string savesDir = Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME);
        if (!Directory.Exists(savesDir))
            Directory.CreateDirectory(savesDir);
        if ((File.GetAttributes(savesDir) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
            throw new IOException($"SavesDir folder is not writable: {savesDir}");

        return File.WriteAllTextAsync(GetGameStatePath(), JsonUtility.ToJson(GameState, true));
    }

    public static string GetCurrentRunStatePath()
    {
        return Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME, CURRENT_RUN_FILENAME);
    }

    public static string GetGameStatePath()
    {
        return Path.Combine(Application.persistentDataPath, SAVE_FOLDER_NAME, GAME_FILENAME);
    }

    [Serializable]
    public struct Colors
    {
        public Color32[] colors;
    }
}
