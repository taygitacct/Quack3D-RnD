using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000879 RID: 2169
	[CutsceneItem("Physics", "Apply Torque", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ApplyTorqueEvent : CinemaActorEvent
	{
		// Token: 0x06003AFA RID: 15098 RVA: 0x00191CA8 File Offset: 0x0018FEA8
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Rigidbody component = actor.GetComponent<Rigidbody>();
				if (component != null)
				{
					component.AddTorque(this.Torque, this.ForceMode);
				}
			}
		}

		// Token: 0x040039F0 RID: 14832
		public Vector3 Torque = Vector3.forward;

		// Token: 0x040039F1 RID: 14833
		public ForceMode ForceMode = ForceMode.Impulse;
	}
}
