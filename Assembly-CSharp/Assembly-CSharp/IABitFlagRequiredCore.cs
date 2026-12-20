using System;

// Token: 0x0200006F RID: 111
public class IABitFlagRequiredCore : IARequiredCore
{
	// Token: 0x06000293 RID: 659 RVA: 0x00010983 File Offset: 0x0000EB83
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		return Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex);
	}

	// Token: 0x06000294 RID: 660 RVA: 0x0001099B File Offset: 0x0000EB9B
	public IABitFlagRequiredCore()
	{
		Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x000109B9 File Offset: 0x0000EBB9
	private void OnBitFlagUpdated(string name, byte index, bool value)
	{
		if (name == this.BitFlagName && index == this.BitFlagIndex)
		{
			base.OnRequirementUpdate();
		}
	}

	// Token: 0x06000296 RID: 662 RVA: 0x000109D8 File Offset: 0x0000EBD8
	~IABitFlagRequiredCore()
	{
		Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
	}

	// Token: 0x0400020D RID: 525
	public string BitFlagName;

	// Token: 0x0400020E RID: 526
	public byte BitFlagIndex;
}
