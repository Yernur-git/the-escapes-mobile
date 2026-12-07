using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

public class AdsConsent : MonoBehaviour
{
    bool busy;
    public bool PrivacyRequired { get; private set; }

    void Start()
    {
#if UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR
        ConsentInformation.Update(new ConsentRequestParameters(), updateError =>
            MobileAdsEventExecutor.ExecuteInUpdate(() =>
            {
                if (this == null) return;
                if (updateError != null) { Debug.LogWarning(updateError.Message); ApplyConsent(); return; }
                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                    MobileAdsEventExecutor.ExecuteInUpdate(() =>
                    {
                        if (this == null) return;
                        if (formError != null) Debug.LogWarning(formError.Message);
                        ApplyConsent();
                    }));
            }));
#endif
    }

    void ApplyConsent()
    {
        PrivacyRequired = ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
        if (ConsentInformation.CanRequestAds()) GetComponent<Ads>().Init();
        else GetComponent<Ads>().StopRequests();
    }

    public void ShowPrivacyOptions()
    {
        if (busy || !PrivacyRequired || GetComponent<Ads>().IsShowing) return;
        busy = true;
#if UNITY_EDITOR
        ConsentForm.Load((form, error) =>
        {
            if (error != null) FinishPrivacyOptions(error);
            else ConsentForm.ShowPrivacyOptionsForm(FinishPrivacyOptions);
        });
#else
        ConsentForm.ShowPrivacyOptionsForm(FinishPrivacyOptions);
#endif
    }

    void FinishPrivacyOptions(FormError error)
    {
        MobileAdsEventExecutor.ExecuteInUpdate(() =>
        {
            if (this == null) return;
            busy = false;
            if (error != null) Debug.LogWarning(error.Message);
            ApplyConsent();
        });
    }
}
