using System;
using UnityEngine;

// Token: 0x020003B8 RID: 952
public class UILiveEventsEditor : MonoBehaviour
{
	// Token: 0x06001F2C RID: 7980 RVA: 0x000C0037 File Offset: 0x000BE237
	private void OnEnable()
	{
		SettingsManager.WindowSizeChanged = (Action)Delegate.Combine(SettingsManager.WindowSizeChanged, new Action(this.OnWindowSizeChanged));
	}

	// Token: 0x06001F2D RID: 7981 RVA: 0x000C0059 File Offset: 0x000BE259
	private void OnDisable()
	{
		SettingsManager.WindowSizeChanged = (Action)Delegate.Remove(SettingsManager.WindowSizeChanged, new Action(this.OnWindowSizeChanged));
	}

	// Token: 0x06001F2E RID: 7982 RVA: 0x000C007C File Offset: 0x000BE27C
	public static void Show(int liveEventID, int commandID, bool refresh)
	{
		UIWindow.ClearWindows();
		if (UILiveEventsEditor.instance == null)
		{
			UILiveEventsEditor.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/LiveEventsEditor"), UIManager.Instance.transform).GetComponent<UILiveEventsEditor>();
		}
		UILiveEventsEditor.instance.ShowStuff(liveEventID, commandID, refresh);
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x000C00CC File Offset: 0x000BE2CC
	public void ShowStuff(int liveEventID, int commandID, bool refresh)
	{
		this.EventsList.Show();
		if (refresh)
		{
			if (this.EventDataEditor.gameObject.activeSelf)
			{
				this.EventDataEditor.Refresh();
			}
			if (this.CommandsList.gameObject.activeSelf)
			{
				this.CommandsList.Refresh();
			}
			if (this.EventCommandEditor.gameObject.activeSelf)
			{
				this.EventCommandEditor.Refresh();
				return;
			}
		}
		else
		{
			if (this.EventDataEditor.gameObject.activeSelf)
			{
				this.EventDataEditor.Show(liveEventID);
			}
			if (this.CommandsList.gameObject.activeSelf)
			{
				this.CommandsList.Show(liveEventID);
			}
			if (this.EventCommandEditor.gameObject.activeSelf)
			{
				this.EventCommandEditor.Show(liveEventID, commandID);
			}
		}
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x000C019A File Offset: 0x000BE39A
	private void OnWindowSizeChanged()
	{
		this.EventsList.ChangeSize();
		this.CommandsList.ChangeSize();
		this.EventDataEditor.ChangeSize();
		this.EventCommandEditor.ChangeSize();
	}

	// Token: 0x0400184F RID: 6223
	public static UILiveEventsEditor instance;

	// Token: 0x04001850 RID: 6224
	public UILiveEventsList EventsList;

	// Token: 0x04001851 RID: 6225
	public UILiveEventCommandsList CommandsList;

	// Token: 0x04001852 RID: 6226
	public UILiveEventDataEditor EventDataEditor;

	// Token: 0x04001853 RID: 6227
	public UILiveEventCommandEditor EventCommandEditor;
}
