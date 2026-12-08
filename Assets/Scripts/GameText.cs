using UnityEngine.Localization.Settings;

public static class GameText
{
    public static string Get(string key, params object[] arguments)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString("UI", key, arguments);
    }
}
