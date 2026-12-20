using System;

// Token: 0x0200053F RID: 1343
public class ResponsePetInteract : Response
{
	// Token: 0x06002205 RID: 8709 RVA: 0x000CBB10 File Offset: 0x000C9D10
	public ResponsePetInteract()
	{
		this.type = 17;
		this.cmd = 25;
	}

	// Token: 0x06002206 RID: 8710 RVA: 0x000CBB28 File Offset: 0x000C9D28
	public ResponsePetInteract(int playerID, string animation)
	{
		this.type = 17;
		this.cmd = 25;
		this.playerID = playerID;
		this.animation = animation;
	}

	// Token: 0x04001F12 RID: 7954
	public int playerID;

	// Token: 0x04001F13 RID: 7955
	public string animation;
}
