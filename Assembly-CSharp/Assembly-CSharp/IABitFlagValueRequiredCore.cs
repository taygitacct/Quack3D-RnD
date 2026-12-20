using System;

// Token: 0x02000070 RID: 112
public class IABitFlagValueRequiredCore : IARequiredCore
{
	// Token: 0x06000297 RID: 663 RVA: 0x00010A14 File Offset: 0x0000EC14
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex) == this.Value;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00010A34 File Offset: 0x0000EC34
	public IABitFlagValueRequiredCore()
	{
		Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00010A52 File Offset: 0x0000EC52
	private void OnBitFlagUpdated(string name, byte index, bool value)
	{
		if (name == this.BitFlagName && index == this.BitFlagIndex)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00010A74 File Offset: 0x0000EC74
	~IABitFlagValueRequiredCore()
	{
		Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
	}

	// Token: 0x0400020F RID: 527
	public string BitFlagName;

	// Token: 0x04000210 RID: 528
	public byte BitFlagIndex;

	// Token: 0x04000211 RID: 529
	public bool Value;
}
