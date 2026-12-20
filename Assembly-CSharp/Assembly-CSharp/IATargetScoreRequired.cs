using System;
using UnityEngine;

// Token: 0x0200011D RID: 285
[AddComponentMenu("Interactivity/Requirements/IA Target Score Required")]
public class IATargetScoreRequired : InteractionRequirement
{
	// Token: 0x060004BD RID: 1213 RVA: 0x00016966 File Offset: 0x00014B66
	public void Start()
	{
		Scoreboard.ScoreUpdated += this.OnScoreUpdated;
		this.OnScoreUpdated();
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0001697F File Offset: 0x00014B7F
	public void OnDestroy()
	{
		Scoreboard.ScoreUpdated -= this.OnScoreUpdated;
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x00016992 File Offset: 0x00014B92
	private void OnScoreUpdated()
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x0001699A File Offset: 0x00014B9A
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Scoreboard.GetTeamScore(this.teamID) == this.targetScore;
	}

	// Token: 0x04000395 RID: 917
	public int teamID;

	// Token: 0x04000396 RID: 918
	public int targetScore;
}
