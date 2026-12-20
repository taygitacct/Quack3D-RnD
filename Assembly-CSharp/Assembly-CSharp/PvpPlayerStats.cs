using System;

// Token: 0x0200032B RID: 811
public class PvpPlayerStats
{
	// Token: 0x06001BF9 RID: 7161 RVA: 0x000AF5CE File Offset: 0x000AD7CE
	public PvpPlayerStats()
	{
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x000AF5D6 File Offset: 0x000AD7D6
	public PvpPlayerStats(int playerID, int kills, int deaths, int assists, float damageDealt, float healingDone, int objectivesTaken)
	{
		this.playerID = playerID;
		this.kills = kills;
		this.deaths = deaths;
		this.assists = assists;
		this.damageDealt = damageDealt;
		this.healingDone = healingDone;
		this.objectivesTaken = objectivesTaken;
	}

	// Token: 0x040014D3 RID: 5331
	public int playerID;

	// Token: 0x040014D4 RID: 5332
	public int kills;

	// Token: 0x040014D5 RID: 5333
	public int deaths;

	// Token: 0x040014D6 RID: 5334
	public int assists;

	// Token: 0x040014D7 RID: 5335
	public float damageDealt;

	// Token: 0x040014D8 RID: 5336
	public float healingDone;

	// Token: 0x040014D9 RID: 5337
	public int objectivesTaken;
}
