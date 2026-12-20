using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000854 RID: 2132
	[CutsceneItem("Animation", "Sample Animation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SampleAnimationEvent : CinemaActorEvent
	{
		// Token: 0x06003A6F RID: 14959 RVA: 0x00190A08 File Offset: 0x0018EC08
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				Animation component = actor.GetComponent<Animation>();
				if (!component)
				{
					return;
				}
				component[this.Animation].time = this.Time;
				component[this.Animation].enabled = true;
				component.Sample();
				component[this.Animation].enabled = false;
			}
		}

		// Token: 0x06003A70 RID: 14960 RVA: 0x00190A6F File Offset: 0x0018EC6F
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x04003998 RID: 14744
		public string Animation = string.Empty;

		// Token: 0x04003999 RID: 14745
		public float Time;
	}
}
