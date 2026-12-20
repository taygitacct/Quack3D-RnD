using System;
using System.Collections.Generic;
using StatCurves;

// Token: 0x020003E2 RID: 994
public class ComMachine
{
	// Token: 0x040019CC RID: 6604
	public int ID;

	// Token: 0x040019CD RID: 6605
	public byte State;

	// Token: 0x040019CE RID: 6606
	public int OwnerID;

	// Token: 0x040019CF RID: 6607
	public bool HasResource;

	// Token: 0x040019D0 RID: 6608
	public int NodeID;

	// Token: 0x040019D1 RID: 6609
	public int TradeSkillLevel;

	// Token: 0x040019D2 RID: 6610
	public int TotalUsages;

	// Token: 0x040019D3 RID: 6611
	public int Usages;

	// Token: 0x040019D4 RID: 6612
	public RarityType Rarity;

	// Token: 0x040019D5 RID: 6613
	public int Count;

	// Token: 0x040019D6 RID: 6614
	public string JsonActions;

	// Token: 0x040019D7 RID: 6615
	public string JsonCTActions;

	// Token: 0x040019D8 RID: 6616
	public string JsonRequirements;

	// Token: 0x040019D9 RID: 6617
	public List<int> Areas = new List<int>();

	// Token: 0x040019DA RID: 6618
	public List<int> DropIDs = new List<int>();

	// Token: 0x040019DB RID: 6619
	public float VerticalRotation;

	// Token: 0x040019DC RID: 6620
	public float HorizontalRotation;
}
