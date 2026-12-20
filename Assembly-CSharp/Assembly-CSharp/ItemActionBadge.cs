using System;

// Token: 0x0200030D RID: 781
public class ItemActionBadge : ItemAction
{
	// Token: 0x060019EA RID: 6634 RVA: 0x000A4CFC File Offset: 0x000A2EFC
	public ItemActionBadge(int badgeID) : base(ItemActionType.Badge)
	{
		this.BadgeID = badgeID;
	}

	// Token: 0x04001368 RID: 4968
	public int BadgeID;
}
