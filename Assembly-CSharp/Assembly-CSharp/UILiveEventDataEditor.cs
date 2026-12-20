using System;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B6 RID: 950
public class UILiveEventDataEditor : UIWindow
{
	// Token: 0x06001F1B RID: 7963 RVA: 0x000BFB4F File Offset: 0x000BDD4F
	public void Show(int requestedLiveEventID)
	{
		this.liveEventID = requestedLiveEventID;
		this.Refresh();
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x000BFB60 File Offset: 0x000BDD60
	public void Refresh()
	{
		base.ChangeSize();
		if (this.liveEventID == -1)
		{
			this.ID.text = "(Save to generate a new ID)";
			this.Title.value = "New Live Event";
			this.Description.value = "What does this live event do?";
			this.EditCommandsBtn.isEnabled = false;
		}
		else
		{
			LiveEvent liveEvent = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[this.liveEventID];
			this.liveEventID = liveEvent.LiveEventID;
			this.ID.text = liveEvent.LiveEventID.ToString();
			this.Title.value = liveEvent.Title;
			this.Description.value = liveEvent.Description;
			this.EditCommandsBtn.isEnabled = true;
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x000BFC34 File Offset: 0x000BDE34
	public void ClosePanel()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x000BFC44 File Offset: 0x000BDE44
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SaveBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSaveClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.EditCommandsBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnEditCommandsClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.PlayBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnPlayClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.StopBtn.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnStopClicked));
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x000BFD48 File Offset: 0x000BDF48
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SaveBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSaveClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.EditCommandsBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnEditCommandsClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.PlayBtn.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnPlayClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.StopBtn.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnStopClicked));
	}

	// Token: 0x06001F20 RID: 7968 RVA: 0x000BFE4A File Offset: 0x000BE04A
	private void OnPlayClicked(GameObject go)
	{
		AEC.getInstance().sendRequest(new RequestLiveEventPlay(this.liveEventID, 0));
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x000BFE62 File Offset: 0x000BE062
	private void OnStopClicked(GameObject go)
	{
		AEC.getInstance().sendRequest(new RequestLiveEventStop(this.liveEventID));
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x000BFE79 File Offset: 0x000BE079
	private void OnSaveClicked(GameObject go)
	{
		AEC.getInstance().sendRequest(new RequestLiveEventAddUpdate(this.liveEventID, this.Title.value, this.Description.value));
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x000BFEA6 File Offset: 0x000BE0A6
	private void OnEditCommandsClicked(GameObject go)
	{
		UILiveEventsEditor.instance.CommandsList.Show(this.liveEventID);
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x000BFEBD File Offset: 0x000BE0BD
	private void OnCloseClicked(GameObject go)
	{
		this.ClosePanel();
	}

	// Token: 0x04001843 RID: 6211
	public UILabel ID;

	// Token: 0x04001844 RID: 6212
	public UIInput Title;

	// Token: 0x04001845 RID: 6213
	public UIInput Description;

	// Token: 0x04001846 RID: 6214
	public UIButton SaveBtn;

	// Token: 0x04001847 RID: 6215
	public UIButton CloseBtn;

	// Token: 0x04001848 RID: 6216
	public UIButton EditCommandsBtn;

	// Token: 0x04001849 RID: 6217
	public UIButton PlayBtn;

	// Token: 0x0400184A RID: 6218
	public UIButton StopBtn;

	// Token: 0x0400184B RID: 6219
	private int liveEventID = -1;
}
