using System;
using UnityEngine;

// Token: 0x020001D2 RID: 466
[AddComponentMenu("NGUI/Interaction/Button Rotation")]
public class UIButtonRotation : MonoBehaviour
{
	// Token: 0x0600080E RID: 2062 RVA: 0x0002800D File Offset: 0x0002620D
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mRot = this.tweenTarget.localRotation;
		}
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00028049 File Offset: 0x00026249
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00028064 File Offset: 0x00026264
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenRotation component = this.tweenTarget.GetComponent<TweenRotation>();
			if (component != null)
			{
				component.value = this.mRot;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x000280B0 File Offset: 0x000262B0
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, isPressed ? (this.mRot * Quaternion.Euler(this.pressed)) : (UICamera.IsHighlighted(base.gameObject) ? (this.mRot * Quaternion.Euler(this.hover)) : this.mRot)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00028138 File Offset: 0x00026338
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenRotation.Begin(this.tweenTarget.gameObject, this.duration, isOver ? (this.mRot * Quaternion.Euler(this.hover)) : this.mRot).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00028198 File Offset: 0x00026398
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006D7 RID: 1751
	public Transform tweenTarget;

	// Token: 0x040006D8 RID: 1752
	public Vector3 hover = Vector3.zero;

	// Token: 0x040006D9 RID: 1753
	public Vector3 pressed = Vector3.zero;

	// Token: 0x040006DA RID: 1754
	public float duration = 0.2f;

	// Token: 0x040006DB RID: 1755
	private Quaternion mRot;

	// Token: 0x040006DC RID: 1756
	private bool mStarted;
}
