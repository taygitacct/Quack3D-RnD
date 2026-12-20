using System;

// Token: 0x02000304 RID: 772
public class GuildMember
{
	// Token: 0x0600197C RID: 6524 RVA: 0x000A3270 File Offset: 0x000A1470
	public GuildMember(int id, string name, GuildRole guildRole, int serverID, string serverName, int mapID, string mapName, string mapDisplayName, string summonLink, int level, DateTime lastOnlineDate = default(DateTime))
	{
		this.ID = id;
		this.Name = name;
		this.GuildRole = guildRole;
		this.ServerID = serverID;
		this.ServerName = serverName;
		this.MapID = mapID;
		this.MapName = mapName;
		this.MapDisplayName = mapDisplayName;
		this.SummonLink = summonLink;
		this.Level = level;
		this.LastOnlineDate = lastOnlineDate;
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x0600197D RID: 6525 RVA: 0x000A32D8 File Offset: 0x000A14D8
	public bool IsOnline
	{
		get
		{
			return this.ServerID > 0;
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x0600197E RID: 6526 RVA: 0x000A32E3 File Offset: 0x000A14E3
	public bool OnSameServer
	{
		get
		{
			return this.ServerID == Game.Instance.aec.ID || this.ServerID == 999999;
		}
	}

	// Token: 0x040012C5 RID: 4805
	public int ID;

	// Token: 0x040012C6 RID: 4806
	public string Name;

	// Token: 0x040012C7 RID: 4807
	public GuildRole GuildRole;

	// Token: 0x040012C8 RID: 4808
	public int ServerID;

	// Token: 0x040012C9 RID: 4809
	public string ServerName;

	// Token: 0x040012CA RID: 4810
	public int MapID;

	// Token: 0x040012CB RID: 4811
	public string MapName;

	// Token: 0x040012CC RID: 4812
	public string MapDisplayName;

	// Token: 0x040012CD RID: 4813
	public string SummonLink;

	// Token: 0x040012CE RID: 4814
	public int Level;

	// Token: 0x040012CF RID: 4815
	public DateTime LastOnlineDate;
}
