using System;
using System.Collections.Generic;

// Token: 0x0200055E RID: 1374
public class ResponseScoreSync : Response
{
	// Token: 0x0600222B RID: 8747 RVA: 0x000CBE83 File Offset: 0x000CA083
	public ResponseScoreSync(Dictionary<int, int> teamScores)
	{
		this.type = 8;
		this.cmd = 5;
		this.teamScores = teamScores;
	}

	// Token: 0x04001F69 RID: 8041
	public Dictionary<int, int> teamScores;
}
