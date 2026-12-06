
using UnityEngine;
using Unity.Services.LevelPlay;

public class RewardedAdManager : MonoBehaviour
{
    [SerializeField]
    private string rewardedAdUnitId = "xnkyhnwwej7nish";

    private LevelPlayRewardedAd rewardedAd;

    private int coins;

    void Awake()
    {
        coins = PlayerPrefs.GetInt("Coins", 0);

        // Listen for SDK initialization
        LevelPlay.OnInitSuccess += OnSdkInitialized;
        LevelPlay.OnInitFailed += OnSdkInitializationFailed;
    }

    void OnSdkInitialized(LevelPlayConfiguration config)
    {
        Debug.Log("LevelPlay Initialized!");

        // Create rewarded ad
        rewardedAd = new LevelPlayRewardedAd(rewardedAdUnitId);

        // Register events
        rewardedAd.OnAdLoaded += OnAdLoaded;
        rewardedAd.OnAdLoadFailed += OnAdLoadFailed;
        rewardedAd.OnAdRewarded += OnAdRewarded;
        rewardedAd.OnAdClosed += OnAdClosed;
        rewardedAd.OnAdDisplayFailed += OnAdDisplayFailed;

        // Load first ad
        rewardedAd.LoadAd();
    }

    void OnSdkInitializationFailed(LevelPlayInitError error)
    {
        Debug.LogError("SDK Init Failed: " + error);
    }

    void OnAdLoaded(LevelPlayAdInfo info)
    {
        Debug.Log("Rewarded Ad Loaded!");
    }

    void OnAdLoadFailed(LevelPlayAdError error)
    {
        Debug.LogError("Ad Load Failed: " + error);
    }

    // Call this method from UI Button
    public void ShowRewardedAd()
    {
        if (rewardedAd != null && rewardedAd.IsAdReady())
        {
            rewardedAd.ShowAd();
        }
        else
        {
            Debug.Log("Ad not ready. Loading...");
            rewardedAd?.LoadAd();
        }
    }

    // Reward only after successful completion
    void OnAdRewarded(
        LevelPlayAdInfo info,
        LevelPlayReward reward)
    {
        coins += reward.Amount;

        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();

        Debug.Log("Reward Received: " + reward.Amount);
        Debug.Log("Total Coins: " + coins);
    }

    void OnAdClosed(LevelPlayAdInfo info)
    {
        Debug.Log("Ad Closed");

        // Load next ad
        rewardedAd.LoadAd();
    }

    void OnAdDisplayFailed(
        LevelPlayAdInfo info,
        LevelPlayAdError error)
    {
        Debug.LogError("Display Failed: " + error);
        rewardedAd.LoadAd();
    }

    void OnDestroy()
    {
        LevelPlay.OnInitSuccess -= OnSdkInitialized;
        LevelPlay.OnInitFailed -= OnSdkInitializationFailed;

        if (rewardedAd != null)
        {
            rewardedAd.OnAdLoaded -= OnAdLoaded;
            rewardedAd.OnAdLoadFailed -= OnAdLoadFailed;
            rewardedAd.OnAdRewarded -= OnAdRewarded;
            rewardedAd.OnAdClosed -= OnAdClosed;
            rewardedAd.OnAdDisplayFailed -= OnAdDisplayFailed;
        }
    }
}
