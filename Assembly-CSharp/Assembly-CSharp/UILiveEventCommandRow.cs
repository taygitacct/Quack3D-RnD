using System;
using StatCurves.LiveEvents;
using UnityEngine;

// Token: 0x020003B2 RID: 946
public class UILiveEventCommandRow : MonoBehaviour
{
	// Token: 0x06001F09 RID: 7945 RVA: 0x000BF3B8 File Offset: 0x000BD5B8
	public void Show(int liveEventID, int commandID)
	{
		this.liveEventID = liveEventID;
		this.commandID = commandID;
		LiveEvent liveEvent = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[liveEventID];
		LiveEventSchema schema = Session.MyPlayerData.LiveEventsData.Schema;
		int num = Array.IndexOf<int>(liveEvent.CommandIDs, commandID);
		int num2 = liveEvent.CommandTimes[num];
		int num3 = liveEvent.CommandSchemaIndices[num];
		int num4 = schema.CommandSchemaIDs[num3];
		string text = schema.CommandDisplayNames[num3];
		int num5 = num2 / 1000;
		int num6 = num2 % 1000;
		string text2 = string.Format("Time: {0}:{1}", num5, num6);
		string text3 = "";
		int num7 = schema.CommandStringCounts[num3];
		for (int i = 0; i < num7; i++)
		{
			LiveEventFieldData stringData = schema.GetStringData(num3, i);
			string @string = liveEvent.GetString(schema, num, i);
			if (stringData.ShowInRowText)
			{
				text3 = text3 + stringData.DisplayName + ": " + @string;
			}
		}
		if (num4 == 1)
		{
			int @int = liveEvent.GetInt(schema, num, 0);
			LiveEvent liveEvent2 = Session.MyPlayerData.LiveEventsData.EditorLiveEvents[@int];
			text3 = text3 + " " + liveEvent2.Title;
		}
		string text4 = string.Concat(new string[]
		{
			text2,
			" ",
			text,
			" ",
			text3
		});
		this.RowText.text = text4;
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001F0A RID: 7946 RVA: 0x000BF538 File Offset: 0x000BD738
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnRowClicked));
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x000BF56B File Offset: 0x000BD76B
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.RowBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnRowClicked));
	}

	// Token: 0x06001F0C RID: 7948 RVA: 0x000BF59E File Offset: 0x000BD79E
	private void OnRowClicked(GameObject go)
	{
		UILiveEventsEditor.instance.EventCommandEditor.Show(this.liveEventID, this.commandID);
	}

	// Token: 0x04001830 RID: 6192
	public UILabel RowText;

	// Token: 0x04001831 RID: 6193
	public UIButton RowBtn;

	// Token: 0x04001832 RID: 6194
	private int liveEventID;

	// Token: 0x04001833 RID: 6195
	private int commandID;
}
