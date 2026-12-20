using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086D RID: 2157
	[CutsceneItem("Game Object", "Enable", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class EnableGameObject : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003ABC RID: 15036 RVA: 0x001914C8 File Offset: 0x0018F6C8
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					list2.Add(new RevertInfo(this, transform.gameObject, "SetActive", transform.gameObject.activeSelf));
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003ABD RID: 15037 RVA: 0x00191536 File Offset: 0x0018F736
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(true);
			}
		}

		// Token: 0x06003ABE RID: 15038 RVA: 0x00191548 File Offset: 0x0018F748
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(false);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06003ABF RID: 15039 RVA: 0x0019155A File Offset: 0x0018F75A
		// (set) Token: 0x06003AC0 RID: 15040 RVA: 0x00191562 File Offset: 0x0018F762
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

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06003AC1 RID: 15041 RVA: 0x0019156B File Offset: 0x0018F76B
		// (set) Token: 0x06003AC2 RID: 15042 RVA: 0x00191573 File Offset: 0x0018F773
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

		// Token: 0x040039D3 RID: 14803
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039D4 RID: 14804
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
