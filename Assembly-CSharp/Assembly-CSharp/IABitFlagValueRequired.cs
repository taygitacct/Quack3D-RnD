using System;
using UnityEngine;

// Token: 0x020000F8 RID: 248
[AddComponentMenu("Interactivity/Requirements/IA Bit Flag Value Required")]
public class IABitFlagValueRequired : InteractionRequirement
{
	// Token: 0x06000419 RID: 1049 RVA: 0x00015082 File Offset: 0x00013282
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex) == this.Value;
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x000150A2 File Offset: 0x000132A2
	public void OnEnable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
		}
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x000150C1 File Offset: 0x000132C1
	private void OnBitFlagUpdated(string name, byte index, bool value)
	{
		if (name == this.BitFlagName && index == this.BitFlagIndex)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x000150E0 File Offset: 0x000132E0
	public void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
		}
	}

	// Token: 0x0400033F RID: 831
	public string BitFlagName;

	// Token: 0x04000340 RID: 832
	public byte BitFlagIndex;

	// Token: 0x04000341 RID: 833
	public bool Value;
}
