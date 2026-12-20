using System;
using System.Collections.Generic;
using StatCurves;

// Token: 0x02000372 RID: 882
public class Guild
{
	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x000B94EF File Offset: 0x000B76EF
	// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x000B9511 File Offset: 0x000B7711
	public int Level
	{
		get
		{
			return Levels.GetGuildLevelByXp(this.TotalXP, Session.MyPlayerData.LevelCap, this.guildMembers.Count);
		}
		private set
		{
		}
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x000B9513 File Offset: 0x000B7713
	public bool MemberLimitHasNotReached
	{
		get
		{
			return this.guildMembers.Count < this.memberLimit;
		}
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x000B9528 File Offset: 0x000B7728
	public void UpdateMemberRole(int memberID, GuildRole newRole)
	{
		this.guildMembers[memberID].GuildRole = newRole;
	}

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x000B953C File Offset: 0x000B773C
	public GuildRole MyGuildRole
	{
		get
		{
			return this.guildMembers[Session.MyPlayerData.ID].GuildRole;
		}
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x000B9558 File Offset: 0x000B7758
	public bool HasAuthority(int memberID, bool rankChange = false)
	{
		if (!rankChange)
		{
			return (this.MyGuildRole > this.guildMembers[memberID].GuildRole && this.MyGuildRole != GuildRole.Member) || this.MyGuildRole == GuildRole.Leader;
		}
		return this.MyGuildRole == GuildRole.Leader;
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x000B9594 File Offset: 0x000B7794
	public GuildMember GetGuildLeader()
	{
		foreach (GuildMember guildMember in this.guildMembers.Values)
		{
			if (guildMember.GuildRole == GuildRole.Leader)
			{
				return guildMember;
			}
		}
		return null;
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x000B95F8 File Offset: 0x000B77F8
	public GuildMember Me()
	{
		return this.guildMembers[Session.MyPlayerData.ID];
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x000B960F File Offset: 0x000B780F
	public void RemoveGuildMember(int memberID)
	{
		this.guildMembers.Remove(memberID);
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x000B961E File Offset: 0x000B781E
	public override string ToString()
	{
		if (this == null)
		{
			return null;
		}
		return "Guild ID: " + this.guildID.ToString() + " Name: " + this.name;
	}

	// Token: 0x04001701 RID: 5889
	public const int Min_Level_To_Create = 10;

	// Token: 0x04001702 RID: 5890
	public const int Guild_Power_Shop_ID = 569;

	// Token: 0x04001703 RID: 5891
	public int guildID;

	// Token: 0x04001704 RID: 5892
	public string name;

	// Token: 0x04001705 RID: 5893
	public string MOTD;

	// Token: 0x04001706 RID: 5894
	public string tag;

	// Token: 0x04001707 RID: 5895
	public Dictionary<int, GuildMember> guildMembers;

	// Token: 0x04001708 RID: 5896
	public long TotalXP;

	// Token: 0x04001709 RID: 5897
	public long XpToNextLevel;

	// Token: 0x0400170A RID: 5898
	public long XpForCurrentLevel;

	// Token: 0x0400170B RID: 5899
	public long MonthlyXP;

	// Token: 0x0400170C RID: 5900
	public int TaxRate;

	// Token: 0x0400170D RID: 5901
	public long Gold;

	// Token: 0x0400170E RID: 5902
	public int memberLimit;

	// Token: 0x0400170F RID: 5903
	public int currentOverallLeaderboardRank = int.MaxValue;

	// Token: 0x04001710 RID: 5904
	public int currentMonthlyLeaderboardRank = int.MaxValue;

	// Token: 0x04001711 RID: 5905
	public static List<GuildLeaderboardEntry> GuildLeaderboardEntries = new List<GuildLeaderboardEntry>();
}
