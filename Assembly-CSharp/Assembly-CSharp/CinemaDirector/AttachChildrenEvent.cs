using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087E RID: 2174
	[CutsceneItem("Transform", "Attach Children", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class AttachChildrenEvent : CinemaActorEvent
	{
		// Token: 0x06003B11 RID: 15121 RVA: 0x00191F64 File Offset: 0x00190164
		public override void Trigger(GameObject actor)
		{
			if (actor != null && this.Children != null)
			{
				for (int i = 0; i < this.Children.Length; i++)
				{
					this.Children[i].transform.parent = actor.transform;
				}
			}
		}

		// Token: 0x06003B12 RID: 15122 RVA: 0x00191FAD File Offset: 0x001901AD
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x040039F7 RID: 14839
		public GameObject[] Children;
	}
}
