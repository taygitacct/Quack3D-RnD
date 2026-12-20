using System;
using UnityEngine;

// Token: 0x02000215 RID: 533
[RequireComponent(typeof(UIBasicSprite))]
[AddComponentMenu("NGUI/Tween/Tween Fill")]
public class TweenFill : UITweener
{
	// Token: 0x06000C3F RID: 3135 RVA: 0x00047B03 File Offset: 0x00045D03
	private void Cache()
	{
		this.mCached = true;
		this.mSprite = base.GetComponent<UISprite>();
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00047B18 File Offset: 0x00045D18
	// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00047B47 File Offset: 0x00045D47
	public float value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mSprite != null)
			{
				return this.mSprite.fillAmount;
			}
			return 0f;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mSprite != null)
			{
				this.mSprite.fillAmount = value;
			}
		}
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x00047B71 File Offset: 0x00045D71
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x00047B8C File Offset: 0x00045D8C
	public static TweenFill Begin(GameObject go, float duration, float fill)
	{
		TweenFill tweenFill = UITweener.Begin<TweenFill>(go, duration, 0f);
		tweenFill.from = tweenFill.value;
		tweenFill.to = fill;
		if (duration <= 0f)
		{
			tweenFill.Sample(1f, true);
			tweenFill.enabled = false;
		}
		return tweenFill;
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x00047BD5 File Offset: 0x00045DD5
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00047BE3 File Offset: 0x00045DE3
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x04000982 RID: 2434
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x04000983 RID: 2435
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x04000984 RID: 2436
	private bool mCached;

	// Token: 0x04000985 RID: 2437
	private UIBasicSprite mSprite;
}
