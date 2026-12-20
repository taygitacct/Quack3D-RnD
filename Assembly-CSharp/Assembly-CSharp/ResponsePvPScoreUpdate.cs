using System;
using System.Collections.Generic;

// Token: 0x0200054F RID: 1359
internal class ResponsePvPScoreUpdate : Response
{
	// Token: 0x0600221B RID: 8731 RVA: 0x000CBD0C File Offset: 0x000C9F0C
	public ResponsePvPScoreUpdate(List<int> vals, bool _start, bool _end)
	{
		this.values = vals;
		this.start = _start;
		this.end = _end;
		this.type = 20;
		this.cmd = 8;
	}

	// Token: 0x04001F38 RID: 7992
	public List<int> values;

	// Token: 0x04001F39 RID: 7993
	public bool start;

	// Token: 0x04001F3A RID: 7994
	public bool end;
}
