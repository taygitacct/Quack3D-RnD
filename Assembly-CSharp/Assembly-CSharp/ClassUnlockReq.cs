using System;

// Token: 0x020003D6 RID: 982
public class ClassUnlockReq
{
	// Token: 0x06002025 RID: 8229 RVA: 0x000C821C File Offset: 0x000C641C
	public bool PlayerMeetsReq()
	{
		return this.ClassReqID <= 0 || Session.MyPlayerData.GetClassRank(this.ClassReqID) >= this.ClassRank;
	}

	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x06002026 RID: 8230 RVA: 0x000C8244 File Offset: 0x000C6444
	public string Description
	{
		get
		{
			if (this.ClassReqID > 0)
			{
				return CombatClass.GetClassByID(this.ClassReqID).Name + ((this.ClassRank == 0) ? " Unlocked" : (" Rank " + this.ClassRank.ToString()));
			}
			return "None";
		}
	}

	// Token: 0x04001901 RID: 6401
	public int ClassReqID;

	// Token: 0x04001902 RID: 6402
	public int ClassRank;
}
