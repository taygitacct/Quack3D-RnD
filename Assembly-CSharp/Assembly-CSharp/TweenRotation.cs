using System;
using UnityEngine;

// Token: 0x0200021A RID: 538
[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00048648 File Offset: 0x00046848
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

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0004866A File Offset: 0x0004686A
	// (set) Token: 0x06000C78 RID: 3192 RVA: 0x00048672 File Offset: 0x00046872
	[Obsolete("Use 'value' instead")]
	public Quaternion rotation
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

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0004867B File Offset: 0x0004687B
	// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00048688 File Offset: 0x00046888
	public Quaternion value
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x00048698 File Offset: 0x00046898
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = (this.quaternionLerp ? Quaternion.Slerp(Quaternion.Euler(this.from), Quaternion.Euler(this.to), factor) : Quaternion.Euler(new Vector3(Mathf.Lerp(this.from.x, this.to.x, factor), Mathf.Lerp(this.from.y, this.to.y, factor), Mathf.Lerp(this.from.z, this.to.z, factor))));
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x00048730 File Offset: 0x00046930
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration, 0f);
		tweenRotation.from = tweenRotation.value.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00048788 File Offset: 0x00046988
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value.eulerAngles;
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x000487AC File Offset: 0x000469AC
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value.eulerAngles;
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x000487CD File Offset: 0x000469CD
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = Quaternion.Euler(this.from);
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x000487E0 File Offset: 0x000469E0
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = Quaternion.Euler(this.to);
	}

	// Token: 0x0400099A RID: 2458
	public Vector3 from;

	// Token: 0x0400099B RID: 2459
	public Vector3 to;

	// Token: 0x0400099C RID: 2460
	public bool quaternionLerp;

	// Token: 0x0400099D RID: 2461
	private Transform mTrans;
}
