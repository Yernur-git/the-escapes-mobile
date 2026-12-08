using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LanguageMenu : MonoBehaviour
{
    [SerializeField] Button[] buttons;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;
        SelectLocale(PlayerPrefs.GetString("lang", "kk"));
    }

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += Refresh;
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= Refresh;
    }

    public void SelectLocale(string code)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
        if (locale == null) return;
        LocalizationSettings.SelectedLocale = locale;
        PlayerPrefs.SetString("lang", code);
        PlayerPrefs.Save();
        Refresh(locale);
    }

    void Refresh(Locale locale)
    {
        string[] codes = { "kk", "ru", "en" };
        for (int i = 0; i < buttons.Length; i++)
        {
            bool selected = locale.Identifier.Code == codes[i];
            buttons[i].image.color = Color.white;
            var colors = buttons[i].colors;
            colors.normalColor = selected ? new Color(.86f, .68f, .28f) : new Color(.18f, .25f, .2f);
            colors.highlightedColor = selected ? new Color(.94f, .78f, .4f) : new Color(.28f, .36f, .29f);
            colors.selectedColor = colors.highlightedColor;
            buttons[i].colors = colors;
            buttons[i].GetComponentInChildren<Text>().color = selected ? new Color(.09f, .14f, .11f) : new Color(.93f, .92f, .86f);
        }
    }
}
