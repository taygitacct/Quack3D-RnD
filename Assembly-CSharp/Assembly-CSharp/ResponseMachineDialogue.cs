using System;

// Token: 0x02000512 RID: 1298
public class ResponseMachineDialogue : Response
{
	// Token: 0x060021C8 RID: 8648 RVA: 0x000CB4AD File Offset: 0x000C96AD
	public ResponseMachineDialogue(int dialogueID, bool skipCompleteAction)
	{
		this.type = 19;
		this.cmd = 28;
		this.DialogueID = dialogueID;
		this.SkipCompleteAction = skipCompleteAction;
	}

	// Token: 0x04001EA5 RID: 7845
	public int DialogueID;

	// Token: 0x04001EA6 RID: 7846
	public bool SkipCompleteAction;
}
