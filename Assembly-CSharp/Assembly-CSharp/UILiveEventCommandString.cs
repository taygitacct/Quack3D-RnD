using System;

// Token: 0x020003B3 RID: 947
public class UILiveEventCommandString : UILiveEventCommandData
{
	// Token: 0x06001F0E RID: 7950 RVA: 0x000BF5C4 File Offset: 0x000BD7C4
	public void Show(LiveEventCommand cmd, int fieldID)
	{
		this.FieldID = fieldID;
		string displayName = cmd.Schema.GetStringData(cmd.SchemaIndex, fieldID).DisplayName;
		this.Label.text = displayName;
		if (cmd.ShowDefault)
		{
			this.String.value = "default".ToString();
		}
		else
		{
			string @string = cmd.LiveEvent.GetString(cmd.Schema, cmd.CommandIndex, fieldID);
			this.String.value = @string.ToString();
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x04001834 RID: 6196
	public UILabel Label;

	// Token: 0x04001835 RID: 6197
	public UIInput String;
}
