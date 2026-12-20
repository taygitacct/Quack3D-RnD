using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200088F RID: 2191
	[CutsceneItem("Audio Source", "Play Clip At Point", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.GlobalItem
	})]
	public class PlayClipAtPointAudioEvent : CinemaGlobalEvent
	{
		// Token: 0x06003B93 RID: 15251 RVA: 0x00193297 File Offset: 0x00191497
		public override void Trigger()
		{
			AudioSource.PlayClipAtPoint(this.Clip, this.Position, this.VolumeScale);
		}

		// Token: 0x04003A27 RID: 14887
		public AudioClip Clip;

		// Token: 0x04003A28 RID: 14888
		public Vector3 Position;

		// Token: 0x04003A29 RID: 14889
		public float VolumeScale = 1f;
	}
}
