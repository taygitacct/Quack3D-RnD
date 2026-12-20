using System;

// Token: 0x02000301 RID: 769
public class FriendData
{
	// Token: 0x0600187A RID: 6266 RVA: 0x00096B3A File Offset: 0x00094D3A
	public FriendData()
	{
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x00096B44 File Offset: 0x00094D44
	public FriendData(string name, int friendID, int serverID, int mapID, string mapName, string mapDisplayName, string summonLink, int level)
	{
		this.strName = name;
		this.FriendID = friendID;
		this.ServerID = serverID;
		this.MapID = mapID;
		this.MapName = mapName;
		this.MapDisplayName = mapDisplayName;
		this.SummonLink = summonLink;
		this.Level = level;
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x0600187C RID: 6268 RVA: 0x00096B94 File Offset: 0x00094D94
	public bool IsOnline
	{
		get
		{
			return this.ServerID > 0;
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x0600187D RID: 6269 RVA: 0x00096B9F File Offset: 0x00094D9F
	public bool OnSameServer
	{
		get
		{
			return this.ServerID == Game.Instance.aec.ID || this.ServerID == 999999;
		}
	}

	// Token: 0x0400126F RID: 4719
	public string strName;

	// Token: 0x04001270 RID: 4720
	public int FriendID;

	// Token: 0x04001271 RID: 4721
	public int ServerID;

	// Token: 0x04001272 RID: 4722
	public string ServerName;

	// Token: 0x04001273 RID: 4723
	public int MapID;

	// Token: 0x04001274 RID: 4724
	public string MapName;

	// Token: 0x04001275 RID: 4725
	public string MapDisplayName;

	// Token: 0x04001276 RID: 4726
	public string SummonLink;

	// Token: 0x04001277 RID: 4727
	public int Level;
}
