using System;
using Facebook.Unity;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class AdsPage : MonoBehaviour
{
	// Token: 0x06000193 RID: 403 RVA: 0x0000C4CF File Offset: 0x0000A6CF
	private void Awake()
	{
		this._logScroller = base.transform.root.GetComponent<UIState>().logScroller;
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000C4EC File Offset: 0x0000A6EC
	public void OnLoadInterstitialBtnClick()
	{
		this._LogText("Loading Interstitial Ad");
		FBGamingServices.LoadInterstitialAd(this.INTERSTITIAL_PLACEMENT_ID, delegate(IInterstitialAdResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._LogText("Interstitial Ad Loaded");
				return;
			}
			this._LogText("ERR: Failed to load Interstitial Ad\n" + result.Error.ToString());
		});
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000C510 File Offset: 0x0000A710
	public void OnLoadVideoBtnClick()
	{
		this._LogText("Loading Video Ad");
		FBGamingServices.LoadRewardedVideo(this.VIDEO_PLACEMENT_ID, delegate(IRewardedVideoResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._LogText("Video Ad Loaded");
				return;
			}
			this._LogText("ERR: Failed to load Video Ad\n" + result.Error.ToString());
		});
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000C534 File Offset: 0x0000A734
	public void OnViewInterstitialBtnClick()
	{
		this._LogText("View Interstitial Ad");
		FBGamingServices.ShowInterstitialAd(this.INTERSTITIAL_PLACEMENT_ID, delegate(IInterstitialAdResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._LogText("Interstitial Ad Viewed");
				return;
			}
			this._LogText("ERR: Failed to view Interstitial Ad\n" + result.Error.ToString());
		});
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000C558 File Offset: 0x0000A758
	public void OnViewVideoBtnClick()
	{
		this._LogText("View Video Ad");
		FBGamingServices.ShowRewardedVideo(this.VIDEO_PLACEMENT_ID, delegate(IRewardedVideoResult result)
		{
			if (result.Error == null && result.ResultDictionary != null)
			{
				this._LogText("Video Ad Viewed");
				return;
			}
			this._LogText("ERR: Failed to watch Video Ad\n" + result.Error.ToString());
		});
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000C57C File Offset: 0x0000A77C
	private void _LogText(string text)
	{
		this._logScroller.Log(text);
	}

	// Token: 0x0400014E RID: 334
	private LogScroller _logScroller;

	// Token: 0x0400014F RID: 335
	private string INTERSTITIAL_PLACEMENT_ID = "123456";

	// Token: 0x04000150 RID: 336
	private string VIDEO_PLACEMENT_ID = "123456";
}
