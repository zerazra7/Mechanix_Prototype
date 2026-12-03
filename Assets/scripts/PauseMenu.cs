using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Esc (keyboard) / Start (gamepad) toggles the pause panel and freezes time.
/// Wire the panel's buttons to Resume(), LoadMainMenu() and QuitGame().
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] string mainMenuScene = "mainMenu";

    public static bool IsPaused { get; private set; }

    InputAction pauseAction;

    void Awake()
    {
        pauseAction = new InputAction("Pause", InputActionType.Button);
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");
    }

    void OnEnable()
    {
        pauseAction.performed += OnPausePressed;
        pauseAction.Enable();
    }

    void OnDisable()
    {
        pauseAction.performed -= OnPausePressed;
        pauseAction.Disable();
    }

    void Start() => SetPaused(false);

    void OnDestroy()
    {
        // Never leave the game frozen when this scene unloads.
        if (IsPaused) SetPaused(false);
        pauseAction?.Dispose();
    }

    void OnPausePressed(InputAction.CallbackContext _) => SetPaused(!IsPaused);

    public void Resume() => SetPaused(false);

    public void LoadMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene(mainMenuScene);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel != null) pausePanel.SetActive(paused);
    }
}
