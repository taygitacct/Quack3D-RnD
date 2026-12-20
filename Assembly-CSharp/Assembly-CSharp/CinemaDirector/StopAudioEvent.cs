using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000869 RID: 2153
	[CutsceneItem("Audio Source", "Stop Audio", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class StopAudioEvent : CinemaActorEvent
	{
		// Token: 0x06003AA3 RID: 15011 RVA: 0x001911A8 File Offset: 0x0018F3A8
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				AudioSource component = actor.GetComponent<AudioSource>();
				if (!component)
				{
					return;
				}
				component.Stop();
			}
		}
	}
}
