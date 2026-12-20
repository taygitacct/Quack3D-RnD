using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007CB RID: 1995
	public class RequestHouseItemRemove : Request
	{
		// Token: 0x06003862 RID: 14434 RVA: 0x0018547A File Offset: 0x0018367A
		public RequestHouseItemRemove(int houseItemID)
		{
			this.type = 50;
			this.cmd = 3;
			this.HouseItemID = houseItemID;
		}

		// Token: 0x040036C0 RID: 14016
		public int HouseItemID;
	}
}
