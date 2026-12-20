using System;

// Token: 0x0200032A RID: 810
public class PvpPlayerRecords
{
	// Token: 0x06001BF7 RID: 7159 RVA: 0x000AF558 File Offset: 0x000AD758
	public PvpPlayerRecords()
	{
		this.WinsTotal = 0;
		this.LossesTotal = 0;
		this.KillsTotal = 0;
		this.DeathsTotal = 0;
		this.AssistsTotal = 0;
		this.ObjectivesTakenTotal = 0;
		this.ObjectivesDefendedTotal = 0;
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x000AF591 File Offset: 0x000AD791
	public PvpPlayerRecords(int winsTotal, int lossesTotal, int killsTotal, int deathsTotal, int assistsTotal, int objectivesTakenTotal, int objectivesDefendedTotal)
	{
		this.WinsTotal = winsTotal;
		this.LossesTotal = lossesTotal;
		this.KillsTotal = killsTotal;
		this.DeathsTotal = deathsTotal;
		this.AssistsTotal = assistsTotal;
		this.ObjectivesTakenTotal = objectivesTakenTotal;
		this.ObjectivesDefendedTotal = objectivesDefendedTotal;
	}

	// Token: 0x040014CC RID: 5324
	public int WinsTotal;

	// Token: 0x040014CD RID: 5325
	public int LossesTotal;

	// Token: 0x040014CE RID: 5326
	public int KillsTotal;

	// Token: 0x040014CF RID: 5327
	public int DeathsTotal;

	// Token: 0x040014D0 RID: 5328
	public int AssistsTotal;

	// Token: 0x040014D1 RID: 5329
	public int ObjectivesTakenTotal;

	// Token: 0x040014D2 RID: 5330
	public int ObjectivesDefendedTotal;
}
