using System;

// Token: 0x020003B0 RID: 944
public class UILiveEventCommandFloat : UILiveEventCommandData
{
	// Token: 0x06001F05 RID: 7941 RVA: 0x000BF280 File Offset: 0x000BD480
	public void Show(LiveEventCommand cmd, int fieldID)
	{
		this.FieldID = fieldID;
		string displayName = cmd.Schema.GetFloatData(cmd.SchemaIndex, fieldID).DisplayName;
		this.Label.text = displayName;
		if (cmd.ShowDefault)
		{
			this.Float.value = 0.0.ToString();
		}
		else
		{
			float @float = cmd.LiveEvent.GetFloat(cmd.Schema, cmd.CommandIndex, fieldID);
			this.Float.value = @float.ToString();
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x0400182C RID: 6188
	public UILabel Label;

	// Token: 0x0400182D RID: 6189
	public UIInput Float;
}
