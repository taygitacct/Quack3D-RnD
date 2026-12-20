using System;
using System.Collections.Generic;

// Token: 0x0200054A RID: 1354
public class PvpMatchInfo
{
	// Token: 0x04001F2B RID: 7979
	public string areaName;

	// Token: 0x04001F2C RID: 7980
	public string mapImage;

	// Token: 0x04001F2D RID: 7981
	public int matchSeconds;

	// Token: 0x04001F2E RID: 7982
	public float timeStampServer;

	// Token: 0x04001F2F RID: 7983
	public List<PvpPlayerStats> yourTeam;

	// Token: 0x04001F30 RID: 7984
	public List<PvpPlayerStats> enemyTeam;

	// Token: 0x04001F31 RID: 7985
	public int yourScore;

	// Token: 0x04001F32 RID: 7986
	public int enemyScore;

	// Token: 0x04001F33 RID: 7987
	public bool isWinner;
}
