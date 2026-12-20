using System;
using UnityEngine;

// Token: 0x02000213 RID: 531
[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	// Token: 0x06000C27 RID: 3111 RVA: 0x00047768 File Offset: 0x00045968
	private void Cache()
	{
		this.mCached = true;
		this.mWidget = base.GetComponent<UIWidget>();
		if (this.mWidget != null)
		{
			return;
		}
		this.mSr = base.GetComponent<SpriteRenderer>();
		if (this.mSr != null)
		{
			return;
		}
		Renderer component = base.GetComponent<Renderer>();
		if (component != null)
		{
			this.mMat = component.material;
			return;
		}
		this.mLight = base.GetComponent<Light>();
		if (this.mLight == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x06000C28 RID: 3112 RVA: 0x000477F5 File Offset: 0x000459F5
	// (set) Token: 0x06000C29 RID: 3113 RVA: 0x000477FD File Offset: 0x000459FD
	[Obsolete("Use 'value' instead")]
	public Color color
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x06000C2A RID: 3114 RVA: 0x00047808 File Offset: 0x00045A08
	// (set) Token: 0x06000C2B RID: 3115 RVA: 0x00047890 File Offset: 0x00045A90
	public Color value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			if (this.mSr != null)
			{
				return this.mSr.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			return Color.black;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
				return;
			}
			if (this.mMat != null)
			{
				this.mMat.color = value;
				return;
			}
			if (this.mSr != null)
			{
				this.mSr.color = value;
				return;
			}
			if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = (value.r + value.g + value.b > 0.01f);
			}
		}
	}

	// Token: 0x06000C2C RID: 3116 RVA: 0x0004793C File Offset: 0x00045B3C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06000C2D RID: 3117 RVA: 0x00047958 File Offset: 0x00045B58
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration, 0f);
		tweenColor.from = tweenColor.value;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x06000C2E RID: 3118 RVA: 0x000479A1 File Offset: 0x00045BA1
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C2F RID: 3119 RVA: 0x000479AF File Offset: 0x00045BAF
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C30 RID: 3120 RVA: 0x000479BD File Offset: 0x00045BBD
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C31 RID: 3121 RVA: 0x000479CB File Offset: 0x00045BCB
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000978 RID: 2424
	public Color from = Color.white;

	// Token: 0x04000979 RID: 2425
	public Color to = Color.white;

	// Token: 0x0400097A RID: 2426
	private bool mCached;

	// Token: 0x0400097B RID: 2427
	private UIWidget mWidget;

	// Token: 0x0400097C RID: 2428
	private Material mMat;

	// Token: 0x0400097D RID: 2429
	private Light mLight;

	// Token: 0x0400097E RID: 2430
	private SpriteRenderer mSr;
}
