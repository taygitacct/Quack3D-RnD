using System;

// Token: 0x0200030C RID: 780
public class ItemActionApop : ItemAction
{
	// Token: 0x060019E9 RID: 6633 RVA: 0x000A4CEC File Offset: 0x000A2EEC
	public ItemActionApop(int apopID) : base(ItemActionType.Apop)
	{
		this.apopID = apopID;
	}

	// Token: 0x04001367 RID: 4967
	public int apopID;
}
