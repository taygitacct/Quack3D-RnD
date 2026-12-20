using System;
using UnityEngine;

// Token: 0x020001D1 RID: 465
[AddComponentMenu("NGUI/Interaction/Button Offset")]
public class UIButtonOffset : MonoBehaviour
{
	// Token: 0x06000805 RID: 2053 RVA: 0x00027DD8 File Offset: 0x00025FD8
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mPos = this.tweenTarget.localPosition;
		}
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00027E14 File Offset: 0x00026014
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00027E30 File Offset: 0x00026030
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenPosition component = this.tweenTarget.GetComponent<TweenPosition>();
			if (component != null)
			{
				component.value = this.mPos;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00027E7C File Offset: 0x0002607C
	private void OnPress(bool isPressed)
	{
		this.mPressed = isPressed;
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, isPressed ? (this.mPos + this.pressed) : (UICamera.IsHighlighted(base.gameObject) ? (this.mPos + this.hover) : this.mPos)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00027F00 File Offset: 0x00026100
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, isOver ? (this.mPos + this.hover) : this.mPos).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00027F5B File Offset: 0x0002615B
	private void OnDragOver()
	{
		if (this.mPressed)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, this.mPos + this.hover).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00027F92 File Offset: 0x00026192
	private void OnDragOut()
	{
		if (this.mPressed)
		{
			TweenPosition.Begin(this.tweenTarget.gameObject, this.duration, this.mPos).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00027FBE File Offset: 0x000261BE
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006D0 RID: 1744
	public Transform tweenTarget;

	// Token: 0x040006D1 RID: 1745
	public Vector3 hover = Vector3.zero;

	// Token: 0x040006D2 RID: 1746
	public Vector3 pressed = new Vector3(2f, -2f);

	// Token: 0x040006D3 RID: 1747
	public float duration = 0.2f;

	// Token: 0x040006D4 RID: 1748
	[NonSerialized]
	private Vector3 mPos;

	// Token: 0x040006D5 RID: 1749
	[NonSerialized]
	private bool mStarted;

	// Token: 0x040006D6 RID: 1750
	[NonSerialized]
	private bool mPressed;
}
