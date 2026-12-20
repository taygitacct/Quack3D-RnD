using System;
using UnityEngine;

// Token: 0x020001D3 RID: 467
[AddComponentMenu("NGUI/Interaction/Button Scale")]
public class UIButtonScale : MonoBehaviour
{
	// Token: 0x06000815 RID: 2069 RVA: 0x000281DD File Offset: 0x000263DD
	private void Start()
	{
		if (!this.mStarted)
		{
			this.mStarted = true;
			if (this.tweenTarget == null)
			{
				this.tweenTarget = base.transform;
			}
			this.mScale = this.tweenTarget.localScale;
		}
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x00028219 File Offset: 0x00026419
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x00028234 File Offset: 0x00026434
	private void OnDisable()
	{
		if (this.mStarted && this.tweenTarget != null)
		{
			TweenScale component = this.tweenTarget.GetComponent<TweenScale>();
			if (component != null)
			{
				component.value = this.mScale;
				component.enabled = false;
			}
		}
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00028280 File Offset: 0x00026480
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, isPressed ? Vector3.Scale(this.mScale, this.pressed) : (UICamera.IsHighlighted(base.gameObject) ? Vector3.Scale(this.mScale, this.hover) : this.mScale)).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x000282FC File Offset: 0x000264FC
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if (!this.mStarted)
			{
				this.Start();
			}
			TweenScale.Begin(this.tweenTarget.gameObject, this.duration, isOver ? Vector3.Scale(this.mScale, this.hover) : this.mScale).method = UITweener.Method.EaseInOut;
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x00028357 File Offset: 0x00026557
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x040006DD RID: 1757
	public Transform tweenTarget;

	// Token: 0x040006DE RID: 1758
	public Vector3 hover = new Vector3(1.1f, 1.1f, 1.1f);

	// Token: 0x040006DF RID: 1759
	public Vector3 pressed = new Vector3(1.05f, 1.05f, 1.05f);

	// Token: 0x040006E0 RID: 1760
	public float duration = 0.2f;

	// Token: 0x040006E1 RID: 1761
	private Vector3 mScale;

	// Token: 0x040006E2 RID: 1762
	private bool mStarted;
}
