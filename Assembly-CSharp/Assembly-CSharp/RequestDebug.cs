using System;
using System.Collections.Generic;

// Token: 0x02000423 RID: 1059
public class RequestDebug : Request
{
	// Token: 0x06002097 RID: 8343 RVA: 0x000C90EE File Offset: 0x000C72EE
	public RequestDebug()
	{
		this.type = 22;
	}

	// Token: 0x04001B17 RID: 6935
	public List<string> strings = new List<string>();

	// Token: 0x04001B18 RID: 6936
	public List<int> ints = new List<int>();

	// Token: 0x04001B19 RID: 6937
	public List<float> floats = new List<float>();
}
