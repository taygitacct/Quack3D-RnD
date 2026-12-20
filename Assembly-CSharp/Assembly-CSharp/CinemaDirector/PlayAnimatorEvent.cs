using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000859 RID: 2137
	[CutsceneItem("Animator", "Play Mecanim Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class PlayAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A7E RID: 14974 RVA: 0x00190C4C File Offset: 0x0018EE4C
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.Play(this.StateName, this.Layer, this.Normalizedtime);
			if (component.isActiveAndEnabled && component.isInitialized)
			{
				component.Update(0f);
			}
		}

		// Token: 0x040039AA RID: 14762
		public string StateName;

		// Token: 0x040039AB RID: 14763
		public int Layer = -1;

		// Token: 0x040039AC RID: 14764
		private float Normalizedtime = float.NegativeInfinity;
	}
}
