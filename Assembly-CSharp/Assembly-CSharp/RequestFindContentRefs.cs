using System;
using System.Collections.Generic;

// Token: 0x020003F5 RID: 1013
public class RequestFindContentRefs : Request
{
	// Token: 0x0600205F RID: 8287 RVA: 0x000C8A88 File Offset: 0x000C6C88
	public RequestFindContentRefs(string Kind, List<int> IDs, int Seq)
	{
		this.type = 46;
		this.cmd = 101;
		this.Kind = Kind;
		this.IDs = (IDs ?? new List<int>());
		this.Seq = Seq;
	}

	// Token: 0x04001A7D RID: 6781
	public string Kind;

	// Token: 0x04001A7E RID: 6782
	public List<int> IDs = new List<int>();

	// Token: 0x04001A7F RID: 6783
	public int Seq;
}
