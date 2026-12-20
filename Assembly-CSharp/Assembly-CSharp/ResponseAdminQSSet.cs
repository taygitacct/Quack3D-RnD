using System;

// Token: 0x020004AA RID: 1194
public class ResponseAdminQSSet : Response
{
	// Token: 0x0600213F RID: 8511 RVA: 0x000CA5AC File Offset: 0x000C87AC
	public ResponseAdminQSSet()
	{
		this.type = 34;
		this.cmd = 1;
	}

	// Token: 0x06002140 RID: 8512 RVA: 0x000CA5C3 File Offset: 0x000C87C3
	public ResponseAdminQSSet(int index, int value)
	{
		this.type = 34;
		this.cmd = 1;
		this.index = index;
		this.value = value;
	}

	// Token: 0x04001CE3 RID: 7395
	public int index;

	// Token: 0x04001CE4 RID: 7396
	public int value;
}
