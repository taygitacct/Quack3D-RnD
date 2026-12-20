using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000866 RID: 2150
	[CutsceneItem("Audio Source", "Pause Audio", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PauseAudioEvent : CinemaActorEvent
	{
		// Token: 0x06003A98 RID: 15000 RVA: 0x00190F7C File Offset: 0x0018F17C
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				AudioSource component = actor.GetComponent<AudioSource>();
				if (!component)
				{
					return;
				}
				component.Pause();
			}
		}
	}
}
