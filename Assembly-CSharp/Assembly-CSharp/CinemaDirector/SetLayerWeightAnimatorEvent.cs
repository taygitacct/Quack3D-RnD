using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000861 RID: 2145
	[CutsceneItem("Animator", "Set Layer Weight", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetLayerWeightAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A8E RID: 14990 RVA: 0x00190E40 File Offset: 0x0018F040
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetLayerWeight(this.LayerIndex, this.Weight);
		}

		// Token: 0x040039BB RID: 14779
		public int LayerIndex;

		// Token: 0x040039BC RID: 14780
		public float Weight;
	}
}
