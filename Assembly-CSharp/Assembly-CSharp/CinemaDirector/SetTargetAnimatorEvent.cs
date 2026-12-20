using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000864 RID: 2148
	[CutsceneItem("Animator", "Set Target", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetTargetAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A94 RID: 14996 RVA: 0x00190F10 File Offset: 0x0018F110
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetTarget(this.TargetIndex, this.TargetNormalizedTime);
		}

		// Token: 0x040039C3 RID: 14787
		public AvatarTarget TargetIndex;

		// Token: 0x040039C4 RID: 14788
		public float TargetNormalizedTime;
	}
}
