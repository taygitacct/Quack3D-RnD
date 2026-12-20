using System;

// Token: 0x02000559 RID: 1369
public class ResponseSaveDialogue : Response
{
	// Token: 0x06002226 RID: 8742 RVA: 0x000CBDCC File Offset: 0x000C9FCC
	public ResponseSaveDialogue()
	{
		this.type = 46;
		this.cmd = 78;
	}

	// Token: 0x04001F4D RID: 8013
	public bool Success;

	// Token: 0x04001F4E RID: 8014
	public int Tag;

	// Token: 0x04001F4F RID: 8015
	public int NewID;

	// Token: 0x04001F50 RID: 8016
	public int DialogueID;

	// Token: 0x04001F51 RID: 8017
	public int FrameID;

	// Token: 0x04001F52 RID: 8018
	public int ShotGroupID;

	// Token: 0x04001F53 RID: 8019
	public bool NewShot;

	// Token: 0x04001F54 RID: 8020
	public string Message;
}
