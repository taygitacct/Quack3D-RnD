using System;

// Token: 0x02000511 RID: 1297
public class ResponseMachineCountUpdate : Response
{
	// Token: 0x060021C7 RID: 8647 RVA: 0x000CB487 File Offset: 0x000C9687
	public ResponseMachineCountUpdate(int machineID, int count)
	{
		this.type = 19;
		this.cmd = 26;
		this.MachineID = machineID;
		this.Count = count;
	}

	// Token: 0x04001EA3 RID: 7843
	public int MachineID;

	// Token: 0x04001EA4 RID: 7844
	public int Count;
}
