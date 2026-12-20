using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085C RID: 2140
	[CutsceneItem("Animator", "Set IK Position", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIKPositionAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A84 RID: 14980 RVA: 0x00190D28 File Offset: 0x0018EF28
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetIKPosition(this.Goal, this.GoalPosition);
		}

		// Token: 0x040039B1 RID: 14769
		public AvatarIKGoal Goal;

		// Token: 0x040039B2 RID: 14770
		public Vector3 GoalPosition;
	}
}
