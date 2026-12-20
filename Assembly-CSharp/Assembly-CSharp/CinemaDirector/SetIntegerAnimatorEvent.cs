using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000860 RID: 2144
	[CutsceneItem("Animator", "Set Integer", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetIntegerAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A8C RID: 14988 RVA: 0x00190E08 File Offset: 0x0018F008
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetInteger(this.IntName, this.Value);
		}

		// Token: 0x040039B9 RID: 14777
		public string IntName;

		// Token: 0x040039BA RID: 14778
		public int Value;
	}
}
