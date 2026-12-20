using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087A RID: 2170
	[CutsceneItem("Physics", "Sleep", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class RigidbodySleepEvent : CinemaActorEvent
	{
		// Token: 0x06003AFC RID: 15100 RVA: 0x00191CFC File Offset: 0x0018FEFC
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Rigidbody component = actor.GetComponent<Rigidbody>();
				if (component != null)
				{
					component.Sleep();
				}
			}
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x00191D28 File Offset: 0x0018FF28
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				Rigidbody component = actor.GetComponent<Rigidbody>();
				if (component != null)
				{
					component.WakeUp();
				}
			}
		}
	}
}
