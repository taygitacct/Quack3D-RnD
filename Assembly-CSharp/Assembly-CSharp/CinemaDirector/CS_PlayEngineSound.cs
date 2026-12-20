using System;

namespace CinemaDirector
{
	// Token: 0x020008DB RID: 2267
	[CutsceneItem("Artix", "Play Engine Sound", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_PlayEngineSound : CinemaGlobalEvent
	{
		// Token: 0x06003D57 RID: 15703 RVA: 0x00199754 File Offset: 0x00197954
		public override void Trigger()
		{
			if (Cutscene.Seeking)
			{
				return;
			}
			AudioManager.PlaySfx(new AudioClipSettings(this.ClipName, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}

		// Token: 0x04003B04 RID: 15108
		public string ClipName;

		// Token: 0x04003B05 RID: 15109
		public string GroupName = "Battle";
	}
}
