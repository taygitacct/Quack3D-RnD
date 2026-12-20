using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007F5 RID: 2037
	public class ResponseStopSync : Response
	{
		// Token: 0x0600389B RID: 14491 RVA: 0x001858B8 File Offset: 0x00183AB8
		public ResponseStopSync(int entityID, Entity.Type entityType, float posX, float posY, float posZ, float rotY)
		{
			this.type = 2;
			this.cmd = 4;
			this.entityId = entityID;
			this.entityType = entityType;
			this.posX = posX;
			this.posY = posY;
			this.posZ = posZ;
			this.rotY = rotY;
		}

		// Token: 0x04003719 RID: 14105
		public int entityId;

		// Token: 0x0400371A RID: 14106
		public Entity.Type entityType;

		// Token: 0x0400371B RID: 14107
		public float posX;

		// Token: 0x0400371C RID: 14108
		public float posY;

		// Token: 0x0400371D RID: 14109
		public float posZ;

		// Token: 0x0400371E RID: 14110
		public float rotY;
	}
}
