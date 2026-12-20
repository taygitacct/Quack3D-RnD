using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CA RID: 1994
	public class RequestHouseItemMove : Request
	{
		// Token: 0x06003861 RID: 14433 RVA: 0x0018545C File Offset: 0x0018365C
		public RequestHouseItemMove(ComHouseItemMove comMove)
		{
			this.type = 50;
			this.cmd = 2;
			this.ComMove = comMove;
		}

		// Token: 0x040036BF RID: 14015
		public ComHouseItemMove ComMove;
	}
}
