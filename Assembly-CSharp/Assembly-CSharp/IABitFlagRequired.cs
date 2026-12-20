using System;
using UnityEngine;

// Token: 0x020000F7 RID: 247
[AddComponentMenu("Interactivity/Requirements/IA Bit Flag Required")]
public class IABitFlagRequired : InteractionRequirement
{
	// Token: 0x06000414 RID: 1044 RVA: 0x00015013 File Offset: 0x00013213
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex);
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x0001502B File Offset: 0x0001322B
	public void OnEnable()
	{
		Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00015043 File Offset: 0x00013243
	private void OnBitFlagUpdated(string name, byte index, bool value)
	{
		if (name == this.BitFlagName && index == this.BitFlagIndex)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00015062 File Offset: 0x00013262
	public void OnDisable()
	{
		Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
	}

	// Token: 0x0400033D RID: 829
	public string BitFlagName;

	// Token: 0x0400033E RID: 830
	public byte BitFlagIndex;
}
