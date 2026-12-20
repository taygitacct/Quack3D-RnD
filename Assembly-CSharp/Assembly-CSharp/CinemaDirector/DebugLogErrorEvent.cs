using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000893 RID: 2195
	[CutsceneItem("Debug", "Log Error", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class DebugLogErrorEvent : CinemaGlobalEvent
	{
		// Token: 0x06003B9B RID: 15259 RVA: 0x0019332C File Offset: 0x0019152C
		public override void Trigger()
		{
			Debug.LogError(this.message);
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x00193339 File Offset: 0x00191539
		public override void Reverse()
		{
			Debug.LogError(string.Format("Reverse: {0}", this.message));
		}

		// Token: 0x04003A2D RID: 14893
		public string message = "Error Message";
	}
}
