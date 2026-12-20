using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008A2 RID: 2210
	[CutsceneItem("Utility", "Storyboard", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class StoryboardEvent : CinemaGlobalEvent
	{
		// Token: 0x06003C10 RID: 15376 RVA: 0x00194BB0 File Offset: 0x00192DB0
		public override void Trigger()
		{
			ScreenCapture.CaptureScreenshot(string.Format("Assets\\{0}{1}.png", base.gameObject.name, StoryboardEvent.Count++));
		}

		// Token: 0x04003A6C RID: 14956
		public string FolderName = "Storyboard";

		// Token: 0x04003A6D RID: 14957
		public static int Count;
	}
}
