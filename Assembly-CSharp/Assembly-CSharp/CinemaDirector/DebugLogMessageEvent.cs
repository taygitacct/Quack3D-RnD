using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000894 RID: 2196
	[CutsceneItem("Debug", "Log Message", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class DebugLogMessageEvent : CinemaGlobalEvent
	{
		// Token: 0x06003B9E RID: 15262 RVA: 0x00193363 File Offset: 0x00191563
		public override void Trigger()
		{
			Debug.Log(this.message);
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x00193370 File Offset: 0x00191570
		public override void Reverse()
		{
			Debug.Log(string.Format("Reverse: {0}", this.message));
		}

		// Token: 0x04003A2E RID: 14894
		public string message = "Log Message";
	}
}
