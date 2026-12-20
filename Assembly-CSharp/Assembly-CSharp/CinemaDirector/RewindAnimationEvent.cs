using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000853 RID: 2131
	[CutsceneItem("Animation", "Rewind Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class RewindAnimationEvent : CinemaActorEvent
	{
		// Token: 0x06003A6C RID: 14956 RVA: 0x001909C0 File Offset: 0x0018EBC0
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Animation component = actor.GetComponent<Animation>();
				if (!component)
				{
					return;
				}
				component.Rewind(this.Animation);
			}
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x001909F2 File Offset: 0x0018EBF2
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x04003997 RID: 14743
		public string Animation = string.Empty;
	}
}
