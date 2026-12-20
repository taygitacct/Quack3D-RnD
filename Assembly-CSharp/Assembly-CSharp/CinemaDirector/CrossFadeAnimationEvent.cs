using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000851 RID: 2129
	[CutsceneItem("Animation", "Cross Fade Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class CrossFadeAnimationEvent : CinemaActorEvent
	{
		// Token: 0x06003A64 RID: 14948 RVA: 0x001907F0 File Offset: 0x0018E9F0
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Animation component = actor.GetComponent<Animation>();
				if (!component)
				{
					return;
				}
				component.CrossFade(this.Animation, this.TargetWeight, this.PlayMode);
			}
		}

		// Token: 0x06003A65 RID: 14949 RVA: 0x0019082E File Offset: 0x0018EA2E
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x04003992 RID: 14738
		public string Animation = string.Empty;

		// Token: 0x04003993 RID: 14739
		public float TargetWeight = 1f;

		// Token: 0x04003994 RID: 14740
		public PlayMode PlayMode;
	}
}
