using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000895 RID: 2197
	[CutsceneItem("Debug", "Log Warning", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class DebugLogWarningEvent : CinemaGlobalEvent
	{
		// Token: 0x06003BA1 RID: 15265 RVA: 0x0019339A File Offset: 0x0019159A
		public override void Trigger()
		{
			Debug.LogWarning(this.message);
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x001933A7 File Offset: 0x001915A7
		public override void Reverse()
		{
			Debug.LogWarning(string.Format("Reverse: {0}", this.message));
		}

		// Token: 0x04003A2F RID: 14895
		public string message = "Warning Message";
	}
}
