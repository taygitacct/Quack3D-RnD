using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000863 RID: 2147
	[CutsceneItem("Animator", "Set Look At Weight", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetLookAtWeightAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A92 RID: 14994 RVA: 0x00190EB0 File Offset: 0x0018F0B0
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetLookAtWeight(this.Weight, this.BodyWeight, this.HeadWeight, this.EyesWeight, this.ClampWeight);
		}

		// Token: 0x040039BE RID: 14782
		public float Weight;

		// Token: 0x040039BF RID: 14783
		public float BodyWeight;

		// Token: 0x040039C0 RID: 14784
		public float HeadWeight = 1f;

		// Token: 0x040039C1 RID: 14785
		public float EyesWeight;

		// Token: 0x040039C2 RID: 14786
		public float ClampWeight = 0.5f;
	}
}
