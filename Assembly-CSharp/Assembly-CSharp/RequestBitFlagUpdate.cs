using System;

// Token: 0x02000418 RID: 1048
public class RequestBitFlagUpdate : Request
{
	// Token: 0x06002089 RID: 8329 RVA: 0x000C8F7D File Offset: 0x000C717D
	public RequestBitFlagUpdate()
	{
		this.type = 17;
		this.cmd = 9;
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x000C8F95 File Offset: 0x000C7195
	public RequestBitFlagUpdate(string name, byte index, bool value)
	{
		this.type = 17;
		this.cmd = 9;
		this.Name = name;
		this.Index = index;
		this.Value = value;
	}

	// Token: 0x04001AED RID: 6893
	public string Name;

	// Token: 0x04001AEE RID: 6894
	public byte Index;

	// Token: 0x04001AEF RID: 6895
	public bool Value;
}
