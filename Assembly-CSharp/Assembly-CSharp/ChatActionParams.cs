using System;
using System.Collections.Generic;

// Token: 0x020003D1 RID: 977
public class ChatActionParams
{
	// Token: 0x06001FAF RID: 8111 RVA: 0x000C429A File Offset: 0x000C249A
	public ChatActionParams(List<string> args)
	{
		this.args = (args ?? new List<string>());
	}

	// Token: 0x040018EC RID: 6380
	public readonly List<string> args;
}
