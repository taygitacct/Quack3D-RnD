using System;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000826 RID: 2086
	[Serializable]
	public class SlotPosition
	{
		// Token: 0x040038A6 RID: 14502
		public int SlotID;

		// Token: 0x040038A7 RID: 14503
		public float FOV = 60f;

		// Token: 0x040038A8 RID: 14504
		public ComVector3 Position;

		// Token: 0x040038A9 RID: 14505
		public ComVector3 Rotation;

		// Token: 0x040038AA RID: 14506
		public ComVector3 OffsetPosition;

		// Token: 0x040038AB RID: 14507
		public ComVector3 OffsetRotation;

		// Token: 0x040038AC RID: 14508
		public float Scale = 1f;

		// Token: 0x040038AD RID: 14509
		public float AudioPan;

		// Token: 0x040038AE RID: 14510
		public bool OwnOffset;

		// Token: 0x040038AF RID: 14511
		public bool Hidden;
	}
}
