using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007C6 RID: 1990
	public class RequestHouseCommand : Request
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06003855 RID: 14421 RVA: 0x00185357 File Offset: 0x00183557
		// (set) Token: 0x06003856 RID: 14422 RVA: 0x0018535F File Offset: 0x0018355F
		public int HouseID { get; set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06003857 RID: 14423 RVA: 0x00185368 File Offset: 0x00183568
		// (set) Token: 0x06003858 RID: 14424 RVA: 0x00185370 File Offset: 0x00183570
		public int ItemID { get; set; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06003859 RID: 14425 RVA: 0x00185379 File Offset: 0x00183579
		// (set) Token: 0x0600385A RID: 14426 RVA: 0x00185381 File Offset: 0x00183581
		public int HouseItemID { get; set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x0600385B RID: 14427 RVA: 0x0018538A File Offset: 0x0018358A
		// (set) Token: 0x0600385C RID: 14428 RVA: 0x00185392 File Offset: 0x00183592
		public int CharID { get; set; }

		// Token: 0x0600385D RID: 14429 RVA: 0x0018539B File Offset: 0x0018359B
		public RequestHouseCommand(Com.CmdHousing command, int houseID = 0, int itemID = 0, int houseItemID = 0, int charID = 0)
		{
			this.type = 50;
			this.cmd = (byte)command;
			this.HouseID = houseID;
			this.ItemID = itemID;
			this.HouseItemID = houseItemID;
			this.CharID = charID;
		}
	}
}
