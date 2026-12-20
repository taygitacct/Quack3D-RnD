using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001DE RID: 478
[AddComponentMenu("NGUI/Interaction/Event Trigger")]
public class UIEventTrigger : MonoBehaviour
{
	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000870 RID: 2160 RVA: 0x0002A944 File Offset: 0x00028B44
	public bool isColliderEnabled
	{
		get
		{
			Collider component = base.GetComponent<Collider>();
			if (component != null)
			{
				return component.enabled;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 != null && component2.enabled;
		}
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0002A980 File Offset: 0x00028B80
	private void OnHover(bool isOver)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (isOver)
		{
			EventDelegate.Execute(this.onHoverOver);
		}
		else
		{
			EventDelegate.Execute(this.onHoverOut);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0002A9BF File Offset: 0x00028BBF
	private void OnPress(bool pressed)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (pressed)
		{
			EventDelegate.Execute(this.onPress);
		}
		else
		{
			EventDelegate.Execute(this.onRelease);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0002A9FE File Offset: 0x00028BFE
	private void OnSelect(bool selected)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		if (selected)
		{
			EventDelegate.Execute(this.onSelect);
		}
		else
		{
			EventDelegate.Execute(this.onDeselect);
		}
		UIEventTrigger.current = null;
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0002AA3D File Offset: 0x00028C3D
	private void OnClick()
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0002AA6C File Offset: 0x00028C6C
	private void OnDoubleClick()
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDoubleClick);
		UIEventTrigger.current = null;
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x0002AA9B File Offset: 0x00028C9B
	private void OnDragStart()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragStart);
		UIEventTrigger.current = null;
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0002AAC2 File Offset: 0x00028CC2
	private void OnDragEnd()
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragEnd);
		UIEventTrigger.current = null;
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0002AAE9 File Offset: 0x00028CE9
	private void OnDragOver(GameObject go)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOver);
		UIEventTrigger.current = null;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0002AB18 File Offset: 0x00028D18
	private void OnDragOut(GameObject go)
	{
		if (UIEventTrigger.current != null || !this.isColliderEnabled)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDragOut);
		UIEventTrigger.current = null;
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0002AB47 File Offset: 0x00028D47
	private void OnDrag(Vector2 delta)
	{
		if (UIEventTrigger.current != null)
		{
			return;
		}
		UIEventTrigger.current = this;
		EventDelegate.Execute(this.onDrag);
		UIEventTrigger.current = null;
	}

	// Token: 0x04000734 RID: 1844
	public static UIEventTrigger current;

	// Token: 0x04000735 RID: 1845
	public List<EventDelegate> onHoverOver = new List<EventDelegate>();

	// Token: 0x04000736 RID: 1846
	public List<EventDelegate> onHoverOut = new List<EventDelegate>();

	// Token: 0x04000737 RID: 1847
	public List<EventDelegate> onPress = new List<EventDelegate>();

	// Token: 0x04000738 RID: 1848
	public List<EventDelegate> onRelease = new List<EventDelegate>();

	// Token: 0x04000739 RID: 1849
	public List<EventDelegate> onSelect = new List<EventDelegate>();

	// Token: 0x0400073A RID: 1850
	public List<EventDelegate> onDeselect = new List<EventDelegate>();

	// Token: 0x0400073B RID: 1851
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x0400073C RID: 1852
	public List<EventDelegate> onDoubleClick = new List<EventDelegate>();

	// Token: 0x0400073D RID: 1853
	public List<EventDelegate> onDragStart = new List<EventDelegate>();

	// Token: 0x0400073E RID: 1854
	public List<EventDelegate> onDragEnd = new List<EventDelegate>();

	// Token: 0x0400073F RID: 1855
	public List<EventDelegate> onDragOver = new List<EventDelegate>();

	// Token: 0x04000740 RID: 1856
	public List<EventDelegate> onDragOut = new List<EventDelegate>();

	// Token: 0x04000741 RID: 1857
	public List<EventDelegate> onDrag = new List<EventDelegate>();
}
