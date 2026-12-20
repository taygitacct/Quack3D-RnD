using System;

namespace CinemaDirector
{
	// Token: 0x02000890 RID: 2192
	[CutsceneItem("Cutscene", "Pause Cutscene", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class PauseCutscene : CinemaGlobalEvent
	{
		// Token: 0x06003B95 RID: 15253 RVA: 0x001932C3 File Offset: 0x001914C3
		public override void Trigger()
		{
			if (this.cutscene != null)
			{
				this.cutscene.Pause();
			}
		}

		// Token: 0x04003A2A RID: 14890
		public Cutscene cutscene;
	}
}
