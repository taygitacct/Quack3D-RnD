using System;

// Token: 0x0200035C RID: 860
public class War
{
	// Token: 0x170003DD RID: 989
	// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000B693B File Offset: 0x000B4B3B
	public float ProgressPercent
	{
		get
		{
			return (float)this.Progress / (float)this.Target;
		}
	}

	// Token: 0x0400165D RID: 5725
	public int WarID;

	// Token: 0x0400165E RID: 5726
	public string Name;

	// Token: 0x0400165F RID: 5727
	public int Target;

	// Token: 0x04001660 RID: 5728
	public int Progress;

	// Token: 0x04001661 RID: 5729
	public int ProgressSinceLastSave;

	// Token: 0x04001662 RID: 5730
	public string ColorFill;

	// Token: 0x04001663 RID: 5731
	public string ColorFrame;

	// Token: 0x04001664 RID: 5732
	public string ColorText;

	// Token: 0x04001665 RID: 5733
	public Badge TeamBadge;

	// Token: 0x04001666 RID: 5734
	public bool IsWinner;
}
