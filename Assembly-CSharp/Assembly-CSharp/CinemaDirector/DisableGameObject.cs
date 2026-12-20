using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200086B RID: 2155
	[CutsceneItem("Game Object", "Disable", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class DisableGameObject : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003AAC RID: 15020 RVA: 0x001912A0 File Offset: 0x0018F4A0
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

		// Token: 0x06003AAD RID: 15021 RVA: 0x0019130E File Offset: 0x0018F50E
		public override void Trigger(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(false);
			}
		}

		// Token: 0x06003AAE RID: 15022 RVA: 0x00191320 File Offset: 0x0018F520
		public override void Reverse(GameObject actor)
		{
			if (actor != null)
			{
				actor.SetActive(true);
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06003AAF RID: 15023 RVA: 0x00191332 File Offset: 0x0018F532
		// (set) Token: 0x06003AB0 RID: 15024 RVA: 0x0019133A File Offset: 0x0018F53A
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

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06003AB1 RID: 15025 RVA: 0x00191343 File Offset: 0x0018F543
		// (set) Token: 0x06003AB2 RID: 15026 RVA: 0x0019134B File Offset: 0x0018F54B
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

		// Token: 0x040039CE RID: 14798
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039CF RID: 14799
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
