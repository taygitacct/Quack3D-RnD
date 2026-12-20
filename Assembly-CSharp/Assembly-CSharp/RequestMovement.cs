using System;

// Token: 0x02000467 RID: 1127
public class RequestMovement : Request
{
	// Token: 0x060020F1 RID: 8433 RVA: 0x000C9BBB File Offset: 0x000C7DBB
	public RequestMovement()
	{
		this.type = 1;
	}

	// Token: 0x04001BAC RID: 7084
	public MovementState state;

	// Token: 0x04001BAD RID: 7085
	public float posX;

	// Token: 0x04001BAE RID: 7086
	public float posY;

	// Token: 0x04001BAF RID: 7087
	public float posZ;

	// Token: 0x04001BB0 RID: 7088
	public float rotY;

	// Token: 0x04001BB1 RID: 7089
	public float timeStamp;
}
