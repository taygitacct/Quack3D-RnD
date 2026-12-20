using System;

namespace Assets.Scripts.UI
{
	// Token: 0x020007B2 RID: 1970
	public class ActionSlot
	{
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06003823 RID: 14371 RVA: 0x00184E92 File Offset: 0x00183092
		// (set) Token: 0x06003824 RID: 14372 RVA: 0x00184E9A File Offset: 0x0018309A
		public ActionBar.ActionSlotNumber SlotNumber { get; set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06003825 RID: 14373 RVA: 0x00184EA3 File Offset: 0x001830A3
		// (set) Token: 0x06003826 RID: 14374 RVA: 0x00184EAB File Offset: 0x001830AB
		public ActionBar.ActionBarLayout BarLayout { get; set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06003827 RID: 14375 RVA: 0x00184EB4 File Offset: 0x001830B4
		// (set) Token: 0x06003828 RID: 14376 RVA: 0x00184EBC File Offset: 0x001830BC
		public ActionBar.ActionSlotType SlotType { get; set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06003829 RID: 14377 RVA: 0x00184EC5 File Offset: 0x001830C5
		// (set) Token: 0x0600382A RID: 14378 RVA: 0x00184ECD File Offset: 0x001830CD
		public int ReferenceID { get; set; }

		// Token: 0x0600382B RID: 14379 RVA: 0x00184ED8 File Offset: 0x001830D8
		public int GetSpellID()
		{
			ActionBar.ActionSlotType slotType = this.SlotType;
			if (slotType != ActionBar.ActionSlotType.CharItemID)
			{
				if (slotType != ActionBar.ActionSlotType.SpellID)
				{
					return 0;
				}
				return this.ReferenceID;
			}
			else
			{
				InventoryItem item = Session.MyPlayerData.GetItem((long)this.ReferenceID);
				if (item == null)
				{
					return 0;
				}
				return item.SpellID;
			}
		}
	}
}
