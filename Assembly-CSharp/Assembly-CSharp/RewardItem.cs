using System;

// Token: 0x02000582 RID: 1410
public class RewardItem
{
	// Token: 0x0600226F RID: 8815 RVA: 0x000CD094 File Offset: 0x000CB294
	public RewardItem()
	{
	}

	// Token: 0x06002270 RID: 8816 RVA: 0x000CD09C File Offset: 0x000CB29C
	public RewardItem(int charMailID, int itemID, int quantity)
	{
		this.CharMailID = charMailID;
		this.ItemID = itemID;
		this.Quantity = quantity;
	}

	// Token: 0x04001FBA RID: 8122
	public int CharMailID;

	// Token: 0x04001FBB RID: 8123
	public int ItemID;

	// Token: 0x04001FBC RID: 8124
	public int Quantity;
}
