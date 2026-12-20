using System;

// Token: 0x02000510 RID: 1296
public class ResponseMachineCollision : Response
{
	// Token: 0x060021C5 RID: 8645 RVA: 0x000CB449 File Offset: 0x000C9649
	public ResponseMachineCollision()
	{
		this.type = 19;
		this.cmd = 13;
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x000CB461 File Offset: 0x000C9661
	public ResponseMachineCollision(int machineID, CollisionMode collisionMode)
	{
		this.type = 19;
		this.cmd = 13;
		this.collisionMode = collisionMode;
		this.machineID = machineID;
	}

	// Token: 0x04001EA1 RID: 7841
	public CollisionMode collisionMode;

	// Token: 0x04001EA2 RID: 7842
	public int machineID;
}
