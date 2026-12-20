using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007D6 RID: 2006
	public class ResponseAuraUpdate : Response
	{
		// Token: 0x040036D4 RID: 14036
		public ComEntityUpdate auraUpdate;

		// Token: 0x040036D5 RID: 14037
		public int entityID;

		// Token: 0x040036D6 RID: 14038
		public Entity.Type entityType;
	}
}
