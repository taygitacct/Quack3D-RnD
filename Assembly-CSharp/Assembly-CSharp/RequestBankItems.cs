using System;

// Token: 0x02000416 RID: 1046
public class RequestBankItems : Request
{
	// Token: 0x06002086 RID: 8326 RVA: 0x000C8F31 File Offset: 0x000C7131
	public RequestBankItems()
	{
		this.type = 32;
		this.cmd = 1;
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x000C8F48 File Offset: 0x000C7148
	public RequestBankItems(int requestedID)
	{
		this.type = 32;
		this.cmd = 1;
		this.RequestedBankID = requestedID;
	}

	// Token: 0x04001AEC RID: 6892
	public int RequestedBankID;
}
