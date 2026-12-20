using System;
using UnityEngine;

namespace AQ3D.DialogueSystem
{
	// Token: 0x0200081E RID: 2078
	[Serializable]
	public class DialogueCharacter
	{
		// Token: 0x0400383F RID: 14399
		public int NPCID;

		// Token: 0x04003840 RID: 14400
		public int SlotID;

		// Token: 0x04003841 RID: 14401
		public string CutsceneName;

		// Token: 0x04003842 RID: 14402
		public Vector3 WorldPosition;

		// Token: 0x04003843 RID: 14403
		public Vector3 Rotation;

		// Token: 0x04003844 RID: 14404
		public float OffsetY;

		// Token: 0x04003845 RID: 14405
		public ComVector3 StartOffset;

		// Token: 0x04003846 RID: 14406
		public ComVector3 StartRotation;

		// Token: 0x04003847 RID: 14407
		public float StartScale;

		// Token: 0x04003848 RID: 14408
		public string NameOverride;
	}
}
