using System;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000881 RID: 2177
	[CutsceneItem("Transform", "Set Parent", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetParent : CinemaActorEvent
	{
		// Token: 0x06003B21 RID: 15137 RVA: 0x00192150 File Offset: 0x00190350
		public override void Trigger(GameObject actor)
		{
			if (actor != null && this.parent != null)
			{
				actor.transform.parent = this.parent.transform;
			}
		}

		// Token: 0x06003B22 RID: 15138 RVA: 0x0019217F File Offset: 0x0019037F
		public override void Reverse(GameObject actor)
		{
		}

		// Token: 0x040039FC RID: 14844
		public GameObject parent;
	}
}
