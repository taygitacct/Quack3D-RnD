using System;

// Token: 0x0200050D RID: 1293
public class ResponseMachineAreaFlag : Response
{
	// Token: 0x060021C2 RID: 8642 RVA: 0x000CB3FC File Offset: 0x000C95FC
	public ResponseMachineAreaFlag(string key, string value)
	{
		this.type = 19;
		this.cmd = 10;
		this.key = key;
		this.value = value;
	}

	// Token: 0x04001E9C RID: 7836
	public string key;

	// Token: 0x04001E9D RID: 7837
	public string value;
}
