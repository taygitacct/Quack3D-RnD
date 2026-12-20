using System;

// Token: 0x02000119 RID: 281
public class IASessionDataRequired : InteractionRequirement
{
	// Token: 0x060004AC RID: 1196 RVA: 0x00016741 File Offset: 0x00014941
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.Has(this.Key) == this.Value;
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x00016756 File Offset: 0x00014956
	public void OnEnable()
	{
		Session.OnSessionDataUpdated += this.OnSessionDataUpdated;
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x00016769 File Offset: 0x00014969
	private void OnSessionDataUpdated(string key)
	{
		if (this.Key == key)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0001677F File Offset: 0x0001497F
	public void OnDisable()
	{
		Session.OnSessionDataUpdated -= this.OnSessionDataUpdated;
	}

	// Token: 0x0400038D RID: 909
	public string Key;

	// Token: 0x0400038E RID: 910
	public bool Value;
}
