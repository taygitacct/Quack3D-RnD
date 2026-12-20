using System;
using UnityEngine;

// Token: 0x020005F4 RID: 1524
[RequireComponent(typeof(UISlider))]
public class TweenSlider : UITweener
{
	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06002649 RID: 9801 RVA: 0x000E1609 File Offset: 0x000DF809
	// (set) Token: 0x0600264A RID: 9802 RVA: 0x000E1611 File Offset: 0x000DF811
	public UISlider slider
	{
		get
		{
			return this._slider;
		}
		private set
		{
			this._slider = value;
		}
	}

	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x0600264B RID: 9803 RVA: 0x000E161A File Offset: 0x000DF81A
	// (set) Token: 0x0600264C RID: 9804 RVA: 0x000E1627 File Offset: 0x000DF827
	public float Value
	{
		get
		{
			return this._slider.value;
		}
		set
		{
			this._slider.value = value;
		}
	}

	// Token: 0x0600264D RID: 9805 RVA: 0x000E1635 File Offset: 0x000DF835
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this._slider == null)
		{
			this._slider = base.GetComponent<UISlider>();
		}
		this._slider.value = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x0600264E RID: 9806 RVA: 0x000E1670 File Offset: 0x000DF870
	public static TweenSlider Begin(UISlider slider, float duration, float value)
	{
		TweenSlider tweenSlider = UITweener.Begin<TweenSlider>(slider.gameObject, duration, 0f);
		if (tweenSlider != null)
		{
			tweenSlider.from = tweenSlider.Value;
			tweenSlider.to = value;
			tweenSlider.slider = slider;
			if (duration <= 0f)
			{
				tweenSlider.Sample(1f, true);
				tweenSlider.enabled = false;
			}
		}
		return tweenSlider;
	}

	// Token: 0x0600264F RID: 9807 RVA: 0x000E16D0 File Offset: 0x000DF8D0
	public static TweenSlider Begin(UISlider slider, float value, float speed, float maxDuration)
	{
		TweenSlider tweenSlider = UITweener.Begin<TweenSlider>(slider.gameObject, 1f, 0f);
		if (tweenSlider != null)
		{
			tweenSlider.from = tweenSlider.Value;
			tweenSlider.to = value;
			tweenSlider.slider = slider;
			tweenSlider.duration = Mathf.Max(0.1f, Mathf.Min(Mathf.Abs(tweenSlider.to = tweenSlider.from) / speed, maxDuration));
			if (speed < 0f)
			{
				tweenSlider.Sample(1f, true);
				tweenSlider.enabled = false;
			}
		}
		return tweenSlider;
	}

	// Token: 0x06002650 RID: 9808 RVA: 0x000E175E File Offset: 0x000DF95E
	private void Awake()
	{
		this.slider = base.GetComponent<UISlider>();
	}

	// Token: 0x06002651 RID: 9809 RVA: 0x000E176C File Offset: 0x000DF96C
	private void OnDisable()
	{
		base.Sample(1f, true);
		base.enabled = false;
	}

	// Token: 0x0400242C RID: 9260
	[Range(0f, 1f)]
	public float from;

	// Token: 0x0400242D RID: 9261
	[Range(0f, 1f)]
	public float to;

	// Token: 0x0400242E RID: 9262
	private UISlider _slider;
}
