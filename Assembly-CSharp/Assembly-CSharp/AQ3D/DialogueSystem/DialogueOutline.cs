using System;
using System.Collections.Generic;

namespace AQ3D.DialogueSystem
{
	// Token: 0x0200081B RID: 2075
	public class DialogueOutline
	{
		// Token: 0x04003826 RID: 14374
		public int ID;

		// Token: 0x04003827 RID: 14375
		public DialogueSceneType SceneType;

		// Token: 0x04003828 RID: 14376
		public DialogueLightingType LightingType;

		// Token: 0x04003829 RID: 14377
		public string BackgroundImage;

		// Token: 0x0400382A RID: 14378
		public string BackgroundPrefab;

		// Token: 0x0400382B RID: 14379
		public BundleInfo BackgroundBundle;

		// Token: 0x0400382C RID: 14380
		public ComVector3 scenePostionOffset;

		// Token: 0x0400382D RID: 14381
		public ComVector3 sceneRotation;

		// Token: 0x0400382E RID: 14382
		public string SoundTrack;

		// Token: 0x0400382F RID: 14383
		public BundleInfo SoundTrackBundle;

		// Token: 0x04003830 RID: 14384
		public List<DialogueCharacter> Characters = new List<DialogueCharacter>();

		// Token: 0x04003831 RID: 14385
		public DialogueFrame[] FrameCollection;

		// Token: 0x04003832 RID: 14386
		public string CompleteAction;

		// Token: 0x04003833 RID: 14387
		public int EndSoundTrackID;

		// Token: 0x04003834 RID: 14388
		public Dictionary<int, EntityAsset> NPCAssets;

		// Token: 0x04003835 RID: 14389
		public string Name;

		// Token: 0x04003836 RID: 14390
		public string About;

		// Token: 0x04003837 RID: 14391
		public int SoundTrackID;
	}
}
