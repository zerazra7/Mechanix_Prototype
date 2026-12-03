using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class SaveData
{
    public string currentLevel;
    public int totalDeaths;
}

/// <summary>
/// Small JSON save stored in PlayerPrefs (works on desktop and WebGL).
/// Any scene whose name starts with "level_" is saved automatically when it loads,
/// so "Load Game" always returns the player to the last level they reached.
/// </summary>
public static class SaveSystem
{
    const string SaveKey = "Mechanix_Save";
    public const string LevelPrefix = "level_";

    static SaveData cache;

    public static bool HasSave => !string.IsNullOrEmpty(Load().currentLevel);

    public static SaveData Load()
    {
        if (cache != null) return cache;

        if (PlayerPrefs.HasKey(SaveKey))
        {
            try { cache = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey)); }
            catch (System.ArgumentException) { Debug.LogWarning("Save data was corrupted, starting fresh."); }
        }
        return cache ??= new SaveData();
    }

    public static void Save(SaveData data)
    {
        cache = data;
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public static void SetCurrentLevel(string sceneName)
    {
        SaveData data = Load();
        if (data.currentLevel == sceneName) return;
        data.currentLevel = sceneName;
        Save(data);
    }

    public static void RegisterDeath()
    {
        SaveData data = Load();
        data.totalDeaths++;
        Save(data);
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
        cache = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        cache = null; // static state survives play mode when domain reload is disabled
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.StartsWith(LevelPrefix))
            SetCurrentLevel(scene.name);
    }
}
