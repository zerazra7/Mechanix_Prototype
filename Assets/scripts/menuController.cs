using UnityEngine;
using UnityEngine.SceneManagement;

public class menuController : MonoBehaviour
{
    [Header("Levels To Load")]
    public string _newGameLevel = "level_1";
    public string levelToLoad;
    [SerializeField] private GameObject noSaveGameDialog = null;

    void Start()
    {
        // Coming back from a paused game must not leave time frozen.
        Time.timeScale = 1f;
    }

    public void NewGameDialogYes()
    {
        SaveSystem.DeleteSave();
        SceneManager.LoadScene(_newGameLevel);
    }

    public void LoadGameDialogYes()
    {
        levelToLoad = SaveSystem.Load().currentLevel;

        if (SaveSystem.HasSave && Application.CanStreamedLevelBeLoaded(levelToLoad))
        {
            SceneManager.LoadScene(levelToLoad);
        }
        else if (noSaveGameDialog != null)
        {
            noSaveGameDialog.SetActive(true);
        }
    }

    public void ExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
