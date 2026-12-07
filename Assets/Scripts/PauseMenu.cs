using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    [SerializeField] HitStop hitStop;
    [SerializeField] LevelResult result;
    bool leaving;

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
        Leave(SceneManager.GetActiveScene().name);
    }

    public void ToMenu()
    {
        Leave("MainMenu");
    }

    void Leave(string scene)
    {
        if (leaving) return;
        leaving = true;
        hitStop.Cancel(false);
        System.Action load = () =>
        {
            if (this == null) return;
            Time.timeScale = 1f;
            MusicManager.Instance.SetPaused(false);
            SceneManager.LoadScene(scene);
        };
        if (result.IsFinished && Ads.Instance != null) Ads.Instance.OnResultsClosed(load);
        else load();
    }
}
