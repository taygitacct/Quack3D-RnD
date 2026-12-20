using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000850 RID: 2128
	[CutsceneItem("Animation", "Blend Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class BlendAnimationEvent : CinemaActorEvent
	{
		// Token: 0x06003A61 RID: 14945 RVA: 0x00190784 File Offset: 0x0018E984
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Animation component = actor.GetComponent<Animation>();
				if (!component)
				{
					return;
				}
				component.Blend(this.Animation, this.TargetWeight, this.FadeLength);
			}
		}

		// Token: 0x06003A62 RID: 14946 RVA: 0x001907C2 File Offset: 0x0018E9C2
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x0400398F RID: 14735
		public string Animation = string.Empty;

		// Token: 0x04003990 RID: 14736
		public float TargetWeight = 1f;

		// Token: 0x04003991 RID: 14737
		public float FadeLength = 0.3f;
	}
}
