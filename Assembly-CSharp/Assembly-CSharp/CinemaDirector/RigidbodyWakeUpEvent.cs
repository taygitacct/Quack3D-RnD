using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087B RID: 2171
	[CutsceneItem("Physics", "Wake Up", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class RigidbodyWakeUpEvent : CinemaActorEvent
	{
		// Token: 0x06003AFF RID: 15103 RVA: 0x00191D5C File Offset: 0x0018FF5C
		public override void Trigger(GameObject actor)
		{
			Rigidbody component = actor.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.WakeUp();
			}
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x00191D80 File Offset: 0x0018FF80
		public override void Reverse(GameObject actor)
		{
			Rigidbody component = actor.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.Sleep();
			}
		}
	}
}
