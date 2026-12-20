using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000862 RID: 2146
	[CutsceneItem("Animator", "Set Look At Position", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetLookAtPositionAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A90 RID: 14992 RVA: 0x00190E78 File Offset: 0x0018F078
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component == null)
			{
				return;
			}
			component.SetLookAtPosition(this.LookAtPosition.position);
		}

		// Token: 0x040039BD RID: 14781
		public Transform LookAtPosition;
	}
}
