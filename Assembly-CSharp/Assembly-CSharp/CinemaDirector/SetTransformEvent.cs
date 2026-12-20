using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000885 RID: 2181
	[CutsceneItem("Transform", "Set Transform", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem,
		CutsceneItemGenre.TransformItem
	})]
	public class SetTransformEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003B3C RID: 15164 RVA: 0x00192460 File Offset: 0x00190660
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Transform component = transform.GetComponent<Transform>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "localPosition", component.localPosition));
						list2.Add(new RevertInfo(this, component, "localRotation", component.localRotation));
						list2.Add(new RevertInfo(this, component, "localScale", component.localScale));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x0019251C File Offset: 0x0019071C
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				actor.transform.position = this.Transform.position;
				actor.transform.rotation = this.Transform.rotation;
				actor.transform.localScale = this.Transform.localScale;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06003B3E RID: 15166 RVA: 0x00192574 File Offset: 0x00190774
		// (set) Token: 0x06003B3F RID: 15167 RVA: 0x0019257C File Offset: 0x0019077C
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

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x00192585 File Offset: 0x00190785
		// (set) Token: 0x06003B41 RID: 15169 RVA: 0x0019258D File Offset: 0x0019078D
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

		// Token: 0x04003A09 RID: 14857
		public Transform Transform;

		// Token: 0x04003A0A RID: 14858
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A0B RID: 14859
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
