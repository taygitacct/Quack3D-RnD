using System;

// Token: 0x0200008A RID: 138
public class IASessionDataRequiredCore : IARequiredCore
{
	// Token: 0x060002E4 RID: 740 RVA: 0x000117DB File Offset: 0x0000F9DB
	public IASessionDataRequiredCore()
	{
		Session.OnSessionDataUpdated += this.OnSessionDataUpdated;
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x000117F4 File Offset: 0x0000F9F4
	~IASessionDataRequiredCore()
	{
		Session.OnSessionDataUpdated -= this.OnSessionDataUpdated;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x0001182C File Offset: 0x0000FA2C
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.Has(this.Key) == this.Value;
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x00011841 File Offset: 0x0000FA41
	private void OnSessionDataUpdated(string key)
	{
		if (this.Key == key)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0400024F RID: 591
	public string Key;

	// Token: 0x04000250 RID: 592
	public bool Value;
}
