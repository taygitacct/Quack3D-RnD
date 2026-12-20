using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x02000884 RID: 2180
	[CutsceneItem("Transform", "Set Scale", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetScaleEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003B34 RID: 15156 RVA: 0x00192366 File Offset: 0x00190566
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				this.InitialScale = actor.transform.localScale;
				actor.transform.localScale = this.Scale;
			}
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x00192393 File Offset: 0x00190593
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				actor.transform.localScale = this.InitialScale;
			}
		}

		// Token: 0x06003B36 RID: 15158 RVA: 0x001923B0 File Offset: 0x001905B0
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					list2.Add(new RevertInfo(this, transform.gameObject.transform, "localScale", transform.gameObject.transform.localScale));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06003B37 RID: 15159 RVA: 0x00192428 File Offset: 0x00190628
		// (set) Token: 0x06003B38 RID: 15160 RVA: 0x00192430 File Offset: 0x00190630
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

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06003B39 RID: 15161 RVA: 0x00192439 File Offset: 0x00190639
		// (set) Token: 0x06003B3A RID: 15162 RVA: 0x00192441 File Offset: 0x00190641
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

		// Token: 0x04003A05 RID: 14853
		public Vector3 Scale = Vector3.one;

		// Token: 0x04003A06 RID: 14854
		private Vector3 InitialScale;

		// Token: 0x04003A07 RID: 14855
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x04003A08 RID: 14856
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
