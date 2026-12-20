using System;
using System.Linq;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B9 RID: 953
public class UILiveEventsList : UIWindow
{
	// Token: 0x06001F32 RID: 7986 RVA: 0x000C01D0 File Offset: 0x000BE3D0
	public void Show()
	{
		base.ChangeSize();
		for (int i = this.Grid.transform.childCount - 1; i >= 0; i--)
		{
			Transform child = this.Grid.transform.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				UnityEngine.Object.DestroyImmediate(child.gameObject);
			}
		}
		foreach (LiveEvent liveEvent in from x in Session.MyPlayerData.LiveEventsData.EditorLiveEvents.Values
		orderby x.LiveEventID descending
		select x)
		{
			UILiveEventRow uiliveEventRow = UnityEngine.Object.Instantiate<UILiveEventRow>(this.RowTemplate);
			uiliveEventRow.transform.SetParent(this.Grid.transform, false);
			uiliveEventRow.Show(liveEvent);
		}
		this.Grid.Reposition();
		this.Grid.repositionNow = true;
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001F33 RID: 7987 RVA: 0x000C02E0 File Offset: 0x000BE4E0
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.AddLiveEventBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnAddLiveEventClicked));
	}

	// Token: 0x06001F34 RID: 7988 RVA: 0x000C0350 File Offset: 0x000BE550
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CloseBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.AddLiveEventBtn.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnAddLiveEventClicked));
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x000C03BF File Offset: 0x000BE5BF
	private void OnCloseClicked(GameObject go)
	{
		base.gameObject.SetActive(false);
		UILiveEventsEditor.instance.EventDataEditor.ClosePanel();
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000C03DC File Offset: 0x000BE5DC
	private void OnAddLiveEventClicked(GameObject go)
	{
		UILiveEventsEditor.instance.EventDataEditor.Show(-1);
	}

	// Token: 0x04001854 RID: 6228
	public UILiveEventRow RowTemplate;

	// Token: 0x04001855 RID: 6229
	public UIGrid Grid;

	// Token: 0x04001856 RID: 6230
	public UIButton AddLiveEventBtn;

	// Token: 0x04001857 RID: 6231
	public UIButton CloseBtn;
}
