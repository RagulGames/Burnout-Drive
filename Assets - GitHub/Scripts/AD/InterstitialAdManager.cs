



using UnityEngine;
using Unity.Services.LevelPlay;

public class InterstitialAdManager : MonoBehaviour
{
    private LevelPlayInterstitialAd interstitialAd;

    void Awake()
    {
        Debug.Log("AD MANAGER AWAKE");

        LevelPlay.OnInitSuccess += OnInitSuccess;
        LevelPlay.OnInitFailed += OnInitFailed;

        // Initialize Editor Mock Ads
        LevelPlay.Init("editor");
    }

    void OnInitSuccess(LevelPlayConfiguration config)
    {
        Debug.Log("LEVELPLAY EDITOR INIT SUCCESS");

        interstitialAd =
            new LevelPlayInterstitialAd("editor_interstitial");

        interstitialAd.OnAdLoaded += OnAdLoaded;
        interstitialAd.OnAdLoadFailed += OnAdLoadFailed;
        interstitialAd.OnAdClosed += OnAdClosed;

        Debug.Log("LOADING MOCK INTERSTITIAL");

        interstitialAd.LoadAd();
    }

    void OnInitFailed(LevelPlayInitError error)
    {
        Debug.LogError("INIT FAILED: " + error);
    }

    void OnAdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("MOCK AD LOADED!");
    }

    void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogError("AD LOAD FAILED: " + error);
    }

    public void ShowAd()
    {
        if (interstitialAd != null &&
            interstitialAd.IsAdReady())
        {
            Debug.Log("SHOWING MOCK AD");
            interstitialAd.ShowAd();
        }
        else
        {
            Debug.LogWarning("MOCK AD NOT READY!");
        }
    }

    void OnAdClosed(LevelPlayAdInfo info)
    {
        Debug.Log("MOCK AD CLOSED!");

        interstitialAd.LoadAd();
    }

    void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= OnInitSuccess;
        LevelPlay.OnInitFailed -= OnInitFailed;
    }
}
