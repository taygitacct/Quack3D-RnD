using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000875 RID: 2165
	[CutsceneItem("Particle System", "Play", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class PlayParticleSystemEvent : CinemaActorEvent
	{
		// Token: 0x06003AEA RID: 15082 RVA: 0x00191A70 File Offset: 0x0018FC70
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				ParticleSystem component = actor.GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.Play();
				}
			}
		}

		// Token: 0x06003AEB RID: 15083 RVA: 0x00191A9C File Offset: 0x0018FC9C
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				ParticleSystem component = actor.GetComponent<ParticleSystem>();
				if (component != null)
				{
					component.Stop();
				}
			}
		}
	}
}
