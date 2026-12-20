using System;
using System.Collections.Generic;

// Token: 0x020004ED RID: 1261
public class ResponseGetChatCommands : Response
{
	// Token: 0x0600219A RID: 8602 RVA: 0x000CB052 File Offset: 0x000C9252
	public ResponseGetChatCommands()
	{
		this.type = 9;
		this.cmd = 5;
	}

	// Token: 0x04001DFB RID: 7675
	public List<ChatCommand> commands;
}
