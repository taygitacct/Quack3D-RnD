using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000883 RID: 2179
	[CutsceneItem("Transform", "Set Rotation", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetRotationEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003B2C RID: 15148 RVA: 0x00192274 File Offset: 0x00190474
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				this.InitialRotation = actor.transform.rotation;
				actor.transform.rotation = Quaternion.Euler(this.Rotation);
			}
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x001922A6 File Offset: 0x001904A6
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				actor.transform.rotation = this.InitialRotation;
			}
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x001922C4 File Offset: 0x001904C4
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					list2.Add(new RevertInfo(this, transform.gameObject.transform, "rotation", transform.gameObject.transform.rotation));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06003B2F RID: 15151 RVA: 0x0019233C File Offset: 0x0019053C
		// (set) Token: 0x06003B30 RID: 15152 RVA: 0x00192344 File Offset: 0x00190544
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

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06003B31 RID: 15153 RVA: 0x0019234D File Offset: 0x0019054D
		// (set) Token: 0x06003B32 RID: 15154 RVA: 0x00192355 File Offset: 0x00190555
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

		// Token: 0x04003A01 RID: 14849
		public Vector3 Rotation;

		// Token: 0x04003A02 RID: 14850
		private Quaternion InitialRotation;

		// Token: 0x04003A03 RID: 14851
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A04 RID: 14852
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
