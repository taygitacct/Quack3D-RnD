using System;
using StatCurves;

// Token: 0x020005CD RID: 1485
public class DropSurfaceEquip : DropSurface
{
	// Token: 0x06002527 RID: 9511 RVA: 0x000D9EF8 File Offset: 0x000D80F8
	public DropSurfaceEquip()
	{
		this.type = DropSurfaceType.Equip;
	}

	// Token: 0x0400232E RID: 9006
	public EquipItemSlot EquipSlot;
}
