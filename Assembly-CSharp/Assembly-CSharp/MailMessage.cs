using System;
using System.Collections.Generic;

// Token: 0x020003BF RID: 959
public class MailMessage
{
	// Token: 0x0400186D RID: 6253
	public int id;

	// Token: 0x0400186E RID: 6254
	public DateTime receivedDate;

	// Token: 0x0400186F RID: 6255
	public string message;

	// Token: 0x04001870 RID: 6256
	public int itemReward;

	// Token: 0x04001871 RID: 6257
	public int goldReward;

	// Token: 0x04001872 RID: 6258
	public int dcReward;

	// Token: 0x04001873 RID: 6259
	public bool hasSeen;

	// Token: 0x04001874 RID: 6260
	public bool favorited;

	// Token: 0x04001875 RID: 6261
	public bool hasRedeemed;

	// Token: 0x04001876 RID: 6262
	public bool hasDeleted;

	// Token: 0x04001877 RID: 6263
	public string subject;

	// Token: 0x04001878 RID: 6264
	public string sender;

	// Token: 0x04001879 RID: 6265
	public string icon;

	// Token: 0x0400187A RID: 6266
	public MailMessage.MailType Type;

	// Token: 0x0400187B RID: 6267
	public List<RewardItem> rewardItems = new List<RewardItem>();

	// Token: 0x02000B47 RID: 2887
	public enum MailType
	{
		// Token: 0x04004529 RID: 17705
		None,
		// Token: 0x0400452A RID: 17706
		Standard,
		// Token: 0x0400452B RID: 17707
		Global
	}
}
