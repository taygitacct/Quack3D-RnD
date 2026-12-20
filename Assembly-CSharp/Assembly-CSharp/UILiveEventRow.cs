using System;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B7 RID: 951
public class UILiveEventRow : MonoBehaviour
{
	// Token: 0x06001F26 RID: 7974 RVA: 0x000BFED4 File Offset: 0x000BE0D4
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnRowClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener2.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onDoubleClick, new UIEventListener.VoidDelegate(this.OnRowDoubleClicked));
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x000BFF44 File Offset: 0x000BE144
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnRowClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener2.onDoubleClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onDoubleClick, new UIEventListener.VoidDelegate(this.OnRowDoubleClicked));
	}

	// Token: 0x06001F28 RID: 7976 RVA: 0x000BFFB4 File Offset: 0x000BE1B4
	public void Show(LiveEvent liveEvent)
	{
		this.liveEventID = liveEvent.LiveEventID;
		string title = liveEvent.Title;
		this.RowText.text = string.Format("ID: {0} -- {1}", this.liveEventID, title);
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001F29 RID: 7977 RVA: 0x000C0001 File Offset: 0x000BE201
	private void OnRowClicked(GameObject go)
	{
		UILiveEventsEditor.instance.EventDataEditor.Show(this.liveEventID);
	}

	// Token: 0x06001F2A RID: 7978 RVA: 0x000C0018 File Offset: 0x000BE218
	private void OnRowDoubleClicked(GameObject go)
	{
		UILiveEventsEditor.instance.CommandsList.Show(this.liveEventID);
	}

	// Token: 0x0400184C RID: 6220
	public UIButton RowBtn;

	// Token: 0x0400184D RID: 6221
	public UILabel RowText;

	// Token: 0x0400184E RID: 6222
	private int liveEventID;
}
