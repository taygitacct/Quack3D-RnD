using System;
using UnityEngine;

// Token: 0x02000219 RID: 537
[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0004845F File Offset: 0x0004665F
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00048481 File Offset: 0x00046681
	// (set) Token: 0x06000C6A RID: 3178 RVA: 0x00048489 File Offset: 0x00046689
	[Obsolete("Use 'value' instead")]
	public Vector3 position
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

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00048492 File Offset: 0x00046692
	// (set) Token: 0x06000C6C RID: 3180 RVA: 0x000484B4 File Offset: 0x000466B4
	public Vector3 value
	{
		get
		{
			if (!this.worldSpace)
			{
				return this.cachedTransform.localPosition;
			}
			return this.cachedTransform.position;
		}
		set
		{
			if (!(this.mRect == null) && this.mRect.isAnchored && !this.worldSpace)
			{
				value -= this.cachedTransform.localPosition;
				NGUIMath.MoveRect(this.mRect, value.x, value.y);
				return;
			}
			if (this.worldSpace)
			{
				this.cachedTransform.position = value;
				return;
			}
			this.cachedTransform.localPosition = value;
		}
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x00048530 File Offset: 0x00046730
	private void Awake()
	{
		this.mRect = base.GetComponent<UIRect>();
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x0004853E File Offset: 0x0004673E
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0004856C File Offset: 0x0004676C
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration, 0f);
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x000485B8 File Offset: 0x000467B8
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos, bool worldSpace)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration, 0f);
		tweenPosition.worldSpace = worldSpace;
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x00048608 File Offset: 0x00046808
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x00048616 File Offset: 0x00046816
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00048624 File Offset: 0x00046824
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00048632 File Offset: 0x00046832
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000995 RID: 2453
	public Vector3 from;

	// Token: 0x04000996 RID: 2454
	public Vector3 to;

	// Token: 0x04000997 RID: 2455
	[HideInInspector]
	public bool worldSpace;

	// Token: 0x04000998 RID: 2456
	private Transform mTrans;

	// Token: 0x04000999 RID: 2457
	private UIRect mRect;
}
