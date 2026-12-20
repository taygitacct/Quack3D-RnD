using System;

// Token: 0x0200051C RID: 1308
public class ResponseMachineResourceUsageUpdate : Response
{
	// Token: 0x060021D7 RID: 8663 RVA: 0x000CB708 File Offset: 0x000C9908
	public ResponseMachineResourceUsageUpdate(int machineID, int usages)
	{
		this.type = 19;
		this.cmd = 25;
		this.MachineID = machineID;
		this.Usages = usages;
	}

	// Token: 0x04001EC3 RID: 7875
	public int MachineID;

	// Token: 0x04001EC4 RID: 7876
	public int Usages;
}
