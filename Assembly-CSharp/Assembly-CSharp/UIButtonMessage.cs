using System;
using UnityEngine;

// Token: 0x020001D0 RID: 464
[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x060007FC RID: 2044 RVA: 0x00027C80 File Offset: 0x00025E80
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00027C89 File Offset: 0x00025E89
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00027CA4 File Offset: 0x00025EA4
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut)))
		{
			this.Send();
		}
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00027CCC File Offset: 0x00025ECC
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00027CF4 File Offset: 0x00025EF4
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x00027D10 File Offset: 0x00025F10
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x00027D28 File Offset: 0x00025F28
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00027D44 File Offset: 0x00025F44
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				componentsInChildren[i].gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
			return;
		}
		this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x040006CB RID: 1739
	public GameObject target;

	// Token: 0x040006CC RID: 1740
	public string functionName;

	// Token: 0x040006CD RID: 1741
	public UIButtonMessage.Trigger trigger;

	// Token: 0x040006CE RID: 1742
	public bool includeChildren;

	// Token: 0x040006CF RID: 1743
	private bool mStarted;

	// Token: 0x02000936 RID: 2358
	[DoNotObfuscateNGUI]
	public enum Trigger
	{
		// Token: 0x04003CA1 RID: 15521
		OnClick,
		// Token: 0x04003CA2 RID: 15522
		OnMouseOver,
		// Token: 0x04003CA3 RID: 15523
		OnMouseOut,
		// Token: 0x04003CA4 RID: 15524
		OnPress,
		// Token: 0x04003CA5 RID: 15525
		OnRelease,
		// Token: 0x04003CA6 RID: 15526
		OnDoubleClick
	}
}
