using System;
using System.Collections.Generic;
using CinemaDirector.Helpers;
using UnityEngine;

namespace CinemaDirector
{
	// Token: 0x0200087C RID: 2172
	[CutsceneItem("Physics", "Set Mass", new CutsceneItemGenre[]
	{
		CutsceneItemGenre.ActorItem
	})]
	public class SetMassEvent : CinemaActorEvent, IRevertable
	{
		// Token: 0x06003B02 RID: 15106 RVA: 0x00191DAC File Offset: 0x0018FFAC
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
						list2.Add(new RevertInfo(this, component, "mass", component.mass));
					}
				}
			}
			return list2.ToArray();
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x00191E24 File Offset: 0x00190024
		public override void Trigger(GameObject actor)
		{
			if (actor == null)
			{
				return;
			}
			Rigidbody component = actor.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.mass = this.Mass;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x00191E57 File Offset: 0x00190057
		// (set) Token: 0x06003B05 RID: 15109 RVA: 0x00191E5F File Offset: 0x0019005F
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

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x00191E68 File Offset: 0x00190068
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x00191E70 File Offset: 0x00190070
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

		// Token: 0x040039F2 RID: 14834
		public float Mass = 1f;

		// Token: 0x040039F3 RID: 14835
		[SerializeField]
		private RevertMode editorRevertMode;

		// Token: 0x040039F4 RID: 14836
		[SerializeField]
		private RevertMode runtimeRevertMode;
	}
}
