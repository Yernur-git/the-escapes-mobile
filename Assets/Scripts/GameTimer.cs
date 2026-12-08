using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    [SerializeField] Text label;
    [SerializeField] LevelResult result;
    float remaining;
    bool running;
    int shownSeconds = -1;

    public bool HasTime => remaining > 0f;

    public void Begin(float timeLimit)
    {
        remaining = timeLimit;
        running = true;
        RefreshLabel();
    }

    void Update()
    {
        if (!running || result.IsFinished) return;
        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        RefreshLabel();
        if (remaining <= 0f)
        {
            running = false;
            result.Finish(false);
        }
    }

    void RefreshLabel()
    {
        int seconds = Mathf.CeilToInt(remaining);
        if (seconds == shownSeconds) return;
        shownSeconds = seconds;
        label.text = GameText.Get("time_remaining", seconds);
    }

    void OnEnable()
    {
        UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
    }

    void OnDisable()
    {
        UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged -= LocaleChanged;
    }

    void LocaleChanged(UnityEngine.Localization.Locale locale)
    {
        shownSeconds = -1;
        RefreshLabel();
    }
}
