using System;
using System.Collections.Generic;

// Token: 0x02000482 RID: 1154
public class RequestSaveDialogue : Request
{
	// Token: 0x06002111 RID: 8465 RVA: 0x000C9F7D File Offset: 0x000C817D
	public RequestSaveDialogue()
	{
		this.type = 46;
		this.cmd = 77;
	}

	// Token: 0x04001BDD RID: 7133
	public int Tag;

	// Token: 0x04001BDE RID: 7134
	public int DialogueID;

	// Token: 0x04001BDF RID: 7135
	public DialogueSaveSettings Settings;

	// Token: 0x04001BE0 RID: 7136
	public List<DialogueSaveCharacter> Characters;

	// Token: 0x04001BE1 RID: 7137
	public DialogueSaveFrame Frame;

	// Token: 0x04001BE2 RID: 7138
	public string NewDialogueName;

	// Token: 0x04001BE3 RID: 7139
	public bool CreateFrame;

	// Token: 0x04001BE4 RID: 7140
	public int DeleteFrameID;

	// Token: 0x04001BE5 RID: 7141
	public List<int> FrameOrder;
}
