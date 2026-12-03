using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// End-of-level trigger. Loads <see cref="nextScene"/>, or the next scene in
/// Build Settings if left empty, or the main menu after the last level.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelExit : MonoBehaviour
{
    [Tooltip("Scene to load. Leave empty to use the next scene in Build Settings.")]
    public string nextScene;
    public string mainMenuScene = "mainMenu";
    public float loadDelay = 0.5f;

    bool triggered;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();
        if (player == null || player.IsDead) return;

        triggered = true;
        player.GetComponent<playerMovement>().SetInputEnabled(false);
        StartCoroutine(LoadNext());
    }

    IEnumerator LoadNext()
    {
        yield return new WaitForSeconds(loadDelay);

        if (!string.IsNullOrEmpty(nextScene))
        {
            SceneManager.LoadScene(nextScene);
            yield break;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(mainMenuScene);
    }
}
