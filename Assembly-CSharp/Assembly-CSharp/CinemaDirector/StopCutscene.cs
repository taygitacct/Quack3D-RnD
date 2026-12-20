using System;

namespace CinemaDirector
{
	// Token: 0x02000892 RID: 2194
	[CutsceneItem("Cutscene", "Stop Cutscene", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class StopCutscene : CinemaGlobalEvent
	{
		// Token: 0x06003B99 RID: 15257 RVA: 0x00193309 File Offset: 0x00191509
		public override void Trigger()
		{
			if (this.cutscene != null)
			{
				this.cutscene.Stop();
			}
		}

		// Token: 0x04003A2C RID: 14892
		public Cutscene cutscene;
	}
}
