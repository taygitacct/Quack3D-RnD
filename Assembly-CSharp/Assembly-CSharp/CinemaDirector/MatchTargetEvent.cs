using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000858 RID: 2136
	[CutsceneItem("Animator", "Match Target", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.MecanimItem
	})]
	public class MatchTargetEvent : CinemaActorEvent
	{
		// Token: 0x06003A7C RID: 14972 RVA: 0x00190BDC File Offset: 0x0018EDDC
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			MatchTargetWeightMask weightMask = new MatchTargetWeightMask(Vector3.one, 0f);
			component.MatchTarget(this.target.transform.position, this.target.transform.rotation, this.avatarTarget, weightMask, this.startTime, this.targetTime);
		}

		// Token: 0x040039A6 RID: 14758
		public GameObject target;

		// Token: 0x040039A7 RID: 14759
		public AvatarTarget avatarTarget;

		// Token: 0x040039A8 RID: 14760
		public float startTime;

		// Token: 0x040039A9 RID: 14761
		public float targetTime;
	}
}
