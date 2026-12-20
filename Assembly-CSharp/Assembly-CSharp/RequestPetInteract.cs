using System;

// Token: 0x02000474 RID: 1140
public class RequestPetInteract : Request
{
	// Token: 0x06002102 RID: 8450 RVA: 0x000C9D7D File Offset: 0x000C7F7D
	public RequestPetInteract()
	{
		this.type = 17;
		this.cmd = 25;
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x000C9D95 File Offset: 0x000C7F95
	public RequestPetInteract(int playerID, string animation)
	{
		this.type = 17;
		this.cmd = 25;
		this.playerID = playerID;
		this.animation = animation;
	}

	// Token: 0x04001BBF RID: 7103
	public int playerID;

	// Token: 0x04001BC0 RID: 7104
	public string animation;
}
