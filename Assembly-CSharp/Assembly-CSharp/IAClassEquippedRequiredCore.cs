using System;

// Token: 0x02000071 RID: 113
public class IAClassEquippedRequiredCore : IARequiredCore
{
	// Token: 0x0600029B RID: 667 RVA: 0x00010AB0 File Offset: 0x0000ECB0
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		bool flag = myPlayerData.CurrentClass.ClassID == this.ClassID;
		if (!this.Not)
		{
			return flag;
		}
		return !flag;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00010ADF File Offset: 0x0000ECDF
	public IAClassEquippedRequiredCore()
	{
		Session.MyPlayerData.ClassEquipped += this.OnClassEquipped;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00010AFD File Offset: 0x0000ECFD
	private void OnClassEquipped(int id)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00010B08 File Offset: 0x0000ED08
	~IAClassEquippedRequiredCore()
	{
		Session.MyPlayerData.ClassEquipped -= this.OnClassEquipped;
	}

	// Token: 0x04000212 RID: 530
	public int ClassID;

	// Token: 0x04000213 RID: 531
	public bool Not;
}
