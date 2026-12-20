using System;

// Token: 0x02000353 RID: 851
public class BaseStyle
{
	// Token: 0x06001D18 RID: 7448 RVA: 0x000B5528 File Offset: 0x000B3728
	public bool HasRequirement()
	{
		return (!string.IsNullOrEmpty(this.BitflagName) && this.BitflagIndex > 0) || this.QuestStringIndex > 0;
	}

	// Token: 0x04001638 RID: 5688
	public int ID;

	// Token: 0x04001639 RID: 5689
	public int QuestStringIndex;

	// Token: 0x0400163A RID: 5690
	public int QuestStringValue;

	// Token: 0x0400163B RID: 5691
	public string BitflagName;

	// Token: 0x0400163C RID: 5692
	public byte BitflagIndex;

	// Token: 0x0400163D RID: 5693
	public bool DontHideWhenLocked;

	// Token: 0x0400163E RID: 5694
	public string RequirementText;
}
