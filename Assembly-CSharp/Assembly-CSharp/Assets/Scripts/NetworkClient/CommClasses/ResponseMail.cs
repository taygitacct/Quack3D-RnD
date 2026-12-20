using System;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007EF RID: 2031
	public class ResponseMail : Response
	{
		// Token: 0x06003894 RID: 14484 RVA: 0x0018582B File Offset: 0x00183A2B
		public ResponseMail()
		{
			this.type = 51;
			this.cmd = 1;
		}

		// Token: 0x0400370B RID: 14091
		public List<MailMessage> mailbox;

		// Token: 0x0400370C RID: 14092
		public List<Item> rewardItems;
	}
}
