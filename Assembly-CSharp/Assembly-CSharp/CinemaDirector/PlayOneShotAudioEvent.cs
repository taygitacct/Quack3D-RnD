using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000868 RID: 2152
	[CutsceneItem("Audio Source", "Play One Shot", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PlayOneShotAudioEvent : CinemaActorEvent
	{
		// Token: 0x06003AA1 RID: 15009 RVA: 0x0019115C File Offset: 0x0018F35C
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				AudioSource component = actor.GetComponent<AudioSource>();
				if (!component)
				{
					return;
				}
				component.PlayOneShot(this.Clip, this.VolumeScale);
			}
		}

		// Token: 0x040039C9 RID: 14793
		public AudioClip Clip;

		// Token: 0x040039CA RID: 14794
		public float VolumeScale = 1f;
	}
}
