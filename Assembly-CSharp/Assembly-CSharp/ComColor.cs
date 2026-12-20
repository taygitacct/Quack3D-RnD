using System;

// Token: 0x020002E5 RID: 741
public class ComColor
{
	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06001610 RID: 5648 RVA: 0x00088D33 File Offset: 0x00086F33
	// (set) Token: 0x06001611 RID: 5649 RVA: 0x00088D3B File Offset: 0x00086F3B
	public int ID { get; set; }

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06001612 RID: 5650 RVA: 0x00088D44 File Offset: 0x00086F44
	// (set) Token: 0x06001613 RID: 5651 RVA: 0x00088D4C File Offset: 0x00086F4C
	public ComColor.ColorType ColorTypeID { get; set; }

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06001614 RID: 5652 RVA: 0x00088D55 File Offset: 0x00086F55
	// (set) Token: 0x06001615 RID: 5653 RVA: 0x00088D5D File Offset: 0x00086F5D
	public int ColorIndex { get; set; }

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06001616 RID: 5654 RVA: 0x00088D66 File Offset: 0x00086F66
	// (set) Token: 0x06001617 RID: 5655 RVA: 0x00088D6E File Offset: 0x00086F6E
	public string HexValue1 { get; set; }

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06001618 RID: 5656 RVA: 0x00088D77 File Offset: 0x00086F77
	// (set) Token: 0x06001619 RID: 5657 RVA: 0x00088D7F File Offset: 0x00086F7F
	public string HexValue2 { get; set; }

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x0600161A RID: 5658 RVA: 0x00088D88 File Offset: 0x00086F88
	// (set) Token: 0x0600161B RID: 5659 RVA: 0x00088D90 File Offset: 0x00086F90
	public string HexValue3 { get; set; }

	// Token: 0x0600161C RID: 5660 RVA: 0x00088D99 File Offset: 0x00086F99
	public ComColor(int ID, ComColor.ColorType type, int index, string hex1, string hex2 = null, string hex3 = null)
	{
		this.ColorTypeID = type;
		this.ColorIndex = index;
		this.HexValue1 = hex1;
		this.HexValue2 = hex2;
		this.HexValue3 = hex3;
	}

	// Token: 0x02000A88 RID: 2696
	public enum ColorType
	{
		// Token: 0x04004240 RID: 16960
		Hair,
		// Token: 0x04004241 RID: 16961
		Skin,
		// Token: 0x04004242 RID: 16962
		Armor,
		// Token: 0x04004243 RID: 16963
		Eye,
		// Token: 0x04004244 RID: 16964
		Lip
	}
}
