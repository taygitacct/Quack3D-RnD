using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000878 RID: 2168
	[CutsceneItem("Physics", "Apply Force", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ApplyForceEvent : CinemaActorEvent
	{
		// Token: 0x06003AF8 RID: 15096 RVA: 0x00191C54 File Offset: 0x0018FE54
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Rigidbody component = actor.GetComponent<Rigidbody>();
				if (component != null)
				{
					component.AddForce(this.Force, this.ForceMode);
				}
			}
		}

		// Token: 0x040039EE RID: 14830
		public Vector3 Force = Vector3.forward;

		// Token: 0x040039EF RID: 14831
		public ForceMode ForceMode = ForceMode.Impulse;
	}
}
