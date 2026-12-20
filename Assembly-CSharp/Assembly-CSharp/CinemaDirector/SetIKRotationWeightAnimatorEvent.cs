using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085F RID: 2143
	[CutsceneItem("Animator", "Set IK Rotation Weight", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetIKRotationWeightAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A8A RID: 14986 RVA: 0x00190DD0 File Offset: 0x0018EFD0
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetIKRotationWeight(this.Goal, this.Value);
		}

		// Token: 0x040039B7 RID: 14775
		public AvatarIKGoal Goal;

		// Token: 0x040039B8 RID: 14776
		public float Value;
	}
}
