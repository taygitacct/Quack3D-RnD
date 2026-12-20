using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007E3 RID: 2019
	public class ResponseHouseAddBuilder : Response
	{
		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x0018574D File Offset: 0x0018394D
		// (set) Token: 0x0600387F RID: 14463 RVA: 0x00185755 File Offset: 0x00183955
		public ComHouseBuilder BuilderInfo { get; set; }

		// Token: 0x040036EF RID: 14063
		public int HouseID;
	}
}
