using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class PrisonExit : MonoBehaviour
{
    [SerializeField] LevelResult result;
    [SerializeField] TextMesh marker;
    [SerializeField] SpriteRenderer sign;
    Text objective;
    string levelKey;

    public bool HasKey { get; private set; }

    public void Configure(string title, Text label)
    {
        levelKey = title;
        objective = label;
        HasKey = false;
        Refresh();
    }

    public bool Unlock()
    {
        if (HasKey || result.IsFinished) return false;
        HasKey = true;
        Refresh();
        return true;
    }

    void Refresh()
    {
        objective.text = GameText.Get(HasKey ? "objective_open" : "objective_locked", GameText.Get(levelKey));
        marker.text = GameText.Get(HasKey ? "exit_open" : "exit_locked");
        sign.color = HasKey ? new Color(.2f,.48f,.3f) : new Color(.55f,.25f,.19f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (HasKey && player != null && player.IsAlive) result.Finish(true);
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
        if (objective != null) Refresh();
    }
}
