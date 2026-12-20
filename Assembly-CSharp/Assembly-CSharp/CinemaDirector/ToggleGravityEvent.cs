using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087D RID: 2173
	[CutsceneItem("Physics", "Toggle Gravity", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class ToggleGravityEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003B09 RID: 15113 RVA: 0x00191E8C File Offset: 0x0019008C
		public RevertInfo[] CacheState()
		{
			List<Transform> list = new List<Transform>(this.GetActors());
			List<RevertInfo> list2 = new List<RevertInfo>();
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				if (transform != null)
				{
					Rigidbody component = transform.GetComponent<Rigidbody>();
					if (component != null)
					{
						list2.Add(new RevertInfo(this, component, "useGravity", component.useGravity));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B0A RID: 15114 RVA: 0x00191F04 File Offset: 0x00190104
		public override void Trigger(GameObject actor)
		{
			Rigidbody component = actor.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.useGravity = !component.useGravity;
			}
		}

		// Token: 0x06003B0B RID: 15115 RVA: 0x00191F30 File Offset: 0x00190130
		public override void Reverse(GameObject actor)
		{
			this.Trigger(actor);
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06003B0C RID: 15116 RVA: 0x00191F39 File Offset: 0x00190139
		// (set) Token: 0x06003B0D RID: 15117 RVA: 0x00191F41 File Offset: 0x00190141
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

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06003B0E RID: 15118 RVA: 0x00191F4A File Offset: 0x0019014A
		// (set) Token: 0x06003B0F RID: 15119 RVA: 0x00191F52 File Offset: 0x00190152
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

		// Token: 0x040039F5 RID: 14837
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039F6 RID: 14838
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
