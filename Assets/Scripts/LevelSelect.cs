using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    [SerializeField] LevelData[] levels;
    [SerializeField] Button[] buttons;
    [SerializeField] SaveManager saveManager;
    [SerializeField] Button playButton;

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += RefreshLabels;
        RefreshLabels();
        EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= RefreshLabels;
    }

    void RefreshLabels(Locale locale = null)
    {
        for (int i = 0; i < levels.Length; i++)
        {
            bool unlocked = saveManager.Data.unlockedLevels.Contains(i + 1);
            buttons[i].interactable = unlocked;
            buttons[i].GetComponentInChildren<Text>().text = unlocked
                ? GameText.Get("level_open_details", GameText.Get(levels[i].nameKey), levels[i].timeLimit)
                : GameText.Get("level_locked_details", GameText.Get(levels[i].nameKey), i);
        }

    }

    public void PlayLevel(int index)
    {
        if (index < 0 || index >= levels.Length || !saveManager.Data.unlockedLevels.Contains(index + 1)) return;
        GameSession.levelIndex = index;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Prison");
    }

    public void Close()
    {
        gameObject.SetActive(false);
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }
}
