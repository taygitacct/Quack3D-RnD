using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000046 RID: 70
public class FBWindowsADSManager : MonoBehaviour
{
	// Token: 0x060001DC RID: 476 RVA: 0x0000D65C File Offset: 0x0000B85C
	public void LoadRewardedVideo(string placementID)
	{
		this.Logger.DebugLog("Loading Rewarded Video");
		FB.LoadRewardedVideo(placementID, delegate(IRewardedVideoResult rewardedVideoResult)
		{
			if (rewardedVideoResult.Error != null)
			{
				this.Logger.DebugErrorLog(rewardedVideoResult.Error);
				return;
			}
			this.Logger.DebugLog("Rewarded Video " + placementID + " loaded correctly!");
		});
	}

	// Token: 0x060001DD RID: 477 RVA: 0x0000D6A4 File Offset: 0x0000B8A4
	public void ShowRewardedVideo(string placementID)
	{
		this.Logger.DebugLog("Showing Rewarded Video");
		FB.ShowRewardedVideo(placementID, delegate(IRewardedVideoResult rewardedVideoResult)
		{
			if (rewardedVideoResult.Error != null)
			{
				this.Logger.DebugErrorLog(rewardedVideoResult.Error);
				return;
			}
			this.Logger.DebugLog("Rewarded Video " + placementID + " showed correctly!");
			this.Logger.DebugLog("Here you can give a reward.");
		});
	}

	// Token: 0x060001DE RID: 478 RVA: 0x0000D6EC File Offset: 0x0000B8EC
	public void LoadInterstitialAd(string placementID)
	{
		this.Logger.DebugLog("Loading Interstitial AD");
		FB.LoadInterstitialAd(placementID, delegate(IInterstitialAdResult interstitialAdResult)
		{
			if (interstitialAdResult.Error != null)
			{
				this.Logger.DebugErrorLog(interstitialAdResult.Error);
				return;
			}
			this.Logger.DebugLog("Interstitial AD " + placementID + " loaded correctly!");
		});
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0000D734 File Offset: 0x0000B934
	public void ShowInterstitialAd(string placementID)
	{
		this.Logger.DebugLog("Showing Interstitial AD");
		FB.ShowInterstitialAd(placementID, delegate(IInterstitialAdResult interstitialAdResult)
		{
			if (interstitialAdResult.Error != null)
			{
				this.Logger.DebugErrorLog(interstitialAdResult.Error);
				return;
			}
			this.Logger.DebugLog("Interstitial AD " + placementID + " showed correctly!");
		});
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x0000D77C File Offset: 0x0000B97C
	public void OnButtonLoadInterstitialAd()
	{
		if (!string.IsNullOrEmpty(this.InputInterstitialAd.text))
		{
			this.LoadInterstitialAd(this.InputInterstitialAd.text);
			return;
		}
		this.Logger.DebugWarningLog("Please, insert interstitial placement ID code.");
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x0000D7B2 File Offset: 0x0000B9B2
	public void OnButtonShowInterstitialAd()
	{
		if (!string.IsNullOrEmpty(this.InputInterstitialAd.text))
		{
			this.ShowInterstitialAd(this.InputInterstitialAd.text);
			return;
		}
		this.Logger.DebugWarningLog("Please, insert interstitial placement ID code.");
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
	public void OnButtonLoadRewardedVideo()
	{
		if (!string.IsNullOrEmpty(this.InputRewardedVideo.text))
		{
			this.LoadRewardedVideo(this.InputRewardedVideo.text);
			return;
		}
		this.Logger.DebugWarningLog("Please, insert rewarded video placement ID code.");
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000D81E File Offset: 0x0000BA1E
	public void OnButtonShowRewardedVideo()
	{
		if (!string.IsNullOrEmpty(this.InputRewardedVideo.text))
		{
			this.ShowRewardedVideo(this.InputRewardedVideo.text);
			return;
		}
		this.Logger.DebugWarningLog("Please, insert rewarded video placement ID code.");
	}

	// Token: 0x0400017B RID: 379
	public FBWindowsLogsManager Logger;

	// Token: 0x0400017C RID: 380
	public InputField InputInterstitialAd;

	// Token: 0x0400017D RID: 381
	public InputField InputRewardedVideo;
}
