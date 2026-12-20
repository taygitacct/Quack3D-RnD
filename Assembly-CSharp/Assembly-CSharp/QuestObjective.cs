using System;
using System.Collections.Generic;

// Token: 0x02000331 RID: 817
public class QuestObjective
{
	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06001C09 RID: 7177 RVA: 0x000AFB06 File Offset: 0x000ADD06
	public int RefID
	{
		get
		{
			if (this.RefIDs.Count > 0)
			{
				return this.RefIDs[0];
			}
			return 0;
		}
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06001C0A RID: 7178 RVA: 0x000AFB24 File Offset: 0x000ADD24
	public bool IsMapHidden
	{
		get
		{
			return this.MapIDs.Contains(344);
		}
	}

	// Token: 0x04001521 RID: 5409
	public int ID;

	// Token: 0x04001522 RID: 5410
	public int QuestID;

	// Token: 0x04001523 RID: 5411
	public QuestObjectiveType Type;

	// Token: 0x04001524 RID: 5412
	public int Qty;

	// Token: 0x04001525 RID: 5413
	public string Desc;

	// Token: 0x04001526 RID: 5414
	public int MapID;

	// Token: 0x04001527 RID: 5415
	public string MapName;

	// Token: 0x04001528 RID: 5416
	public int CellID;

	// Token: 0x04001529 RID: 5417
	public int Sort;

	// Token: 0x0400152A RID: 5418
	public bool HideArrow;

	// Token: 0x0400152B RID: 5419
	public IndicatorFX IndicatorFX;

	// Token: 0x0400152C RID: 5420
	public List<int> RefIDs;

	// Token: 0x0400152D RID: 5421
	public List<int> MapIDs;

	// Token: 0x0400152E RID: 5422
	public List<string> MapNames;
}
