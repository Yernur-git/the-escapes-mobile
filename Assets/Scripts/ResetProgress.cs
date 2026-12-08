using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResetProgress : MonoBehaviour
{
    [SerializeField] GameObject confirmPanel;
    [SerializeField] SaveManager saveManager;
    [SerializeField] Text message;
    [SerializeField] Button cancelButton;
    [SerializeField] Button resetButton;
    bool resetFailed;

    public void AskReset()
    {
        resetFailed = false;
        RefreshMessage();
        confirmPanel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(cancelButton.gameObject);
    }

    public void Cancel()
    {
        confirmPanel.SetActive(false);
        EventSystem.current.SetSelectedGameObject(resetButton.gameObject);
    }

    public void ConfirmReset()
    {
        if (!SaveSystem.Delete())
        {
            resetFailed = true;
            RefreshMessage();
            return;
        }
        PlayerPrefs.DeleteKey("guardLabels");
        PlayerPrefs.DeleteKey("touchControls");
        PlayerPrefs.DeleteKey("MusicVol");
        PlayerPrefs.DeleteKey("SFXVol");
        PlayerPrefs.DeleteKey("lang");
        PlayerPrefs.Save();
        MusicManager.Instance.ApplySavedVolumes();
        MusicManager.Instance.SetPaused(false);
        saveManager.ResetToDefaults();
        GameSession.levelIndex = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    void RefreshMessage()
    {
        message.text = resetFailed ? GameText.Get("msg_reset_error") :
            GameText.Get("msg_reset_stats", saveManager.Data.successfulEscapes, saveManager.Data.bestHearts);
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= LocaleChanged;
    }

    void LocaleChanged(Locale locale)
    {
        if (confirmPanel.activeInHierarchy) RefreshMessage();
    }
}
