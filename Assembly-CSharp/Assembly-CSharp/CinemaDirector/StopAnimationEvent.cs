using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000855 RID: 2133
	[CutsceneItem("Animation", "Stop Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class StopAnimationEvent : CinemaActorEvent
	{
		// Token: 0x06003A72 RID: 14962 RVA: 0x00190A84 File Offset: 0x0018EC84
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Animation component = actor.GetComponent<Animation>();
				if (!component)
				{
					return;
				}
				component.Stop(this.Animation);
			}
		}

		// Token: 0x06003A73 RID: 14963 RVA: 0x00190AB6 File Offset: 0x0018ECB6
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x0400399A RID: 14746
		public string Animation = string.Empty;
	}
}
