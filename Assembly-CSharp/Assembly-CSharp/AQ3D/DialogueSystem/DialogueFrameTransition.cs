using System;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000825 RID: 2085
	[Serializable]
	public class DialogueFrameTransition
	{
		// Token: 0x0400389D RID: 14493
		public int FrameID;

		// Token: 0x0400389E RID: 14494
		public float TransitionTime;

		// Token: 0x0400389F RID: 14495
		public float Delay;

		// Token: 0x040038A0 RID: 14496
		public int Easing;

		// Token: 0x040038A1 RID: 14497
		public float FOV;

		// Token: 0x040038A2 RID: 14498
		public int Space;

		// Token: 0x040038A3 RID: 14499
		public bool Grounded;

		// Token: 0x040038A4 RID: 14500
		public ComVector3 Position;

		// Token: 0x040038A5 RID: 14501
		public ComVector3 Rotation;
	}
}
