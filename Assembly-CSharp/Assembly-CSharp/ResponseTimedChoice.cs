using System;

// Token: 0x0200056B RID: 1387
public class ResponseTimedChoice : Response
{
	// Token: 0x0600223C RID: 8764 RVA: 0x000CBFAE File Offset: 0x000CA1AE
	public ResponseTimedChoice()
	{
		this.type = 36;
		this.cmd = 2;
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x000CBFC5 File Offset: 0x000CA1C5
	public ResponseTimedChoice(string title, string description, ResponseTimedChoice.ChoiceType choiceType, float time)
	{
		this.type = 36;
		this.cmd = 2;
		this.title = title;
		this.description = description;
		this.choiceType = choiceType;
		this.time = time;
	}

	// Token: 0x04001F86 RID: 8070
	public string title;

	// Token: 0x04001F87 RID: 8071
	public string description;

	// Token: 0x04001F88 RID: 8072
	public ResponseTimedChoice.ChoiceType choiceType;

	// Token: 0x04001F89 RID: 8073
	public float time;

	// Token: 0x02000B80 RID: 2944
	public enum ChoiceType
	{
		// Token: 0x04004794 RID: 18324
		PartyKick,
		// Token: 0x04004795 RID: 18325
		PartyDungeonJoin,
		// Token: 0x04004796 RID: 18326
		QueueReadyCheck
	}
}
