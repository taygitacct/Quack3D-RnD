using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x020008D9 RID: 2265
	[CutsceneItem("Artix", "Play Dynamic Music", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class CS_PlayDynamicMusic : CinemaGlobalEvent
	{
		// Token: 0x06003D53 RID: 15699 RVA: 0x001996D8 File Offset: 0x001978D8
		public override void Trigger()
		{
			AudioManager.PlaySFXByMixerTrack(new MixerTrack
			{
				Loop = this.Loop,
				Clip = this.Clip
			});
		}

		// Token: 0x04003B01 RID: 15105
		public AudioClip Clip;

		// Token: 0x04003B02 RID: 15106
		public bool Loop = true;
	}
}
