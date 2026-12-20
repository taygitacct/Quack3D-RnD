using System;

// Token: 0x02000514 RID: 1300
public class ResponseMachineHarpoonSync : Response
{
	// Token: 0x060021CB RID: 8651 RVA: 0x000CB50A File Offset: 0x000C970A
	public ResponseMachineHarpoonSync()
	{
		this.type = 19;
		this.cmd = 14;
	}

	// Token: 0x060021CC RID: 8652 RVA: 0x000CB522 File Offset: 0x000C9722
	public ResponseMachineHarpoonSync(int machineID, float verticalRotation, float horizontalRotation)
	{
		this.type = 19;
		this.cmd = 14;
		this.machineID = machineID;
		this.verticalRotation = verticalRotation;
		this.horizontalRotation = horizontalRotation;
	}

	// Token: 0x04001EA8 RID: 7848
	public int machineID;

	// Token: 0x04001EA9 RID: 7849
	public float verticalRotation;

	// Token: 0x04001EAA RID: 7850
	public float horizontalRotation;
}
