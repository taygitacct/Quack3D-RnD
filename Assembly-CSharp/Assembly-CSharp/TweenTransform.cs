using System;
using UnityEngine;

// Token: 0x0200021C RID: 540
[AddComponentMenu("NGUI/Tween/Tween Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x06000C8E RID: 3214 RVA: 0x0004896C File Offset: 0x00046B6C
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x00048B27 File Offset: 0x00046D27
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00048B34 File Offset: 0x00046D34
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration, 0f);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x040009A3 RID: 2467
	public Transform from;

	// Token: 0x040009A4 RID: 2468
	public Transform to;

	// Token: 0x040009A5 RID: 2469
	public bool parentWhenFinished;

	// Token: 0x040009A6 RID: 2470
	private Transform mTrans;

	// Token: 0x040009A7 RID: 2471
	private Vector3 mPos;

	// Token: 0x040009A8 RID: 2472
	private Quaternion mRot;

	// Token: 0x040009A9 RID: 2473
	private Vector3 mScale;
}
