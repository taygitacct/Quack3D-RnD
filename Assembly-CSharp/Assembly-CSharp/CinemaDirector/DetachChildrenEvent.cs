using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087F RID: 2175
	[CutsceneItem("Transform", "Detach Children", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class DetachChildrenEvent : CinemaActorEvent
	{
		// Token: 0x06003B14 RID: 15124 RVA: 0x00191FB7 File Offset: 0x001901B7
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				actor.transform.DetachChildren();
			}
		}

		// Token: 0x06003B15 RID: 15125 RVA: 0x00191FCD File Offset: 0x001901CD
		public override void Reverse(GameObject actor)
		{
		}
	}
}
