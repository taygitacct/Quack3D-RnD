using System;
using System.Collections.Generic;

// Token: 0x020004C8 RID: 1224
public class ResponseDebug : Response
{
	// Token: 0x06002161 RID: 8545 RVA: 0x000CA9B8 File Offset: 0x000C8BB8
	public ResponseDebug()
	{
		this.type = 22;
	}

	// Token: 0x04001D71 RID: 7537
	public List<string> strings = new List<string>();

	// Token: 0x04001D72 RID: 7538
	public List<int> ints = new List<int>();

	// Token: 0x04001D73 RID: 7539
	public List<float> floats = new List<float>();

	// Token: 0x04001D74 RID: 7540
	public static int Count;
}
