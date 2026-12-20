using System;
using System.Collections.Generic;

// Token: 0x02000339 RID: 825
public static class Scoreboard
{
	// Token: 0x1400008B RID: 139
	// (add) Token: 0x06001C3F RID: 7231 RVA: 0x000B097C File Offset: 0x000AEB7C
	// (remove) Token: 0x06001C40 RID: 7232 RVA: 0x000B09B0 File Offset: 0x000AEBB0
	public static event Action ScoreUpdated;

	// Token: 0x06001C42 RID: 7234 RVA: 0x000B09F9 File Offset: 0x000AEBF9
	public static void Start(int target, Dictionary<int, int> teamScores)
	{
		Scoreboard.Target = target;
		Scoreboard.teamScores = teamScores;
	}

	// Token: 0x06001C43 RID: 7235 RVA: 0x000B0A07 File Offset: 0x000AEC07
	public static void UpdateTeamNPC(int spawnID, int teamID)
	{
		if (!Scoreboard.teamNPCs.ContainsKey(teamID))
		{
			Scoreboard.teamNPCs.Add(teamID, 0);
		}
		Scoreboard.teamNPCs[teamID] = spawnID;
	}

	// Token: 0x06001C44 RID: 7236 RVA: 0x000B0A2E File Offset: 0x000AEC2E
	public static void UpdateTeamScore(Dictionary<int, int> teamScores)
	{
		Scoreboard.teamScores = teamScores;
		Action scoreUpdated = Scoreboard.ScoreUpdated;
		if (scoreUpdated == null)
		{
			return;
		}
		scoreUpdated();
	}

	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000B0A45 File Offset: 0x000AEC45
	public static bool IsActive
	{
		get
		{
			return Scoreboard.Target > 0;
		}
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06001C46 RID: 7238 RVA: 0x000B0A4F File Offset: 0x000AEC4F
	// (set) Token: 0x06001C47 RID: 7239 RVA: 0x000B0A56 File Offset: 0x000AEC56
	public static int Target { get; private set; }

	// Token: 0x06001C48 RID: 7240 RVA: 0x000B0A5E File Offset: 0x000AEC5E
	public static int GetTeamScore(int teamID)
	{
		if (Scoreboard.teamScores.ContainsKey(teamID))
		{
			return Scoreboard.teamScores[teamID];
		}
		return 0;
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x000B0A7A File Offset: 0x000AEC7A
	public static int GetTeamNPC(int teamID)
	{
		if (Scoreboard.teamNPCs.ContainsKey(teamID))
		{
			return Scoreboard.teamNPCs[teamID];
		}
		return 0;
	}

	// Token: 0x04001574 RID: 5492
	private static Dictionary<int, int> teamScores = new Dictionary<int, int>();

	// Token: 0x04001575 RID: 5493
	private static Dictionary<int, int> teamNPCs = new Dictionary<int, int>();
}
