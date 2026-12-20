using System;

// Token: 0x02000517 RID: 1303
public class ResponseMachineResourceChannel : Response
{
	// Token: 0x060021D0 RID: 8656 RVA: 0x000CB5DF File Offset: 0x000C97DF
	public ResponseMachineResourceChannel(int machineID, float time)
	{
		this.type = 19;
		this.cmd = 17;
		this.machineID = machineID;
		this.time = time;
	}

	// Token: 0x04001EB3 RID: 7859
	public int machineID;

	// Token: 0x04001EB4 RID: 7860
	public float time;
}
