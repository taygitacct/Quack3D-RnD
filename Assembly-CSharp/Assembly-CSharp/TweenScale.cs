using System;
using UnityEngine;

// Token: 0x0200021B RID: 539
[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000C82 RID: 3202 RVA: 0x000487FB File Offset: 0x000469FB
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

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0004881D File Offset: 0x00046A1D
	// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0004882A File Offset: 0x00046A2A
	public Vector3 value
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00048838 File Offset: 0x00046A38
	// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00048840 File Offset: 0x00046A40
	[Obsolete("Use 'value' instead")]
	public Vector3 scale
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

	// Token: 0x06000C87 RID: 3207 RVA: 0x0004884C File Offset: 0x00046A4C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x000488CC File Offset: 0x00046ACC
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration, 0f);
		tweenScale.from = tweenScale.value;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x06000C89 RID: 3209 RVA: 0x00048915 File Offset: 0x00046B15
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x00048923 File Offset: 0x00046B23
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x00048931 File Offset: 0x00046B31
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0004893F File Offset: 0x00046B3F
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x0400099E RID: 2462
	public Vector3 from = Vector3.one;

	// Token: 0x0400099F RID: 2463
	public Vector3 to = Vector3.one;

	// Token: 0x040009A0 RID: 2464
	public bool updateTable;

	// Token: 0x040009A1 RID: 2465
	private Transform mTrans;

	// Token: 0x040009A2 RID: 2466
	private UITable mTable;
}
