using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007E5 RID: 2021
	public class ResponseHouseCommand : Response
	{
		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06003882 RID: 14466 RVA: 0x0018576E File Offset: 0x0018396E
		// (set) Token: 0x06003883 RID: 14467 RVA: 0x00185776 File Offset: 0x00183976
		public int HouseID { get; set; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06003884 RID: 14468 RVA: 0x0018577F File Offset: 0x0018397F
		// (set) Token: 0x06003885 RID: 14469 RVA: 0x00185787 File Offset: 0x00183987
		public int ItemID { get; set; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06003886 RID: 14470 RVA: 0x00185790 File Offset: 0x00183990
		// (set) Token: 0x06003887 RID: 14471 RVA: 0x00185798 File Offset: 0x00183998
		public int HouseItemID { get; set; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06003888 RID: 14472 RVA: 0x001857A1 File Offset: 0x001839A1
		// (set) Token: 0x06003889 RID: 14473 RVA: 0x001857A9 File Offset: 0x001839A9
		public int CharID { get; set; }
	}
}
