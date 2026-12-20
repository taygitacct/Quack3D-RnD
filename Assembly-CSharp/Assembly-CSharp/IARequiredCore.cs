using System;

// Token: 0x02000089 RID: 137
public class IARequiredCore
{
	// Token: 0x14000002 RID: 2
	// (add) Token: 0x060002DE RID: 734 RVA: 0x0001174C File Offset: 0x0000F94C
	// (remove) Token: 0x060002DF RID: 735 RVA: 0x00011784 File Offset: 0x0000F984
	public event Action Updated;

	// Token: 0x060002E0 RID: 736 RVA: 0x000117B9 File Offset: 0x0000F9B9
	protected void OnRequirementUpdate()
	{
		if (this.Updated != null)
		{
			this.Updated();
		}
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x000117CE File Offset: 0x0000F9CE
	public virtual void SerializationSetup()
	{
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x000117D0 File Offset: 0x0000F9D0
	public virtual bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return true;
	}
}
