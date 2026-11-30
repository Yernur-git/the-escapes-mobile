using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    [SerializeField] HitStop hitStop;

    public void SetPaused(bool paused)
    {
        hitStop.Cancel(false);
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        MusicManager.Instance.SetPaused(paused);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void Restart()
    {
        hitStop.Cancel(false);
        Time.timeScale = 1f;
        MusicManager.Instance.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToMenu()
    {
        hitStop.Cancel(false);
        Time.timeScale = 1f;
        MusicManager.Instance.SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }
}
