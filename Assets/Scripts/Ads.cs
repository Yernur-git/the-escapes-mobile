using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ads : MonoBehaviour
{
#if UNITY_IOS
    const string BannerId = "ca-app-pub-3940256099942544/2934735716";
    const string InterId = "ca-app-pub-3940256099942544/4411468910";
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
#else
    const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    const string InterId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
#endif

    public static Ads Instance { get; private set; }
    BannerView banner;
    InterstitialAd inter;
    RewardedAd rewarded;
    bool initStarted, initialized, consentAllowed, menuBanner;
    float lastFullScreenAd, savedTimeScale;
    bool savedAudioPause;

    public bool IsShowing { get; private set; }
    public bool RewardReady => CanRequest && !IsShowing && rewarded != null && rewarded.CanShowAd();
    bool CanRequest => initialized && consentAllowed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        if (Instance != null) return;
        var host = new GameObject("Ads");
        host.AddComponent<Ads>();
        host.AddComponent<AdsConsent>();
    }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        MobileAdsEventExecutor.Initialize();
        DontDestroyOnLoad(gameObject);
        lastFullScreenAd = Time.realtimeSinceStartup;
        SceneManager.sceneLoaded += SceneChanged;
    }

    void SceneChanged(Scene scene, LoadSceneMode mode)
    {
        menuBanner = false;
        DestroyBanner();
    }

    public void Init()
    {
        consentAllowed = true;
        if (initialized) { LoadRewarded(); LoadInterstitial(); RefreshBanner(); return; }
        if (initStarted) return;
        initStarted = true;
        MobileAds.Initialize(status => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (this == null) return;
            initialized = true;
            LoadRewarded(); LoadInterstitial(); RefreshBanner();
        }));
    }

    public void StopRequests()
    {
        consentAllowed = false;
        DestroyBanner();
        rewarded?.Destroy(); rewarded = null;
        inter?.Destroy(); inter = null;
    }

    public void SetMenuBanner(bool visible)
    {
        if (menuBanner == visible) return;
        menuBanner = visible;
        RefreshBanner();
    }

    void RefreshBanner()
    {
        if (!CanRequest || !menuBanner || IsShowing || SceneManager.GetActiveScene().name != "MainMenu")
        {
            DestroyBanner(); return;
        }
        if (banner != null) return;
        banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Top);
        banner.LoadAd(new AdRequest());
    }

    void DestroyBanner()
    {
        banner?.Destroy(); banner = null;
    }

    void LoadRewarded()
    {
        if (!CanRequest) return;
        rewarded?.Destroy(); rewarded = null;
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null || !CanRequest) { ad?.Destroy(); return; }
                if (error != null) { Debug.LogWarning("Rewarded not loaded: " + error); return; }
                rewarded = ad;
            }));
    }

    void LoadInterstitial()
    {
        if (!CanRequest) return;
        inter?.Destroy(); inter = null;
        InterstitialAd.Load(InterId, new AdRequest(), (ad, error) =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null || !CanRequest) { ad?.Destroy(); return; }
                if (error != null) { Debug.LogWarning("Interstitial not loaded: " + error); return; }
                inter = ad;
            }));
    }

    public void ShowRewarded(Action giveReward, Action afterClose)
    {
        if (!RewardReady) return;
        RewardedAd ad = rewarded;
        bool granted = false, closed = false;
        Action finish = () =>
        {
            if (this == null || closed) return;
            closed = true;
            EndFullScreen();
            afterClose?.Invoke();
            LoadRewarded();
        };
        ad.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(finish);
        ad.OnAdFullScreenContentFailed += error => MobileAdsEventExecutor.ExecuteInUpdate(finish);
        BeginFullScreen();
        ad.Show(reward => MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (this == null || granted || closed) return;
            granted = true;
            giveReward?.Invoke();
        }));
    }

    public void OnResultsClosed(Action continueToMenu)
    {
        if (IsShowing) return;
        if (!CanRequest || inter == null || !inter.CanShowAd() ||
            Time.realtimeSinceStartup - lastFullScreenAd < 180f)
        {
            continueToMenu(); return;
        }
        bool closed = false;
        Action finish = () =>
        {
            if (this == null || closed) return;
            closed = true;
            EndFullScreen();
            LoadInterstitial();
            continueToMenu();
        };
        inter.OnAdFullScreenContentClosed += () => MobileAdsEventExecutor.ExecuteInUpdate(finish);
        inter.OnAdFullScreenContentFailed += error => MobileAdsEventExecutor.ExecuteInUpdate(finish);
        BeginFullScreen();
        inter.Show();
    }

    void BeginFullScreen()
    {
        IsShowing = true;
        lastFullScreenAd = Time.realtimeSinceStartup;
        savedTimeScale = Time.timeScale;
        savedAudioPause = AudioListener.pause;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        DestroyBanner();
    }

    void EndFullScreen()
    {
        IsShowing = false;
        Time.timeScale = savedTimeScale;
        AudioListener.pause = savedAudioPause;
        RefreshBanner();
    }

    void OnApplicationQuit()
    {
        StopRequests();
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= SceneChanged;
        StopRequests();
        if (IsShowing) { Time.timeScale = savedTimeScale; AudioListener.pause = savedAudioPause; }
        Instance = null;
    }
}
