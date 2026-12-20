using System;
using Assets.Scripts.UI;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C1 RID: 1985
	public class RequestActionSlotUpdate : Request
	{
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x0600384B RID: 14411 RVA: 0x0018524C File Offset: 0x0018344C
		public ActionBar.ActionSlotNumber SlotNumber { get; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x00185254 File Offset: 0x00183454
		public ActionBar.ActionBarLayout BarLayout { get; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600384D RID: 14413 RVA: 0x0018525C File Offset: 0x0018345C
		public ActionBar.ActionSlotType SlotType { get; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600384E RID: 14414 RVA: 0x00185264 File Offset: 0x00183464
		public long ReferenceID { get; }

		// Token: 0x0600384F RID: 14415 RVA: 0x0018526C File Offset: 0x0018346C
		public RequestActionSlotUpdate(ActionBar.ActionSlotNumber slotNumber, ActionBar.ActionBarLayout barLayout, ActionBar.ActionSlotType slotType, long referenceID)
		{
			this.type = 36;
			this.cmd = 9;
			this.SlotNumber = slotNumber;
			this.ReferenceID = referenceID;
			this.BarLayout = barLayout;
			this.SlotType = slotType;
		}
	}
}
