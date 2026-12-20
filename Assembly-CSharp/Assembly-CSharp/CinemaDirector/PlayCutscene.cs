using System;

namespace CinemaDirector
{
	// Token: 0x02000891 RID: 2193
	[CutsceneItem("Cutscene", "Play Cutscene", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class PlayCutscene : CinemaGlobalEvent
	{
		// Token: 0x06003B97 RID: 15255 RVA: 0x001932E6 File Offset: 0x001914E6
		public override void Trigger()
		{
			if (this.cutscene != null)
			{
				this.cutscene.Play();
			}
		}

		// Token: 0x04003A2B RID: 14891
		public Cutscene cutscene;
	}
}
