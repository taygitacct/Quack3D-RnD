using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200085A RID: 2138
	[CutsceneItem("Animator", "Set Bool", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.MecanimItem
	})]
	public class SetBoolAnimatorEvent : CinemaActorEvent
	{
		// Token: 0x06003A80 RID: 14976 RVA: 0x00190CB8 File Offset: 0x0018EEB8
		public override void Trigger(GameObject actor)
		{
			Animator component = actor.GetComponent<Animator>();
			if (component != null)
			{
				component.SetBool(this.BoolName, this.Value);
			}
		}

		// Token: 0x040039AD RID: 14765
		public string BoolName;

		// Token: 0x040039AE RID: 14766
		public bool Value;
	}
}
