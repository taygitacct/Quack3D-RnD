using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000873 RID: 2163
	[CutsceneItem("Particle System", "Pause", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PauseParticleSystemEvent : CinemaActorEvent
	{
		// Token: 0x06003AE5 RID: 15077 RVA: 0x00191A00 File Offset: 0x0018FC00
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				ParticleSystem component = actor.GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.Pause();
				}
			}
		}
	}
}
