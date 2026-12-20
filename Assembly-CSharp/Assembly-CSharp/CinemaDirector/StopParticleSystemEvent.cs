using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000876 RID: 2166
	[CutsceneItem("Particle System", "Stop", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class StopParticleSystemEvent : CinemaActorEvent
	{
		// Token: 0x06003AED RID: 15085 RVA: 0x00191AD0 File Offset: 0x0018FCD0
		public override void Trigger(GameObject actor)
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

		// Token: 0x06003AEE RID: 15086 RVA: 0x00191AFC File Offset: 0x0018FCFC
		public override void Reverse(GameObject actor)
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
	}
}
