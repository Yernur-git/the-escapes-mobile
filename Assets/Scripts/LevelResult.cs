using System.Collections;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class LevelResult : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Text title;
    [SerializeField] Button pauseButton;
    [SerializeField] SaveManager saveManager;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] LevelLoader loader;
    [SerializeField] SfxPlayer sounds;
    [SerializeField] AudioClip win, lose;
    [SerializeField] ParticleSystem winFx, captureFx;

    [SerializeField] Button extraLife;
    [SerializeField] GameTimer timer;
    bool escaped, usedExtraLife, revived;

    public bool IsFinished { get; private set; }

    public void Finish(bool escaped)
    {
        if (IsFinished) return;
        IsFinished = true;
        this.escaped = escaped;
        sounds.Play(escaped ? win : lose, .7f, false);
        if (escaped) saveManager.LevelCompleted(GameSession.levelIndex, playerHealth.CurrentHealth, loader.LevelCount);
        title.text = GameText.Get(escaped ? "result_win" : "result_lose");
        pauseButton.interactable = false;
        playerHealth.CancelFeedback(false);
        JuiceSwitch.ClearParticles();
        Time.timeScale = 0f;
        if (JuiceSwitch.On)
            Instantiate(escaped ? winFx : captureFx, playerHealth.transform.position, Quaternion.identity);
        StartCoroutine(ShowResult());
    }

    void Update()
    {
        bool available = IsFinished && !escaped && !usedExtraLife && !playerHealth.IsAlive &&
            timer.HasTime && Ads.Instance != null && Ads.Instance.RewardReady;
        extraLife.gameObject.SetActive(available);
    }

    public void WatchForLife()
    {
        if (!IsFinished || escaped || usedExtraLife || playerHealth.IsAlive || !timer.HasTime ||
            Ads.Instance == null || !Ads.Instance.RewardReady) return;
        Ads.Instance.ShowRewarded(GrantLife, ResumeAfterAd);
    }

    void GrantLife()
    {
        if (this == null || !IsFinished || usedExtraLife || !timer.HasTime) return;
        usedExtraLife = true;
        revived = true;
        playerHealth.Revive(loader.PlayerSpawn);
        IsFinished = false;
        panel.SetActive(false);
        JuiceSwitch.ClearParticles();
    }

    void ResumeAfterAd()
    {
        if (this == null || !revived) return;
        revived = false;
        pauseButton.interactable = true;
        Time.timeScale = 1f;
    }

    IEnumerator ShowResult()
    {
        yield return new WaitForSecondsRealtime(.35f);
        panel.SetActive(true);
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
        title.text = GameText.Get(escaped ? "result_win" : "result_lose");
    }
}
