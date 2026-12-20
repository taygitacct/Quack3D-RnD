using System;

// Token: 0x0200051F RID: 1311
public class ResponseMachineUpdate : Response
{
	// Token: 0x060021DA RID: 8666 RVA: 0x000CB749 File Offset: 0x000C9949
	public ResponseMachineUpdate()
	{
		this.type = 19;
		this.cmd = 2;
	}

	// Token: 0x060021DB RID: 8667 RVA: 0x000CB760 File Offset: 0x000C9960
	public ResponseMachineUpdate(int machineID, byte state)
	{
		this.type = 19;
		this.cmd = 2;
		this.MachineID = machineID;
		this.State = state;
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x000CB785 File Offset: 0x000C9985
	public ResponseMachineUpdate(int machineID, byte state, int id)
	{
		this.type = 19;
		this.cmd = 2;
		this.MachineID = machineID;
		this.State = state;
		this.EntityId = id;
	}

	// Token: 0x04001EC9 RID: 7881
	public int MachineID;

	// Token: 0x04001ECA RID: 7882
	public byte State;

	// Token: 0x04001ECB RID: 7883
	public int EntityId;
}
