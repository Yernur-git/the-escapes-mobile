using UnityEngine;
using UnityEngine.UI;

public class MenuAds : MonoBehaviour
{
    public const string PrivacyPolicyUrl = "https://yernur-git.github.io/the-escapes-mobile/privacy.html";
    [SerializeField] GameObject[] panels;
    [SerializeField] Button privacyOptions;

    void Update()
    {
        if (Ads.Instance == null) return;
        bool home = true;
        foreach (GameObject panel in panels) if (panel.activeSelf) home = false;
        Ads.Instance.SetMenuBanner(home);
        privacyOptions.gameObject.SetActive(Ads.Instance.GetComponent<AdsConsent>().PrivacyRequired);
    }

    public void OpenPrivacyPolicy()
    {
        Application.OpenURL(PrivacyPolicyUrl);
    }

    public void OpenPrivacyOptions()
    {
        if (Ads.Instance != null) Ads.Instance.GetComponent<AdsConsent>().ShowPrivacyOptions();
    }

    void OnDisable()
    {
        if (Ads.Instance != null) Ads.Instance.SetMenuBanner(false);
    }
}
