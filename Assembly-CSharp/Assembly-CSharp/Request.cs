using System;

// Token: 0x0200040C RID: 1036
public class Request
{
	// Token: 0x06002078 RID: 8312 RVA: 0x000C8D1B File Offset: 0x000C6F1B
	public Request()
	{
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x000C8D39 File Offset: 0x000C6F39
	public Request(byte type, byte cmd)
	{
		this.type = type;
		this.cmd = cmd;
	}

	// Token: 0x04001AD2 RID: 6866
	public byte type = byte.MaxValue;

	// Token: 0x04001AD3 RID: 6867
	public byte cmd = byte.MaxValue;
}
