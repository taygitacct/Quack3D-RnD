using System;
using System.Collections.Generic;
using Assets.Scripts.NetworkClient.CommClasses;

namespace Assets.Scripts.UI
{
	// Token: 0x020007B1 RID: 1969
	public class ActionBar
	{
		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600381D RID: 14365 RVA: 0x00184E14 File Offset: 0x00183014
		// (set) Token: 0x0600381E RID: 14366 RVA: 0x00184E1C File Offset: 0x0018301C
		public Dictionary<ActionBar.ActionSlotNumber, ActionSlot> ActionSlotMap { get; set; } = new Dictionary<ActionBar.ActionSlotNumber, ActionSlot>();

		// Token: 0x0600381F RID: 14367 RVA: 0x00184E28 File Offset: 0x00183028
		public ActionSlot GetActionSlot(ActionBar.ActionSlotNumber slotNumber)
		{
			ActionSlot result;
			this.ActionSlotMap.TryGetValue(slotNumber, out result);
			return result;
		}

		// Token: 0x06003820 RID: 14368 RVA: 0x00184E45 File Offset: 0x00183045
		public void SetActionSlot(ActionSlot slot)
		{
			this.ActionSlotMap[slot.SlotNumber] = slot;
		}

		// Token: 0x06003821 RID: 14369 RVA: 0x00184E5C File Offset: 0x0018305C
		public void RequestSetActionSlot(ActionBar.ActionSlotNumber slotNumber, ActionBar.ActionSlotType slotType, ActionBar.ActionBarLayout barLayout, long referenceID)
		{
			RequestActionSlotUpdate r = new RequestActionSlotUpdate(slotNumber, barLayout, slotType, referenceID);
			AEC.getInstance().sendRequest(r);
		}

		// Token: 0x02000E34 RID: 3636
		public enum ActionSlotNumber
		{
			// Token: 0x040053CC RID: 21452
			NONE,
			// Token: 0x040053CD RID: 21453
			Slot1,
			// Token: 0x040053CE RID: 21454
			Slot2,
			// Token: 0x040053CF RID: 21455
			Slot3,
			// Token: 0x040053D0 RID: 21456
			Slot4,
			// Token: 0x040053D1 RID: 21457
			Slot5
		}

		// Token: 0x02000E35 RID: 3637
		public enum ActionBarLayout
		{
			// Token: 0x040053D3 RID: 21459
			Pve,
			// Token: 0x040053D4 RID: 21460
			Pvp
		}

		// Token: 0x02000E36 RID: 3638
		public enum ActionSlotType
		{
			// Token: 0x040053D6 RID: 21462
			CharItemID,
			// Token: 0x040053D7 RID: 21463
			SpellID
		}
	}
}
