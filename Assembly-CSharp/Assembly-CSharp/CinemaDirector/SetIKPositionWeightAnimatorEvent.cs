using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085D RID: 2141
	[CutsceneItem("Animator", "Set IK Position Weight", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIKPositionWeightAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A86 RID: 14982 RVA: 0x00190D60 File Offset: 0x0018EF60
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetIKPositionWeight(this.Goal, this.Value);
		}

		// Token: 0x040039B3 RID: 14771
		public AvatarIKGoal Goal;

		// Token: 0x040039B4 RID: 14772
		public float Value;
	}
}
