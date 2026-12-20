using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000856 RID: 2134
	[CutsceneItem("Animator", "Cross Fade Animator", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class CrossFadeAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A75 RID: 14965 RVA: 0x00190ACC File Offset: 0x0018ECCC
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.CrossFade(this.AnimationStateName, this.TransitionDuration, this.Layer, this.NormalizedTime);
		}

		// Token: 0x0400399B RID: 14747
		public string AnimationStateName = string.Empty;

		// Token: 0x0400399C RID: 14748
		public float TransitionDuration = 1f;

		// Token: 0x0400399D RID: 14749
		public int Layer = -1;

		// Token: 0x0400399E RID: 14750
		private float NormalizedTime = float.NegativeInfinity;
	}
}
