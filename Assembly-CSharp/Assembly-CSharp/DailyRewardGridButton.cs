using System;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class DailyRewardGridButton : MonoBehaviour
{
	// Token: 0x06000177 RID: 375 RVA: 0x0000C04D File Offset: 0x0000A24D
	private void Awake()
	{
		this.TweenChest.enabled = false;
		this.DayNumber.gameObject.SetActive(true);
		this.BtnClaim.gameObject.SetActive(false);
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0000C07D File Offset: 0x0000A27D
	public void SetDailyItem(string number, string spriteName)
	{
		this.DayNumber.text = "Day " + number;
		this.Icon.spriteName = spriteName;
		this.End = Session.MyPlayerData.RewardDate;
	}

	// Token: 0x06000179 RID: 377 RVA: 0x0000C0B1 File Offset: 0x0000A2B1
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnClaim.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClaimClick));
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnClaim.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClaimClick));
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000C117 File Offset: 0x0000A317
	public void OnClaimClick(GameObject go)
	{
		this.BtnClaim.isEnabled = false;
		Game.Instance.SendItemDailyRewardRequest();
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000C12F File Offset: 0x0000A32F
	public void StartTimer()
	{
		base.InvokeRepeating("UpdateSlider", 0f, 1f);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000C148 File Offset: 0x0000A348
	public void UpdateSlider()
	{
		TimeSpan timeSpan = this.End - GameTime.ServerTime;
		if (timeSpan.TotalSeconds <= 0.0)
		{
			this.TweenChest.enabled = true;
			this.DayNumber.gameObject.SetActive(false);
			this.BtnClaim.gameObject.SetActive(true);
			base.CancelInvoke("Tick");
			return;
		}
		this.DayNumber.text = string.Concat(new string[]
		{
			"[FFC800]",
			timeSpan.Hours.ToString(),
			"h ",
			timeSpan.Minutes.ToString(),
			"m ",
			timeSpan.Seconds.ToString(),
			"s[-]"
		});
	}

	// Token: 0x04000136 RID: 310
	public UILabel DayNumber;

	// Token: 0x04000137 RID: 311
	public UISprite Icon;

	// Token: 0x04000138 RID: 312
	public UIButton BtnClaim;

	// Token: 0x04000139 RID: 313
	public UISprite Glow;

	// Token: 0x0400013A RID: 314
	public UISprite XSprite;

	// Token: 0x0400013B RID: 315
	public UITweener TweenChest;

	// Token: 0x0400013C RID: 316
	private DateTime End;
}
