using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D2 RID: 2002
	public class RequestPurchaseBagSpace : Request
	{
		// Token: 0x0600386B RID: 14443 RVA: 0x001855D1 File Offset: 0x001837D1
		public RequestPurchaseBagSpace(bool isBundle)
		{
			this.type = 52;
			if (isBundle)
			{
				this.cmd = 2;
				return;
			}
			this.cmd = 1;
		}
	}
}
