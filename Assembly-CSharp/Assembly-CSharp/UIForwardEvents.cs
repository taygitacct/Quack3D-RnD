using System;
using UnityEngine;

// Token: 0x020001DF RID: 479
[AddComponentMenu("NGUI/Interaction/Forward Events (Legacy)")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x0600087C RID: 2172 RVA: 0x0002AC12 File Offset: 0x00028E12
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0002AC41 File Offset: 0x00028E41
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0002AC70 File Offset: 0x00028E70
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x0002AC99 File Offset: 0x00028E99
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000880 RID: 2176 RVA: 0x0002ACC2 File Offset: 0x00028EC2
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000881 RID: 2177 RVA: 0x0002ACF1 File Offset: 0x00028EF1
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000882 RID: 2178 RVA: 0x0002AD20 File Offset: 0x00028F20
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0002AD4A File Offset: 0x00028F4A
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0002AD73 File Offset: 0x00028F73
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000742 RID: 1858
	public GameObject target;

	// Token: 0x04000743 RID: 1859
	public bool onHover;

	// Token: 0x04000744 RID: 1860
	public bool onPress;

	// Token: 0x04000745 RID: 1861
	public bool onClick;

	// Token: 0x04000746 RID: 1862
	public bool onDoubleClick;

	// Token: 0x04000747 RID: 1863
	public bool onSelect;

	// Token: 0x04000748 RID: 1864
	public bool onDrag;

	// Token: 0x04000749 RID: 1865
	public bool onDrop;

	// Token: 0x0400074A RID: 1866
	public bool onSubmit;

	// Token: 0x0400074B RID: 1867
	public bool onScroll;
}
