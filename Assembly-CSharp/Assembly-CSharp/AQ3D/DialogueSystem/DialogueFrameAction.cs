using System;

namespace AQ3D.DialogueSystem
{
	// Token: 0x02000824 RID: 2084
	[Serializable]
	public class DialogueFrameAction
	{
		// Token: 0x0400388E RID: 14478
		public int FrameID;

		// Token: 0x0400388F RID: 14479
		public int SlotID;

		// Token: 0x04003890 RID: 14480
		public int TransitionID = -1;

		// Token: 0x04003891 RID: 14481
		public float[] Eyes;

		// Token: 0x04003892 RID: 14482
		public float[] Mouth;

		// Token: 0x04003893 RID: 14483
		public string AnimationState;

		// Token: 0x04003894 RID: 14484
		public float AnimationBlendTime;

		// Token: 0x04003895 RID: 14485
		public DialogueFrameTransition TransitionData;

		// Token: 0x04003896 RID: 14486
		public bool UsesWeaponOverride;

		// Token: 0x04003897 RID: 14487
		public string AudioClip;

		// Token: 0x04003898 RID: 14488
		public float AudioVolume;

		// Token: 0x04003899 RID: 14489
		public float AudioDelay;

		// Token: 0x0400389A RID: 14490
		public float AudioPan;

		// Token: 0x0400389B RID: 14491
		public float TriggerTime;

		// Token: 0x0400389C RID: 14492
		public string ActionData;
	}
}
