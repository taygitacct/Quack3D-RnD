using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000882 RID: 2178
	[CutsceneItem("Transform", "Set Position", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetPositionEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06003B24 RID: 15140 RVA: 0x00192189 File Offset: 0x00190389
		// (set) Token: 0x06003B25 RID: 15141 RVA: 0x00192191 File Offset: 0x00190391
		public RevertMode EditorRevertMode
		{
			get
			{
				return this.editorRevertMode;
			}
			set
			{
				this.editorRevertMode = value;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06003B26 RID: 15142 RVA: 0x0019219A File Offset: 0x0019039A
		// (set) Token: 0x06003B27 RID: 15143 RVA: 0x001921A2 File Offset: 0x001903A2
		public RevertMode RuntimeRevertMode
		{
			get
			{
				return this.runtimeRevertMode;
			}
			set
			{
				this.runtimeRevertMode = value;
			}
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x001921AB File Offset: 0x001903AB
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				this.InitialPosition = actor.transform.position;
				actor.transform.position = this.Position;
			}
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x001921D8 File Offset: 0x001903D8
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				actor.transform.position = this.InitialPosition;
			}
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x001921F4 File Offset: 0x001903F4
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					list2.Add(new RevertInfo(this, transform.gameObject.transform, "position", transform.gameObject.transform.position));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x040039FD RID: 14845
		public Vector3 Position;

		// Token: 0x040039FE RID: 14846
		public Vector3 InitialPosition;

		// Token: 0x040039FF RID: 14847
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A00 RID: 14848
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
