using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000865 RID: 2149
	[CutsceneItem("Animator", "Set Trigger", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetTriggerAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A96 RID: 14998 RVA: 0x00190F48 File Offset: 0x0018F148
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetTrigger(this.Name);
		}

		// Token: 0x040039C5 RID: 14789
		public string Name;
	}
}
