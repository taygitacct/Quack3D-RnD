using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085B RID: 2139
	[CutsceneItem("Animator", "Set Float", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetFloatAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A82 RID: 14978 RVA: 0x00190CF0 File Offset: 0x0018EEF0
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetFloat(this.FloatName, this.Value);
		}

		// Token: 0x040039AF RID: 14767
		public string FloatName;

		// Token: 0x040039B0 RID: 14768
		public float Value;
	}
}
