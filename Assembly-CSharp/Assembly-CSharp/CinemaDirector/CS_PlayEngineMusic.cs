using System;

namespace CinemaDirector
{
	// Token: 0x020008DA RID: 2266
	[CutsceneItem("Artix", "Play Engine Music", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_PlayEngineMusic : CinemaGlobalEvent
	{
		// Token: 0x06003D55 RID: 15701 RVA: 0x0019970C File Offset: 0x0019790C
		public override void Trigger()
		{
			AudioManager.PlaySfx(new AudioClipSettings(this.ClipName, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
		}

		// Token: 0x04003B03 RID: 15107
		public string ClipName;
	}
}
