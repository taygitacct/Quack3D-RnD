using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B5 RID: 949
public class UILiveEventCommandsList : UIWindow
{
	// Token: 0x06001F13 RID: 7955 RVA: 0x000BF7EC File Offset: 0x000BD9EC
	private void OnCommandTypeChanged()
	{
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		int num = this.FilterType.CurrentIndex() - 1;
		if (num == -1)
		{
			this.FilterLabel.text = "Everything";
			this.commandSchemaID = -1;
		}
		else
		{
			this.FilterLabel.text = schema.CommandDisplayNames[num];
			this.commandSchemaID = schema.CommandSchemaIDs[num];
		}
		this.Refresh();
	}

	// Token: 0x06001F14 RID: 7956 RVA: 0x000BF85C File Offset: 0x000BDA5C
	public void Show(int requestedLiveEventID)
	{
		this.liveEventID = requestedLiveEventID;
		this.FilterType.items = new List<string>
		{
			"Everything"
		};
		this.FilterType.items.AddRange(Session.MyPlayerData.LiveEventsData.Schema.CommandDisplayNames.ToList<string>());
		this.Refresh();
	}

	// Token: 0x06001F15 RID: 7957 RVA: 0x000BF8BC File Offset: 0x000BDABC
	public void Refresh()
	{
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		base.ChangeSize();
		for (int i = this.Grid.transform.childCount - 1; i >= 0; i--)
		{
			Transform child = this.Grid.transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
		LiveEvent liveEvent = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[this.liveEventID];
		if (liveEvent.CommandIDs != null)
		{
			int j = 0;
			while (j < liveEvent.CommandIDs.Length)
			{
				int commandID = liveEvent.CommandIDs[j];
				if (this.commandSchemaID <= -1)
				{
					goto IL_BD;
				}
				int num = liveEvent.CommandSchemaIndices[j];
				int num2 = schema.CommandSchemaIDs[num];
				if (num2 == 0 || num2 == this.commandSchemaID)
				{
					goto IL_BD;
				}
				IL_EC:
				j++;
				continue;
				IL_BD:
				UILiveEventCommandRow uiliveEventCommandRow = UnityEngine.Object.Instantiate<UILiveEventCommandRow>(this.RowTemplate);
				uiliveEventCommandRow.transform.SetParent(this.Grid.transform, false);
				uiliveEventCommandRow.Show(this.liveEventID, commandID);
				goto IL_EC;
			}
		}
		this.Grid.Reposition();
		this.Grid.repositionNow = true;
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001F16 RID: 7958 RVA: 0x000BF9EC File Offset: 0x000BDBEC
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.AddCommandBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnAddCommandClicked));
		EventDelegate.Add(this.FilterType.onChange, new EventDelegate.Callback(this.OnCommandTypeChanged));
	}

	// Token: 0x06001F17 RID: 7959 RVA: 0x000BFA78 File Offset: 0x000BDC78
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.AddCommandBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnAddCommandClicked));
		EventDelegate.Remove(this.FilterType.onChange, new EventDelegate.Callback(this.OnCommandTypeChanged));
	}

	// Token: 0x06001F18 RID: 7960 RVA: 0x000BFB04 File Offset: 0x000BDD04
	private void OnCloseClicked(GameObject go)
	{
		base.gameObject.SetActive(false);
		UILiveEventsEditor.instance.EventCommandEditor.ClosePanel();
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x000BFB21 File Offset: 0x000BDD21
	private void OnAddCommandClicked(GameObject go)
	{
		UILiveEventsEditor.instance.EventCommandEditor.Show(this.liveEventID, -1);
	}

	// Token: 0x0400183B RID: 6203
	public UILiveEventCommandRow RowTemplate;

	// Token: 0x0400183C RID: 6204
	public UIGrid Grid;

	// Token: 0x0400183D RID: 6205
	public UIButton AddCommandBtn;

	// Token: 0x0400183E RID: 6206
	public UIButton CloseBtn;

	// Token: 0x0400183F RID: 6207
	public UIPopupList FilterType;

	// Token: 0x04001840 RID: 6208
	public UILabel FilterLabel;

	// Token: 0x04001841 RID: 6209
	private int liveEventID = -1;

	// Token: 0x04001842 RID: 6210
	private int commandSchemaID = -1;
}
