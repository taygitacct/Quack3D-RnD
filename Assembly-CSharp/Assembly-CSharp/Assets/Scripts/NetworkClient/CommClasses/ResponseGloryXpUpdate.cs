using System;

namespace Assets.Scripts.NetworkClient.CommClasses
{
	// Token: 0x020007DD RID: 2013
	public class ResponseGloryXpUpdate : Response
	{
		// Token: 0x06003877 RID: 14455 RVA: 0x001856E7 File Offset: 0x001838E7
		public ResponseGloryXpUpdate()
		{
			this.type = 17;
			this.cmd = 32;
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x001856FF File Offset: 0x001838FF
		public ResponseGloryXpUpdate(int classID, int gloryXP)
		{
			this.type = 17;
			this.cmd = 32;
			this.ClassID = classID;
			this.GloryXP = gloryXP;
		}

		// Token: 0x040036E4 RID: 14052
		public int ClassID;

		// Token: 0x040036E5 RID: 14053
		public int GloryXP;
	}
}
