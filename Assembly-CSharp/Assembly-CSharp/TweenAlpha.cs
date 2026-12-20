using System;
using UnityEngine;

// Token: 0x02000212 RID: 530
[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000C1D RID: 3101 RVA: 0x000474D7 File Offset: 0x000456D7
	// (set) Token: 0x06000C1E RID: 3102 RVA: 0x000474DF File Offset: 0x000456DF
	[Obsolete("Use 'value' instead")]
	public float alpha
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

	// Token: 0x06000C1F RID: 3103 RVA: 0x000474E8 File Offset: 0x000456E8
	private void Cache()
	{
		this.mCached = true;
		this.mRect = base.GetComponent<UIRect>();
		this.mSr = base.GetComponent<SpriteRenderer>();
		if (this.mRect == null && this.mSr == null)
		{
			this.mLight = base.GetComponent<Light>();
			if (this.mLight == null)
			{
				Renderer component = base.GetComponent<Renderer>();
				if (component != null)
				{
					this.mMat = component.material;
				}
				if (this.mMat == null)
				{
					this.mRect = base.GetComponentInChildren<UIRect>();
					return;
				}
			}
			else
			{
				this.mBaseIntensity = this.mLight.intensity;
			}
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000C20 RID: 3104 RVA: 0x00047594 File Offset: 0x00045794
	// (set) Token: 0x06000C21 RID: 3105 RVA: 0x0004760C File Offset: 0x0004580C
	public float value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mRect != null)
			{
				return this.mRect.alpha;
			}
			if (this.mSr != null)
			{
				return this.mSr.color.a;
			}
			if (!(this.mMat != null))
			{
				return 1f;
			}
			return this.mMat.color.a;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mRect != null)
			{
				this.mRect.alpha = value;
				return;
			}
			if (this.mSr != null)
			{
				Color color = this.mSr.color;
				color.a = value;
				this.mSr.color = color;
				return;
			}
			if (this.mMat != null)
			{
				Color color2 = this.mMat.color;
				color2.a = value;
				this.mMat.color = color2;
				return;
			}
			if (this.mLight != null)
			{
				this.mLight.intensity = this.mBaseIntensity * value;
			}
		}
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x000476C1 File Offset: 0x000458C1
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x000476DC File Offset: 0x000458DC
	public static TweenAlpha Begin(GameObject go, float duration, float alpha, float delay = 0f)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration, delay);
		tweenAlpha.from = tweenAlpha.value;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x00047721 File Offset: 0x00045921
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x0004772F File Offset: 0x0004592F
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x04000970 RID: 2416
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x04000971 RID: 2417
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x04000972 RID: 2418
	private bool mCached;

	// Token: 0x04000973 RID: 2419
	private UIRect mRect;

	// Token: 0x04000974 RID: 2420
	private Material mMat;

	// Token: 0x04000975 RID: 2421
	private Light mLight;

	// Token: 0x04000976 RID: 2422
	private SpriteRenderer mSr;

	// Token: 0x04000977 RID: 2423
	private float mBaseIntensity = 1f;
}
