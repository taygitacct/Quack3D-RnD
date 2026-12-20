using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085E RID: 2142
	[CutsceneItem("Animator", "Set IK Rotation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIKRotationAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A88 RID: 14984 RVA: 0x00190D98 File Offset: 0x0018EF98
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetIKRotation(this.Goal, this.GoalRotation);
		}

		// Token: 0x040039B5 RID: 14773
		public AvatarIKGoal Goal;

		// Token: 0x040039B6 RID: 14774
		public Quaternion GoalRotation;
	}
}
