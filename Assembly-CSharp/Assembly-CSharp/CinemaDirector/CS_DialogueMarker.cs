using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D5 RID: 2261
	[CutsceneItem("Artix", "Dialogue Marker", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_DialogueMarker : CinemaGlobalEvent
	{
		// Token: 0x06003D46 RID: 15686 RVA: 0x00199440 File Offset: 0x00197640
		public override void Trigger()
		{
		}

		// Token: 0x04003AEA RID: 15082
		[Tooltip("Optional label for this scene, for your reference only (not required, not shown in game)")]
		public string SceneName;

		// Token: 0x04003AEB RID: 15083
		[Tooltip("Seconds to fade through black when jumping here; 0 = cut straight to it")]
		public float Fade = 0.5f;
	}
}
