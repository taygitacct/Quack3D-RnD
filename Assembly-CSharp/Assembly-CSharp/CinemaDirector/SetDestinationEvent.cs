using System;
using UnityEngine;
using UnityEngine.AI;

namespace CinemaDirector
{
	// Token: 0x02000872 RID: 2162
	[CutsceneItem("Navigation", "Set Destination", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetDestinationEvent : CinemaActorEvent
	{
		// Token: 0x06003AE3 RID: 15075 RVA: 0x001919CC File Offset: 0x0018FBCC
		public override void Trigger(GameObject actor)
		{
			NavMeshAgent component = actor.GetComponent<NavMeshAgent>();
			if (component != null)
			{
				component.SetDestination(this.target);
			}
		}

		// Token: 0x040039E8 RID: 14824
		public Vector3 target;
	}
}
