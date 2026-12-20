using System;

// Token: 0x020003B1 RID: 945
public class UILiveEventCommandInteger : UILiveEventCommandData
{
	// Token: 0x06001F07 RID: 7943 RVA: 0x000BF320 File Offset: 0x000BD520
	public void Show(LiveEventCommand cmd, int fieldID)
	{
		this.FieldID = fieldID;
		string displayName = cmd.Schema.GetIntData(cmd.SchemaIndex, fieldID).DisplayName;
		this.Label.text = displayName;
		if (cmd.ShowDefault)
		{
			this.Integer.value = 0.ToString();
		}
		else
		{
			int @int = cmd.LiveEvent.GetInt(cmd.Schema, cmd.CommandIndex, fieldID);
			this.Integer.value = @int.ToString();
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x0400182E RID: 6190
	public UILabel Label;

	// Token: 0x0400182F RID: 6191
	public UIInput Integer;
}
